using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Drawing;
class Tests{
 static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine("PASS "+msg);}
 static BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
 static object field(object w,string name){return w.GetType().GetField(name,flags).GetValue(w);}
 static void call(object w,string name){w.GetType().GetMethod(name,flags).Invoke(w,null);}
 static void TestPipe(){
 var listener=new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback,0);
 listener.Start();
 using(var local=new System.Net.Sockets.TcpClient("127.0.0.1",((System.Net.IPEndPoint)listener.LocalEndpoint).Port))
 using(var peer=listener.AcceptTcpClient())
 using(var server=peer.GetStream()){
 listener.Stop();
 var client=new PresenceClient("test");
 client.Update("Planner","");
 var session=Task.Run(()=>client.Session(local.GetStream()));
 var handshake=PresenceClient.Frame(server).Result;
 Check(handshake.Item1==0&&handshake.Item2.Contains("1581968794279219233"),"Discord application ID");
 PresenceClient.Write(server,1,"{\"evt\":\"READY\"}");
 var msg=PresenceClient.Frame(server).Result;
 Check(msg.Item2.Contains("Planner")&&!msg.Item2.Contains("state"),"tab only by default");
 var parsed=Market.Json().Deserialize<System.Collections.Generic.Dictionary<string,object>>(msg.Item2);
 PresenceClient.Write(server,1,Market.Json().Serialize(new{cmd="SET_ACTIVITY",nonce=parsed["nonce"]}));
 PresenceClient.Write(server,3,"{}");Check(PresenceClient.Frame(server).Result.Item1==4,"IPC ping");
 client.Update("Item Search","Value 7,528  |  RAP 7,528");
 var next=PresenceClient.Frame(server);
 Check(next.Wait(6500)&&next.Result.Item2.Contains("Item Search")&&next.Result.Item2.Contains("RAP 7,528"),"opt-in activity update");
 client.Stop();var clear=PresenceClient.Frame(server);
 Check(clear.Wait(2000)&&clear.Result.Item2.Contains("\"activity\":null"),"clear on shutdown");
 }
 }

 [STAThread] public static void Main(){
 TestPipe();
 string gc=@"{""items"":{""16477149823"":[""Gold Clockwork Headphones"",""GCWHP"",6543,7000,7000,4,2,-1,-1,-1,1],""80000000001"":[""Pending price"","""",-1,-1,0],""12345"":[""Short record"","""",555,-1]}}";
 string old=@"{""items"":{""22"":[""Hat"",""H"",800,1000,1000,4,2,-1,-1]}}";
 var requested=new System.Collections.Generic.List<string>();
 var fixture=new object[26];fixture[0]="Test";fixture[1]="asset:8";fixture[3]=1200000000;fixture[4]=1700000000;fixture[8]=123;fixture[24]=1;fixture[25]=22;
 var dated=Market.Parse(LimitedIndex.Merge(old,"var item_details = "+Market.Json().Serialize(new System.Collections.Generic.Dictionary<string,object>{{"1:22",fixture}})+";"));
 Check(dated["22"].limitedSince==1700000000,"catalog keeps limited date separately from creation date");
 var rawCatalog=Api.Catalog((url,body)=>{requested.Add(url);return Task.FromResult(url==Api.CurrentCatalog?gc:old);}).Result;
 Check(requested.Count==1&&requested[0]==Api.CurrentCatalog&&Market.Parse(rawCatalog).ContainsKey("16477149823"),"v2 preferred even if legacy catalog works");
 Check(Api.Catalog((url,body)=>Task.FromResult(url==Api.CurrentCatalog?"{}":old)).Result.Contains("tradelens_legacy"),"invalid v2 falls back to marked legacy data");
 var inventoryGc=new Api();inventoryGc.LoadId(123,(url,body)=>Task.FromResult(@"{""data"":[{""assetId"":16477149823,""userAssetId"":1}]}")).Wait();
 Check(inventoryGc.ids.Single()=="16477149823","large asset ID in inventory");
 var db=Market.Parse("{\"items\":{\"22\":[\"Hat\",\"H\",800,1000,1000,4,2,-1,-1],\"23\":[\"Cap\",\"\",2000,-1,2000,3,2,-1],\"24\":[\"Other\",\"\",2000,2000,2000,4,2,1]}}");
 Check(db["22"].rap==800&&db["22"].value==1000&&db["23"].Price==2000,"Value and RAP parsing");
 var m=new Market(new[]{db["22"],db["22"]},db.Values,20,5,true,0,true);
 Check(m.picks.Count==1&&m.picks[0].items[0].id=="23","manual pair, RAP fallback and projected exclusion");
 var amber=new Item{id="3023",name="Amber Crystal Circlet",value=-1,rap=3023};
 var lows=new[]{new Item{id="71",value=-1,rap=1550},new Item{id="72",value=-1,rap=1600},new Item{id="73",value=-1,rap=1680,projected=true}};
 var plan18=Market.Planner18(new[]{amber},lows,20,15,false,0,false);
 Check(plan18.fallback18&&plan18.picks.Single().total==3150,"Amber Crystal Circlet 3023 with RAP disabled and 15 percent gap");
 Check(!Market.Planner18(new[]{amber},lows,20,0,false,0,false).picks.Any(),"Planner keeps requested gap");
 lows[0].value=1550;lows[1].value=1600;
 Check(!Market.Planner18(new[]{amber},lows,20,15,false,0,false).fallback18,"Planner prefers assigned values");
 Api api=new Api();int pageIndex=0;
 string[] pages={"{\"data\":[{\"id\":123}]}","{\"data\":[{\"assetId\":22,\"userAssetId\":1},{\"assetId\":22,\"userAssetId\":2}],\"nextPageCursor\":\"abc\"}","{\"data\":[{\"assetId\":22,\"userAssetId\":1},{\"assetId\":23,\"isOnHold\":true}]}"};
 api.Load("Test",(url,body)=>Task.FromResult(pages[pageIndex++])).Wait();
 Check(api.ids.Count==2&&api.held==1,"mocked pages, copies, holds");
 Application.EnableVisualStyles();
 using(var lookupForm=new TradeLens(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"))))lookupForm.CatalogCheck(gc,Check);
 using(var w=new TradeLens(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")))){
 w.GetType().GetField("sample",flags).SetValue(w,true);call(w,"ResetItems");
 Check(w.Controls.OfType<Button>().Count(x=>x.Text=="Credits")==1,"credits button");
 using(var dlg=(Form)w.GetType().GetMethod("CreateCredits",flags).Invoke(w,null)){
 var credits=dlg.Controls.OfType<Label>().Select(x=>x.Text).ToArray();
 Check(credits.Contains("Creator - u1u @systxm on discord")&&credits.Contains("Item data provided by the Rolimon's API"),"creator and Rolimon's API credits");
 dlg.StartPosition=FormStartPosition.Manual;dlg.Location=new Point(-3000,-2000);dlg.Show();Application.DoEvents();
 using(var b=new Bitmap(dlg.Width,dlg.Height)){dlg.DrawToBitmap(b,new Rectangle(Point.Empty,dlg.Size));b.Save("credits.png");}
 }
 Check(w.Controls.OfType<PictureBox>().Any(x=>x.AccessibleName=="TradeLens"&&x.Image!=null),"embedded Roblox Font wordmark");

 var bag=(DataGridView)field(w,"bag");var give=(DataGridView)field(w,"give");var targets=(DataGridView)field(w,"targets");
 Check(give.Rows.Count==4&&targets.Rows.Count>0,"automatic upgrade");
 Check(targets.Rows[1].Cells["Preview"].Value is Image&&targets.Rows[0].Cells["Preview"].Value==null,"upgrade image and clean summary row");
 for(int i=0;i<4;i++){
 bag.Rows[i].Cells[0].Value=true;Check(give.Rows.Count==i+1&&targets.Rows.Count>0,"selected "+(i+1));}
 call(w,"ClearChecks");Check(give.Rows.Count==4&&((Label)field(w,"action")).Text.StartsWith("Automatic"),"restore automatic");
 w.GetType().GetField("busy",flags).SetValue(w,true);w.StartPosition=FormStartPosition.Manual;w.Location=new Point(-3000,-2000);w.ShowInTaskbar=false;w.Show();Application.DoEvents();using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save("preview.png");}
 w.CheckRestorePaint(Check);w.CheckScale(Check);w.TestScanner(Check);w.CheckV12(Check);w.TestMarket(Check);
 w.BotCheck15(Check);
 var mode=(ComboBox)field(w,"size");
 bag.Rows[0].Cells[0].Value=true;bag.Rows[1].Cells[0].Value=true;
 foreach(int n in new[]{3,4,4}){
  mode.SelectedItem="Downgrade to "+n;
  Check(targets.Rows.Cast<DataGridViewRow>().Where(r=>r.Tag is Item).All(r=>r.Cells["Preview"].Value is Image),"downgrade images");
  int k=give.Rows.Count;
  long cost=k==2?2050:3150;
  Check(targets.Rows.Count>0&&targets.Rows.Count%(n+1)==0&&mode.Text=="Downgrade to "+n,"return count "+k+" to "+n);
  for(int j=0;j<targets.Rows.Count;j+=n+1){
   var items=targets.Rows.Cast<DataGridViewRow>().Skip(j+1).Take(n).Select(row=>(Item)row.Tag).ToArray();
   var total=items.Sum(x=>x.Price);
   if(total<cost||total*100>cost*105||items.Distinct().Count()!=n||items.Any(it=>give.Rows.Cast<DataGridViewRow>().Any(r=>r.Tag==it)))throw new Exception("Invalid downgrade");
  }
  if(n==4&&k==2)bag.Rows[2].Cells[0].Value=true;
 }
 Check(give.Rows.Count==3&&((Label)field(w,"detail")).Text.Contains(3150.ToString("N0")),"combined cost and range");
 using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save("downgrade.png");}
 mode.SelectedIndex=0;Check(targets.Rows.Count>0&&((Label)field(w,"action")).Text.Contains("Upgrade"),"switch back to upgrade");
 call(w,"ClearChecks");
 var aa=new Item{id="101",value=1000,rap=990,d=2};var bb=new Item{id="102",value=1100,rap=1200,d=4};
 Check(new Evaluation(new[]{aa},new[]{bb},0,0).verdict=="Win","win verdict");
 Check(new Evaluation(new[]{bb},new[]{aa},0,0).verdict=="Loss","loss verdict");
 Check(new Evaluation(new[]{aa},new[]{bb},100,0).verdict=="Fair","fair verdict");
 Check(new Evaluation(new[]{bb},new[]{aa},0,100).received==1070,"incoming Robux fee");
 bb.projected=true;Check(new Evaluation(new[]{aa},new[]{bb},0,0).notes.Any(t=>t.Contains("Projected")),"projected warning");
 var hist=Reading.Parse(@"var chart_data = {""nominal_scan_time"":[1700000000,1700086400000],""value"":[1500,1600],""rap"":[1200,1280],""num_limiteds"":[4,5]};");
 Check(hist.Count==2&&hist.Last().count==5&&hist.Last().time==1700086400,"history fields and timestamps");
 var links=Thumbs.Links(@"{""data"":[{""state"":""Completed"",""targetId"":123,""imageUrl"":""https://tr.rbxcdn.com/test""},{""state"":""Pending"",""targetId"":124}]}");
 Check(links.Count==1&&links.ContainsKey("123"),"thumbnail IDs");
 bag.Rows[0].Cells[0].Value=true;bag.Rows[1].Cells[0].Value=true;mode.SelectedItem="Downgrade to 3";
 w.GetType().GetField("busy",flags).SetValue(w,false);call(w,"State");
 ((Button)field(w,"searchTab")).PerformClick();
 ((TextBox)field(w,"search")).Text="cap";Application.DoEvents();
 var list=(ListBox)field(w,"results");Check(list.Visible&&!bag.Visible&&list.Items.Count>=2,"search results");
 using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save("search.png");}
 var hidden="{\"data\":["+String.Join(",",Enumerable.Repeat("{\"owner\":null,\"id\":123}",100))+"],\"nextPageCursor\":\"page2\"}";
 const string listedJson=@"{""data"":[{""seller"":{""sellerId"":789,""sellerType"":""User"",""name"":""SampleUser""}},{""seller"":{""sellerId"":789,""sellerType"":""User""}},{""seller"":{""sellerType"":""Group"",""sellerId"":99}}],""nextPageCursor"":""s2""}";
 Func<string,string,Task<string>> mockLookup=(url,body)=>Task.FromResult(url.Contains("/owners?")?hidden:url.Contains("/details")?@"{""CollectibleItemId"":""12345678-1234-1234-1234-123456789abc""}":url.Contains("/resellers?")?listedJson:"{}");
 var listed=OwnersPage.Load("67494312","",false,"",mockLookup,()=>true).Result;
 Check(listed.sellers&&listed.names[789]=="SampleUser"&&listed.copies[789]==2&&listed.copies.Count==1&&listed.next=="s2","100 hidden records trigger public sellers without private IDs");
 var nextListing=OwnersPage.Load("67494312",listed.next,true,listed.listingId,(url,body)=>Task.FromResult(url.Contains("cursor=s2")&&url.Contains("/resellers?")?listedJson:"{}"),()=>true).Result;
 Check(nextListing.copies[789]==2,"seller pagination stays separate");
 var empty=OwnersPage.Load("67494312","",false,"",(url,body)=>Task.FromResult(url.Contains("/owners?")?hidden:"{}"),()=>true).Result;
 Check(!empty.sellers&&empty.next=="page2"&&empty.copies.Count==0,"failed fallback preserves owner pagination");
 var normal=OwnersPage.Load("67494312","",false,"",(url,body)=>Task.FromResult(@"{""data"":[{""owner"":{""id"":123,""name"":""Sample""}}]}"),()=>true).Result;
 Check(!normal.sellers&&normal.copies.ContainsKey(123),"visible owners take priority");

 var owners=OwnersPage.Parse(@"{""data"":[{""owner"":{""id"":123,""type"":""User""}},{""owner"":{""id"":123,""type"":""User""}},{""owner"":null},{""owner"":{""id"":987,""type"":""Group""}}],""nextPageCursor"":""page2""}");
 owners.SetNames(@"{""data"":[{""id"":123,""name"":""Test""}]}");
 Check(owners.copies.Count==1&&owners.copies[123]==2&&owners.names[123]=="Test"&&owners.hidden==2,"public copies and hidden records");
 Check(OwnersPage.Link(123,true)=="https://www.roblox.com/users/123/trade"&&OwnersPage.Link(123,false).EndsWith("/123/profile"),"owner link formats");
 var grid=(DataGridView)field(w,"ownerTable");
 Check(grid.Visible&&grid.Rows.Count==6,"inline demo owners");
 var apply=w.GetType().GetMethod("ApplyOwners",flags);
 apply.Invoke(w,new object[]{owners,""});
 var page2=OwnersPage.Parse(@"{""data"":[{""owner"":{""id"":123}}],""nextPageCursor"":""page2""}");
 apply.Invoke(w,new object[]{page2,"page2"});
 Check(grid.Rows.Count==7&&(int)grid.Rows[6].Cells[1].Value==3&&(string)field(w,"nextOwners")=="","cross-page grouping and cursor stop");
 list.SelectedIndex=1;Check(grid.Rows.Count==6,"clear old owners on selection");

 call(w,"Choose");Check(!bag.Visible&&((PictureBox)field(w,"preview")).Image!=null,"selected image");
 {
 int previous=bag.Rows.Count;
 ((Button)field(w,"addButton")).PerformClick();
 ((Button)field(w,"plannerTab")).PerformClick();
 Check(bag.Rows.Count==previous+1&&give.Rows.Count==2&&mode.Text=="Downgrade to 3","adding from search preserves checked trade");
 Check(!bag.Parent.Bounds.IntersectsWith(((Button)field(w,"plannerTab")).Bounds),"header visible");
 var p=(ProfileView)field(w,"profile");
 Check(p.Visible&&p.Parent.Top+p.Top>=60&&p.Bottom<((Label)field(w,"action")).Top&&bag.Visible,"inline profile above trade controls");
 foreach(var btn in (Button[])field(p,"periods"))btn.PerformClick();
 Check(((Label)field(p,"hover")).Text.Contains("RAP"),"graph rendering and ranges");
 ((Button)field(w,"assistTab")).PerformClick();call(w,"UseChecked");
 var database=(System.Collections.Generic.Dictionary<string,Item>)field(w,"db");
 var set=w.GetType().GetMethod("SetSlot",flags);
 set.Invoke(w,new object[]{1,0,database["21"]});
 Application.DoEvents();
 Check(((Label)field(w,"verdict")).Text=="Win","checked inventory transfer");
 using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save("trade.png");}
 call(w,"Swap");Check(((Label)field(w,"verdict")).Text=="Loss","swap");
 var big=new Item{value=2000,rap=1950,d=3,t=2};
 var little=new Item{value=995,rap=920,d=2,t=2};
 var premium=new Item{value=1100,rap=1000,d=3,t=2};
 Check(new Evaluation(new[]{little,little},new[]{big},0,0).notes[0].StartsWith("Good upgrade"),"good upgrade");
 Check(new Evaluation(new[]{premium,premium},new[]{big},0,0).notes[0].StartsWith("Bad upgrade"),"bad upgrade");
 Check(new Evaluation(new[]{big},new[]{little,little},0,0).notes[0].StartsWith("Bad downgrade"),"bad downgrade");
 Check(new Evaluation(new[]{big},new[]{premium,premium},0,0).notes[0].StartsWith("Good downgrade"),"good downgrade");
 var inventoryList=(ListBox)field(w,"personalItems");
 Check(inventoryList.Items.Count>=4,"inventory panel");
 call(w,"ClearTrade");
 var pick=w.GetType().GetMethod("PickPersonal",flags);
 pick.Invoke(w,new object[]{0});pick.Invoke(w,new object[]{0});
 Check(((System.Collections.Generic.Dictionary<string,int>)field(w,"available"))[((Item)inventoryList.Items[0]).id]==0,"personal copy reserved");
 var firstItem=(Item)inventoryList.Items[0];
 set.Invoke(w,new object[]{1,0,firstItem});
 var quick=w.GetType().GetMethod("Quick",flags);
 quick.Invoke(w,new object[]{0,100});
 Check(((Label)field(w,"verdict")).Text=="Loss","quick Robux outgoing");
 quick.Invoke(w,new object[]{1,-1});
 Check(((Label)field(w,"difference")).Text.StartsWith("0 "),"fee-aware auto balance");
 quick.Invoke(w,new object[]{1,0});quick.Invoke(w,new object[]{0,0});
 Check(((Label)field(w,"verdict")).Text=="Fair","clear both amounts");
 var serial=(int)field(w,"lookupSerial");
 int beforePersonal=bag.Rows.Count;
 w.ReadPersonal("123",serial,(url,body)=>Task.FromResult(@"{""data"":[{""assetId"":22},{""assetId"":22},{""assetId"":23,""isOnHold"":true}]}")).Wait();
 Check(inventoryList.Items.Count==2&&((System.Collections.Generic.Dictionary<string,int>)field(w,"available"))["23"]==0&&bag.Rows.Count==beforePersonal&&((System.Collections.Generic.Dictionary<string,int>)field(w,"available"))["22"]==2,"independent inventory, copies and holds");

 w.GetType().GetMethod("OpenPicker",flags).Invoke(w,new object[]{0,1});
 ((TextBox)field(w,"filter")).Text="cap";
 Check(((ListBox)field(w,"pickerList")).Items.Count>=2,"assistant catalog search");
 using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save("choose.png");}
 Check((string)field(w,"activeTab")=="Trade Assistant","activity follows active tab");
 ((Button)field(w,"discordTab")).PerformClick();
 Check(Community14.Count(@"{""id"":""1581984670332096574"",""presence_count"":125}")==125,"Discord public Home count");
 Check(Community14.Html.Contains("https://discord.com/widget?id=1581984670332096574&theme=dark")&&Community14.Html.Contains("width=\"350\" height=\"500\"")&&Community14.Html.Contains("sandbox=\"allow-popups allow-popups-to-escape-sandbox allow-same-origin allow-scripts\""),"official dark widget and sandbox");
 bool wrongServer=false;try{Community14.Count(@"{""id"":""1"",""presence_count"":1}");}catch(FormatException){wrongServer=true;}Check(wrongServer,"reject unrelated Discord server");
 Check(((Panel)field(w,"discordView")).Visible&&((Label)field(w,"previewTab")).Text=="Discord","Discord tab and preview");
 using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save("discord-preview.png");}
 var discordPrices=new System.Collections.Generic.Dictionary<string,Item>{{"22",new Item{value=1000,rap=900}}};
 Func<string,string,Task<string>> reply=(url,body)=>Task.FromResult(url.Contains("usernames")?@"{""data"":[{""id"":345}]}":@"{""data"":[{""assetId"":22},{""assetId"":22,""isOnHold"":true}]}");
 Check(!((Panel)field(w,"discordView")).Controls.OfType<Panel>().SelectMany(cardPanel=>cardPanel.Controls.Cast<Control>()).Any(childLabel=>childLabel.Text.Contains(PresenceClient.AppId)||childLabel.Text.Contains("Application ID")),"Discord application ID hidden");
 w.FetchDiscord("@Example",discordPrices,reply,0).Wait();call(w,"UpdatePreview");
 Check(((Label)field(w,"accountStats")).Text.Contains(2000.ToString("N0"))&&((Label)field(w,"previewStats")).Text=="","Discord username and unshared totals");
 w.GetType().GetField("currentUser",flags).SetValue(w,"DifferentPlannerAccount");
 call(w,"ResetItems");call(w,"UpdatePreview");
 Check(((Label)field(w,"accountStats")).Text.Contains("@Example")&&((Label)field(w,"accountStats")).Text.Contains(1800.ToString("N0")),"Planner reset preserves Discord account and RAP");
 w.FetchDiscord("987",discordPrices,reply,0).Wait();call(w,"UpdatePreview");
 Check(((Label)field(w,"accountStats")).Text.Contains("ID 987")&&(string)field(w,"currentUser")=="DifferentPlannerAccount","Discord ID does not modify Planner");
 call(w,"ClearDiscordAccount");w.FetchDiscord("987",discordPrices,reply,0).Wait();
 Check((string)field(w,"discordStats")=="","clear rejects stale lookup");
 var state=new WatchState();
 var prices=new System.Collections.Generic.Dictionary<string,Item>();
 prices["22"]=new Item{name="Example",value=1000,rap=900};
 Check(state.Scan(new[]{"22","22"},prices,true,true,true).Count==0,"silent baseline");
 prices["22"]=new Item{name="Example",value=1100,rap=850};
 var changes=state.Scan(new[]{"22"},prices,true,true,true);
 Check(changes.Count==2&&changes[0].ColorCode==AlertCard.Green&&changes[1].ColorCode==AlertCard.Red,"mixed price changes");
 var cardJson=WatchState.Payload(changes[1].Embed("123","https://tr.rbxcdn.com/test"));
 Check(cardJson.Contains("thumbnail")&&cardJson.Contains("Old RAP")&&cardJson.Contains("Estimated Sale Price")&&cardJson.Contains("400")&&cardJson.Contains("rolimons.com/item/22"),"RAP alert embed");
 Check(state.Scan(new[]{"22"},prices,true,true,true).Single().ColorCode==AlertCard.Blue,"confirmed departure");
 Check(state.Scan(new[]{"22"},prices,true,true,true).Count==0,"no duplicate departure");
 Check(WatchState.Valid("https://discord.com/api/webhooks/123456789012345678/abcdefghijklmnopqrstuv")&&!WatchState.Valid("https://example.com/api/webhooks/123456789012345678/abcdefghijklmnopqrstuv"),"Discord URL validation");
 var byId=new Api();
 byId.LoadId(123,(url,body)=>{Check(url.Contains("/users/123/assets/collectibles"),"numeric ID lookup");return Task.FromResult("{\"data\":[]}");}).Wait();
 ((Button)field(w,"hookTab")).PerformClick();Application.DoEvents();
 Check(((Panel)field(w,"hooks")).Visible&&((TextBox)field(w,"hookUrl")).UseSystemPasswordChar,"webhook tab and masked URL");
 using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save("webhook-preview.png");}
 ((Button)field(w,"testWebhook")).PerformClick();
 var testLog=(TextBox)field(w,"watchLog");
 Check(testLog.Text.Contains("Test skipped"),"invalid webhook test blocked");
 var testUrl=(TextBox)field(w,"hookUrl");
 testUrl.Text="https://discord.com/api/webhooks/123456789012345678/abcdefghijklmnopqrstuv";
 int sentTests=0;
 w.TestDiscordHook((endpoint,payload)=>{
 if(endpoint==testUrl.Text+"?wait=true"&&payload.ReadAsStringAsync().Result.Contains("TradeLens webhook test")&&payload.ReadAsStringAsync().Result.Contains("embeds"))sentTests++;
 return Task.FromResult(new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK));
 }).Wait();
 Check(sentTests==1&&testLog.Text.Contains("test delivered")&&field(w,"watch")==null,"single test message without monitoring");
 w.TestDiscordHook((endpoint,payload)=>Task.FromResult(new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.NotFound))).Wait();
 Check(testLog.Text.Contains("404")&&!testLog.Text.Contains(testUrl.Text)&&((Button)field(w,"testWebhook")).Enabled,"webhook errors and retry");testUrl.Clear();

 call(w,"ClearTrade");Check(((Label)field(w,"verdict")).Text=="Trade verdict","reset");
 string testFolder=Path.Combine(Path.GetTempPath(),"TradeLensThemeTests-"+Guid.NewGuid().ToString("N"));
 w.GetType().GetField("folder",flags).SetValue(w,testFolder);
 ((Button)field(w,"themeTab")).PerformClick();Application.DoEvents();
 Check(((Panel)field(w,"themePage")).Visible&&!w.Controls.OfType<Button>().Any(b=>b.Text.Contains("demo")),"Themes replaces demo");
 var allPresets=(Button[])field(w,"presets");
 Check(allPresets.Length==10,"ten preset choices");
 foreach(Button preset in allPresets) {preset.PerformClick();Application.DoEvents();}
 ((Control)field(w,"source")).Text="Offline test data";
 var scope=(ComboBox)field(w,"themeScope");
 scope.SelectedIndex=0;allPresets[0].PerformClick();
 using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save("themes.png");}
 scope.SelectedIndex=2;allPresets[2].PerformClick();
 Check(((Panel)field(w,"planner")).BackColor==new Palette(2)[0]&&((Panel)field(w,"assistant")).BackColor==new Palette(0)[0],"preset scoped to Planner");
 var hexInputs=(TextBox[])field(w,"codes");
 hexInputs[5].Text="#EFAFED";
 w.GetType().GetMethod("SetHex",flags).Invoke(w,new object[]{5});
 Check(((Label)field(w,"action")).ForeColor==Palette.Parse("EFAFED"),"hex color applied");
 allPresets[4].PerformClick();
 w.GetType().GetMethod("ChangeTheme",flags).Invoke(w,new object[]{-1});
 Check(((Label)field(w,"action")).ForeColor==Palette.Parse("EFAFED"),"custom palette retained");
 ((Button)field(w,"plannerTab")).PerformClick();Application.DoEvents();
 using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save("themedplanner.png");}
 string dummyUrl="https://discord.com/api/webhooks/123456789012345678/abcdefghijklmnopqrstuv";
 TradeLens.TestAccounts13(Check,Path.Combine(testFolder,"accounts13"));
 TradeLens.CheckSync(Check,Path.Combine(testFolder,"sync"));
 using(var saveForm=new TradeLens(testFolder)){
  ((TextBox)field(saveForm,"user")).Text="PlannerOne";
  ((TextBox)field(saveForm,"discordAccount")).Text="DiscordTwo";
  ((TextBox)field(saveForm,"watchId")).Text="12345";
  ((TextBox)field(saveForm,"personalName")).Text="Third";
  ((TextBox)field(saveForm,"hookUrl")).Text=dummyUrl;
  ((CheckBox)field(saveForm,"rises")).Checked=false;
  ((TextBox)field(saveForm,"search")).Text="Example";
  prices["22"].id="22";prices["22"].key="example";
  saveForm.GetType().GetField("real",flags).SetValue(saveForm,prices);
  File.WriteAllLines(Path.Combine(testFolder,"selection.txt"),new[]{"22","22"});
  call(saveForm,"ResetItems");
  ((DataGridView)field(saveForm,"bag")).Rows[0].Cells[0].Value=true;
  saveForm.GetType().GetMethod("SetSlot",flags).Invoke(saveForm,new object[]{0,1,prices["22"]});
  saveForm.SaveTestOffer(Check);call(saveForm,"SaveInputs");
  Check(!File.ReadAllText(Path.Combine(testFolder,"inputs-v1.dat")).Contains(dummyUrl),"encrypted inputs");
 }
 using(var fresh=new TradeLens(testFolder)){
 Check(((TextBox)field(fresh,"user")).Text=="PlannerOne"&&((TextBox)field(fresh,"discordAccount")).Text=="DiscordTwo"&&((TextBox)field(fresh,"personalName")).Text=="Third","independent account inputs");
 Check(((TextBox)field(fresh,"watchId")).Text=="12345"&&((TextBox)field(fresh,"hookUrl")).Text==dummyUrl&&!((CheckBox)field(fresh,"rises")).Checked&&field(fresh,"watch")==null,"restore webhook without starting");
 fresh.GetType().GetField("real",flags).SetValue(fresh,prices);call(fresh,"ResetItems");
 Check(((TextBox)field(fresh,"search")).Text=="Example"&&true.Equals(((DataGridView)field(fresh,"bag")).Rows[0].Cells[0].Value),"search and checked copy");
 var draft=((Array)field(fresh,"halves")).GetValue(0);
 Check(((Item[])draft.GetType().GetField("items").GetValue(draft))[1].id=="22","draft restored");
 fresh.CheckTestOffer(Check);
 fresh.CheckRestart(Check,testFolder);
 ((TextBox)field(fresh,"hookUrl")).Clear();call(fresh,"SaveInputs");
 using(var cleared=new TradeLens(testFolder))Check(((TextBox)field(cleared,"hookUrl")).Text=="","forget webhook");
 fresh.GetType().GetField("folder",flags).SetValue(fresh,testFolder);call(fresh,"LoadTheme");
 Check(((Label)field(fresh,"action")).ForeColor==Palette.Parse("EFAFED"),"color persistence");
 fresh.GetType().GetField("busy",flags).SetValue(fresh,true);
 fresh.StartPosition=FormStartPosition.Manual;fresh.Location=new Point(-3000,-2000);fresh.ShowInTaskbar=false;
 fresh.Show();Application.DoEvents();Check(((Panel)field(fresh,"home")).Visible,"launch dashboard");
 var baseline=new WatchState();baseline.ready=true;
 fresh.GetType().GetField("watch",flags).SetValue(fresh,baseline);
 var ticking=(System.Windows.Forms.Timer)field(fresh,"watchTimer");
 ticking.Start();fresh.Close();Application.DoEvents();
 Check(!fresh.Visible&&!fresh.IsDisposed&&((NotifyIcon)field(fresh,"tray")).Visible&&ticking.Enabled&&field(fresh,"watch")==baseline,"close keeps monitoring and baseline");
 call(fresh,"RestoreWindow");
 Check(fresh.Visible&&!((NotifyIcon)field(fresh,"tray")).Visible&&ticking.Enabled,"restore without restarting");
 fresh.Close();call(fresh,"StopFromTray");
 Check(fresh.Visible&&!ticking.Enabled&&field(fresh,"watch")==null,"stop from tray");
 fresh.GetType().GetField("watch",flags).SetValue(fresh,baseline);
 ticking.Start();fresh.Close();call(fresh,"QuitFromTray");
 Check(fresh.IsDisposed&&field(fresh,"watch")==null,"quit from tray");
 }

 }

 }
 }
}


partial class TradeLens {
 // Hosted desktops can clamp the outer window. Exercise the requested client layout directly.
 void PreviewLayout(int w,int h){
  ClientSize=new Size(w,h);Application.DoEvents();
  LayoutWorkspace(w,h);
  if(home.Height!=h-60)throw new Exception("Dashboard height mismatch "+home.Height);
 }
 internal void TestMarket(Action<bool,string> check){
  var start=Reading.Now-3600;
  for(int j=0;j<8;j++){
   var f=PriceFrame.From(db,start+j*450);
   foreach(var pair in f.prices)pair.Value[1]+=((int.Parse(pair.Key)+j*3)%11-5)*24;
   frames.Add(f);
  }
  frames.Add(PriceFrame.From(db,Reading.Now));marketStamp=Reading.Now;
  CheckRelease12(check);OpenMarket();marketView.SelectedIndex=2;
  check(marketRows.Items.Count>0&&marketRows.Items.Cast<Item>().All(x=>Movement(x)>0),"ranked RAP gainers");
  marketView.SelectedIndex=3;check(marketRows.Items.Count>0&&marketRows.Items.Cast<Item>().All(x=>Movement(x)<0),"RAP losers");
  marketView.SelectedIndex=0;marketQuery.Text="Azure Crown";star.PerformClick();goalButton.PerformClick();
  marketQuery.Clear();marketView.SelectedIndex=1;
  check(marketRows.Items.Count==1&&goalId=="0"&&whatText.Text.Contains("1,100"),"watchlist goal and simulation");

  var oldSize=ClientSize;
  PreviewLayout(1450,800);
  var marketButton=nav12.Single(b=>b.Text=="Market");
  var watchButton=sideLinks.Single(b=>b.Text=="Watchlist");
  marketQuery.Text="Azure Crown";marketButton.PerformClick();
  check(marketPage.Visible&&marketView.SelectedIndex==0&&marketQuery.Text==""&&marketRows.Items.Count==db.Count&&marketButton.BackColor==themes[0][5],"Market opens all items after filtered Watchlist");
  watchButton.PerformClick();
  check(marketView.SelectedIndex==1&&marketRows.Items.Count==1&&Picked==db["0"]&&watchButton.BackColor==themes[0][5],"Watchlist still opens saved items");
  OpenHome();PreviewLayout(1130,720);marketButton.PerformClick();
  check(marketPage.Visible&&marketView.SelectedIndex==0&&marketRows.Items.Count==db.Count&&stars.Contains("0"),"compact Market resets remembered Watchlist without removing stars");
  ClientSize=oldSize;ArrangeRail();
  marketView.SelectedIndex=0;source.Text="Sample prices";marketRows.SelectedItem=db["0"];Application.DoEvents();
  using(var b=new Bitmap(Width,Height)){DrawToBitmap(b,new Rectangle(Point.Empty,Size));b.Save("market10.png");}
  check(stats14[0].HasValue&&stats14[1]>0&&stats14[2]>0,"summary uses matched price snapshots");
  quick14[1].PerformClick();check(marketRows.Items.Count==1,"watchlist shortcut");quick14[0].PerformClick();marketRows.SelectedItem=db["0"];
  sellers14=OwnersPage.Parse(@"{""data"":[{""price"":990,""seller"":{""sellerId"":77,""name"":""SampleSeller""}}]}",true);
  foreach(var wh in new[]{new Size(1130,670),new Size(2560,1550),new Size(1450,830)}){
   PreviewLayout(wh.Width,wh.Height);
   check(marketRows.Right<hero14.Left&&itemPlot.Height>=100&&lower14.Bottom<marketNote.Top&&marketRoblox.Right<=hero14.Width&&marketRows.Top>marketCount.Bottom,"market fit "+wh.Width);
   using(var bmp=new Bitmap(Width,Height)){DrawToBitmap(bmp,new Rectangle(Point.Empty,Size));bmp.Save("market14-"+wh.Width+".png");}
  }
  compare14.PerformClick();marketRows.SelectedItem=db["1"];check(tab14==2&&pinned14=="0"&&Picked.id=="1","market compare pin");
  ranges14[0].PerformClick();check(range14==0&&itemPlot.Height>=100&&hero14.Bottom<chart14.Top&&chart14.Bottom<lower14.Top,"market range and layout");
  tabs14[1].PerformClick();check(change.Visible&&whatText.Visible,"price scenario panel");tabs14[0].PerformClick();
  marketView.SelectedIndex=7;check(marketRows.Items.Count==4,"portfolio filter");
  ToolsChecks(check);OpenAssistant();SetSlot(0,0,db["0"]);SetSlot(1,0,db["1"]);premium.Value=10;
  check(targetPrice.Text.Contains("50 short"),"target gain calculator");
  SaveOffer();SetSlot(1,0,db["3"]);SaveOffer();
  using(var timer=new System.Windows.Forms.Timer{Interval=150}){
   timer.Tick+=(sender,ev)=>{timer.Stop();var dlg=Application.OpenForms.Cast<Form>().First(form=>form.Text.Contains("Offer journal"));
    check(dlg.Controls.OfType<DataGridView>().First().Rows.Count==2,"compare saved trades");
    dlg.Close();
   };timer.Start();JournalDialog();
  }
  premium.Value=5;ClearTrade();journal.Clear();
  stars.Clear();goalId=null;frames.Clear();marketStamp=0;Switch(false);
  check(!marketPage.Visible,"market navigation");
 }
 internal void SaveTestOffer(Action<bool,string> check){
  CachePlayer("Player",321,new[]{"22","22"});Alert12("Test alert");extra.undo12=new[]{new[]{"22"}};
  stars.Add("22");goalId="22";notifyStars.Checked=true;
  halves[1].items[0]=db["22"];halves[1].robux.Value=100;
  check(SaveOffer()&&journal[0].received-journal[0].cost==70,"offer saved with fee");
  RecordPrices(db,Reading.Now-600);CatalogStamp(Reading.Now);LoadFrames();
  check(frames.Count==2,"local price snapshots");
 }
 internal void CheckTestOffer(Action<bool,string> check){
  check(extra.players.Single().ids.Length==2&&extra.inbox.Single().Contains("Test alert")&&extra.undo12.Single().Single()=="22","v12 data persistence");
  check(stars.Contains("22")&&goalId=="22"&&notifyStars.Checked&&journal.Count==1,"restore market and journal");
  ClearTrade();RecallOffer(journal[0]);check(halves[1].Cash==100&&halves[0].Filled.Length==1&&journal[0].Reprice(db).delta==70,"trade replay");
  var state=new WatchState();var alerts=new System.Collections.Generic.List<AlertCard>();
  state.AddWatched(alerts,stars,db,true,true);check(alerts.Count==0,"watchlist silent baseline");
  var moved=db.ToDictionary(p=>p.Key,p=>new Item{id=p.Key,name=p.Value.name,rap=p.Value.rap+25,value=p.Value.value});
  state.AddWatched(alerts,stars,moved,true,true);check(alerts.Count==1&&alerts[0].fromWatchlist,"watchlist price change");
  state.AddWatched(alerts,stars,db,true,true);check(alerts.Count==1,"duplicate watch alerts suppressed");
 }
}
partial class TradeLens {
 internal void ToolsChecks(Action<bool,string> check){
  var one=db["0"];var two=db["1"];
  var test=TradeAd.Parse("{\"trade_ads\":[[44,1700000000,44,\"Demo\",[1],[0,0],[]]]}").Single();
  check(!test.Match(new[]{one})&&test.Match(new[]{one,one})&&test.give.Single()=="1","trade ads match duplicate quantities");
  var currentAd=TradeAd.Parse(@"{""trade_ads"":[[44,1700000000,44,""Demo"",{""items"":[1],""robux"":90},{""items"":[0],""tags"":[5]}]]}").Single();
  check(currentAd.offeredCash==90&&currentAd.tags=="upgrade"&&currentAd.Match(owned),"object trade ads with tags and Robux");
  ads=new System.Collections.Generic.List<TradeAd>{test,currentAd};
  var page=OwnersPage.Parse("{\"data\":[{\"price\":123},{\"price\":110}]}",true);
  check(page.lowest==110,"lowest resale listing");
  var prices14=OwnersPage.Parse(@"{""data"":[{""price"":450,""seller"":{""sellerId"":77,""sellerType"":""User""}},{""price"":200,""seller"":{""sellerId"":77}},{""price"":100},{""seller"":{""sellerId"":81}}]}",true);
  check(prices14.offers.Count==2&&prices14.offers[0].Item1==77&&prices14.offers[0].Item2==200&&prices14.offers[1].Item2==450,"seller prices sorted without hidden or missing quotes");
  check(Volume("{\"volumeDataPoints\":[{\"date\":\"2026-05-01T00:00:00Z\",\"value\":10},{\"date\":\"2026-05-10T00:00:00Z\",\"value\":4}]}",new DateTime(2026,5,11))==4,"rolling sales window");
  check(ReleaseVersion("{\"tag_name\":\"v11.0.2\"}")>new Version(11,0,1,0),"release comparison");
  extra.practice=new[]{"0"};SetSlot(0,0,one);SetSlot(1,0,two);
  check(PracticeSwap()&&extra.practice.Single()=="1"&&owned.First()==one&&!PracticeSwap(),"practice inventory isolated");
  ClearTrade();
  extra.compare=new[]{"0","1","2"};
  for(int i=0;i<sections.Length;i++){
   OpenTools(i);Application.DoEvents();
   check(toolsPage.Visible&&desk.Controls.Count>0,"tools page "+sections[i]);
   using(var b=new Bitmap(Width,Height)){DrawToBitmap(b,new Rectangle(Point.Empty,Size));b.Save("tools"+i+".png");}
  }
  var testState=new WatchState();var now=new DateTime(2026,5,10,19,0,0);
  extra.daily=extra.celebrate=true;extra.milestones="1500";extra.levels["0/0"]=one.rap+1;
  ExtraAlerts(testState,new[]{"0"},db,55,now);check(outbox.Count==1,"daily summary");
  one.rap+=5;ExtraAlerts(testState,new[]{"0","1"},db,55,now);
  check(outbox.Count==3,"price crossing and milestone");ExtraAlerts(testState,new[]{"0","1"},db,55,now);
  check(outbox.Count==3,"no duplicate daily summary or targets");
  one.rap-=5;outbox.Clear();extra=new ExtraSettings();ads=null;Switch(false);
 }
}
partial class TradeLens {
 internal void CatalogCheck(string raw,Action<bool,string> check){
  real=ReadPrices(raw);ResetItems();
  var crown=new Item{id="10159600649",name="8-Bit Royal Crown"};
  check(ListingUrl(crown,false)=="https://www.rolimons.com/item/10159600649"&&ListingUrl(crown,true)=="https://www.roblox.com/catalog/10159600649","crown external listing URLs");
  check(ListingUrl(new Item{id="123",bundle="789"},true)=="https://www.roblox.com/bundles/789"&&ListingUrl(new Item{id="123",bundle="789"},false)=="https://www.rolimons.com/bundle/789","bundle aliases link to both platforms");
  search.Text="zzzzzznonexistent123456";check(!searchRolimons.Enabled&&!searchRoblox.Enabled,"no stale search links");
  search.Text="The Jade Catseye";
  check(searchRolimons.Enabled&&searchRoblox.Enabled&&ListingUrl(chosen,true)=="https://www.roblox.com/bundles/939596"&&ListingUrl(chosen,false)=="https://www.rolimons.com/bundle/939596","search links for unpriced bundle");
  check(chosen!=null&&chosen.id=="b:939596"&&!addButton.Enabled,"offline bundle metadata without invented prices");
  search.Text="3727395";check(chosen!=null&&chosen.name=="Signature Kicks","bundle ID search");
  search.Text="6386515563933";check(chosen!=null&&chosen.name=="Blue Galaxy Gaze","bundle alias lookup");
  foreach(string q in new[]{"gold clockwork headphones","GCWHP","16477149823","gold headphones","Gold Clockwork Head Phones","clockwork gold"}){
   search.Text=q;filter.Text=q;
   if(q=="gold headphones")check(chosen.name=="Gold Headphones","exact title ranks before partial matches");
   else check(chosen!=null&&chosen.id=="16477149823","headphones top match "+q);
   check(results.Items.Cast<Item>().Any(x=>x.id=="16477149823")&&pickerList.Items.Count==1&&((Item)pickerList.Items[0]).id=="16477149823","Item Search and Assistant "+q);
  }
  AddItem();check(owned.Single().Price==7000,"headphones priced in Planner");
  search.Text="pending price";AddItem();
  check(chosen.id=="80000000001"&&!addButton.Enabled&&owned.Count==1&&!db.ContainsKey(chosen.id),"unpriced searchable without zero-value trades");
  check(db["12345"].Price==555,"short RAP-only record");
 }
}

partial class TradeLens {
 internal void CheckV12(Action<bool,string> check){
  var original=ClientSize;
  foreach(int width in new[]{1130,1310}){
   PreviewLayout(width,720);
   check(nav12.All(b=>b.Visible&&!planner.Bounds.IntersectsWith(b.Bounds)&&!refresh.Bounds.IntersectsWith(b.Bounds)),"navigation "+width);
  }
  OpenStudio();query12.Text="Mint Fedora";Generate12();
  check(offers12.Rows.Count>0&&review12.Enabled,"builder draft");

  RuleChange(false);Generate12();check(offers12.Rows.Count==0,"block targets");RuleChange(false);
  query12.Text="Azure Crown";RuleChange(true);
  check(bag.Rows[0].Cells[0].ReadOnly&&Unlocked().Count()==3&&BuildFor(db["4"],0).Count==0,"lock outgoing");RuleChange(true);
  AnalyzePartner(new[]{"4","5","5","missing"},"Example",123);
  check(partnerPool.Count==3&&offers12.Rows.Count==2,"partner candidates");
  partner12.Text="Example";AnalyzePartner(new[]{"4","5","6","7"},"Example",123);
  using(var b=new Bitmap(Width,Height)){DrawToBitmap(b,new Rectangle(Point.Empty,Size));b.Save("builder12.png");}
  partner12.Text="new";partner12.Clear();scope12.SelectedIndex=0;query12.Clear();
  check(partnerId==0&&partnerPool.Count==0,"clear partner");
  ClearTrade();premium.Value=5;SetSlot(0,0,db["2"]);SetSlot(1,0,db["0"]);
  check(Counters().Any(a=>a.ask==222&&a.Gain==55),"counter Robux rounding");
  Counter12();Review12();check(assistant.Visible&&halves[1].Cash==222,"review counter");
  SaveOffer();OpenReports();check(anonymous12.Checked&&PeriodOffers().Count==0,"reports exclude drafts");
  journal[0].completed=true;reportKind.SelectedIndex=1;
  check(PeriodOffers().Count==1&&coach12.Text.Contains("fees")&&card12.Image.Width==1600&&card12.Image.Height==900,"wrapped and coach");
  reportRange.SelectedIndex=1;check(PeriodOffers().Count==0,"report period");
  reportKind.SelectedIndex=2;check(card12.Image.Width==1600&&reportNote.Text.Contains("draft"),"Trade ad preview");
  var before15=new Snapshot13();before15.count["a"]=3;before15.price["a"]=100;
  var after15=new Snapshot13();after15.count["a"]=2;after15.price["a"]=115;after15.count["b"]=1;after15.price["b"]=1000;
  check(Changes15(before15,after15)==30,"Exclude incoming and removed copies from calendar");
  var old15=new PriceFrame();old15.prices["item"]=new long[]{100,110};
  check(old15.Get("item",2)==-1&&Flag15(new Item{rap=125},100)=="RAP spike","Legacy price history and spike threshold");
  reportRange.SelectedIndex=0;reportKind.SelectedIndex=0;
  journal.Clear();ClearTrade();Switch(false);ClientSize=original;ArrangeRail();
 }
}

partial class TradeLens {
 void CheckRelease12(Action<bool,string> check){
  var original=ClientSize;
  currentUser="Sample";OpenHome();Application.DoEvents();
  check(home.Visible&&movers.Length==4&&outgoing.Length==4&&incoming.Length==1,"live home recommendations and movers");
  var day=Reading.Now;
  for(int k=0;k<8;k++)db[k.ToString()].limitedSince=day-(k-1)*86400;
  RefreshHome();
  check(recent.Length==7&&recent[0]==db["1"]&&recent.Last()==db["7"],"newest limiteds exclude missing and future dates");
  releasePage=1;check(HomeIds().Take(3).SequenceEqual(new[]{"4","5","6"}),"next page thumbnails");releasePage=0;
  clearing16=true;Run15();check(!running15,"No scan during session cleanup");clearing16=false;
  foreach(int width in new[]{1130,1304,1450}){
   PreviewLayout(width,width!=1450?670:836);
   check(nav12.All(b=>!b.Bounds.IntersectsWith(bell.Bounds))&&timeline.Height>150,"dashboard "+width);
   using(var b=new Bitmap(Width,Height)){DrawToBitmap(b,new Rectangle(Point.Empty,Size));b.Save("home"+width+".png");}
  }
  check(DealsPage16(DealsUrl16)&&!DealsPage16("https://example.org/deals")&&!DealsPage16("http://www.rolimons.com/deals")&&!DealsPage16("https://www.rolimons.com/login"),"Deals address restrictions");
  check(reviewHome.Visible&&summaryHome.Visible&&accountsHome.Visible&&moreHome.Visible&&communityHome.Visible,"Original Home actions");
  check(sideLinks.All(b=>b.Visible)&&groups.All(g=>g.Visible)&&nav12.All(b=>b.Left>=0),"Original sidebar");
  check(feed16==null,"Home does not load deals");
  OpenDeals16();check(feed16.Visible,"Deals opens on demand");feed16.Close();
  var a=db["0"];var b1=db["1"];
  var breakdown=new System.Collections.Generic.List<string>();
  check(Rate12(a,breakdown)<=100&&breakdown.Count==7,"score breakdown");
  a.projected=true;check(Score(a)<=25,"cap projection");a.projected=false;
  check(SuggestedPremium(new[]{a},new[]{a,a})==3,"downgrade estimate");
  SetSlot(0,0,a);SetSlot(1,0,b1);SaveOffer();journal[0].completed=true;
  extra.practice=new[]{"0"};check(PracticeSwap()&&Undo12()&&extra.practice.Single()=="0","simulation undo");extra.practice=new string[0];
  CachePlayer("One",123,new[]{"0","0"});CachePlayer("Two",456,new[]{"1"});CachePlayer("One",123,new[]{"2"});
  check(extra.players.Length==2&&extra.players[0].ids.Single()=="2","account snapshots");
  Alert12("Inventory event");check(extra.unread==1,"notification delivered");
  goalId="5";
  for(int j=0;j<8;j++){
   Insights(j);Application.DoEvents();check(insight.Visible&&!home.Visible&&article.Controls.Count>0,"view "+views[j]);
   if(j==3)check(article.Controls.OfType<DataGridView>().Single().Rows.Count==1,"autopsy completed only");
  }
  check(extra.unread==0,"mark read");
  currentUser="";ClearTrade();OpenHome();reviewHome.PerformClick();check(assistant.Visible&&halves[1].Filled.Length>0,"review recommendation");
  OpenHome();nav12[1].PerformClick();check(!home.Visible&&planner.Visible,"exit home");
  extra.players=new Account12[0];extra.inbox=new string[0];goalId=null;currentUser="";journal.Clear();ClearTrade();Switch(false);ClientSize=original;ArrangeRail();
 }
}

partial class TradeLens {
 internal void TestScanner(Action<bool,string> check){
  OpenAssistant();
  check(assistant.Controls.Find("ScanTrade",true).Length==1,"scanner button in Assistant");
  var words=new System.Collections.Generic.List<ScanWord>{
   new ScanWord("Give",10,10,55,15),new ScanWord("Azure",10,45,50,15),new ScanWord("Crown",65,45,55,15),
   new ScanWord("Azure Crown",10,78,100,15),new ScanWord("Robux 1,250",10,114,130,15),
   new ScanWord("Receive",10,210,65,15),new ScanWord("Silver Wings",10,250,120,17),new ScanWord("RAP 97,650",10,284,130,17)};
  var parsed=TradeScan.Parse(words,db.Values.ToArray(),400,400,0);
  check(parsed.stacked&&parsed.sides[0].Count==2&&parsed.sides[1].Single()==db["1"]&&parsed.cash[0]==1250&&parsed.cash[1]==0,"stacked scan, repeated items and RAP exclusion");
#if WINDOWS_OCR
  if(Environment.GetEnvironmentVariable("TRADELENS_OCR_TEST")=="1"){
   using(var example=new Bitmap(1000,440)){
    using(var g=Graphics.FromImage(example))using(var font=new Font("Segoe UI",20,FontStyle.Bold)){
     g.Clear(Color.FromArgb(28,30,34));
     g.DrawString("You Give",font,Brushes.White,32,24);g.DrawString("You Receive",font,Brushes.White,534,24);
     g.DrawString("Azure Crown",font,Brushes.White,32,140);g.DrawString("Silver Wings",font,Brushes.White,534,140);
     g.DrawString("Robux 250",font,Brushes.White,32,290);g.DrawString("Robux 100",font,Brushes.White,534,290);
    }
    var w=TradeScan.Read(TradeScan.Prepare(example)).GetAwaiter().GetResult();
    Console.WriteLine(String.Join(" ",w.Select(q=>q.text)));
    var found=TradeScan.Parse(w,db.Values.ToArray(),2000,880,0);
    check(found.sides[0].Single()==db["0"]&&found.sides[1].Single()==db["1"]&&found.cash[0]==250&&found.cash[1]==100,"real Windows OCR with both item names and Robux");
    int loops=0;
    using(var t=new System.Windows.Forms.Timer{Interval=160}){
     t.Tick+=(sender,ev)=>{
      var d=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Name=="ScanReview");if(d==null)return;
      var btn=(Button)d.Controls.Find("ApplyScan",true).Single();
      if(!btn.Enabled&&++loops<60)return;
      t.Stop();
      using(var snap=new Bitmap(d.Width,d.Height)){d.DrawToBitmap(snap,new Rectangle(Point.Empty,d.Size));snap.Save("ScannerPreview.png");}
      if(btn.Enabled)btn.PerformClick();else d.Close();
     };t.Start();OpenScan(example,null);
    }
    check(halves[0].Filled.Single()==db["0"]&&halves[1].Filled.Single()==db["1"]&&halves[0].Cash==250&&halves[1].Cash==100,"review and apply screenshot");
   }
  }
#endif
  SetSlot(0,0,db["0"]);
  using(var t=new System.Windows.Forms.Timer{Interval=180}){
   t.Tick+=(s,e)=>{var d=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Name=="ScanReview");if(d==null)return;t.Stop();d.Close();};
   t.Start();((Button)assistant.Controls.Find("ScanTrade",true).Single()).PerformClick();
  }
  check(halves[0].Filled.First()==db["0"],"cancel scan preserves draft");
  ClearTrade();Switch(false);
 }
}


partial class TradeLens {
 internal void CheckRestart(Action<bool,string> check,string path){
  ResumeWatch(false,false);check(watch==null,"saved URL alone stays stopped");
  ChangeWatch(false);check(watch!=null&&watchTimer.Enabled,"monitor enabled and persisted");
  using(var next=new TradeLens(path)){
   next.ResumeWatch(false,false);var first=next.watch;
   next.ResumeWatch(false,false);check(first!=null&&first==next.watch&&next.watchTimer.Enabled&&next.hookUrl.ReadOnly,"restart restores a single active monitor");
   next.ChangeWatch(false);check(next.watch==null&&!next.watchTimer.Enabled,"explicit stop persists");
  }
  using(var again=new TradeLens(path)){again.ResumeWatch(false,false);check(again.watch==null&&!again.watchTimer.Enabled,"restart respects explicit stop");}
  ChangeWatch(false);
 }
}

partial class TradeLens {
 internal void CheckRestorePaint(Action<bool,string> check){
  Switch(false);Application.DoEvents();
  var prior=planner.BackgroundImage;
  var oldLayout=planner.BackgroundImageLayout;
  using(var wall=new Bitmap(80,50)){
   using(var g=Graphics.FromImage(wall))g.Clear(Color.DarkSlateBlue);
   planner.BackgroundImageLayout=ImageLayout.Stretch;planner.BackgroundImage=wall;
   var first=bag.Rows[0];var saved=first.Cells[0].Value;
   first.Cells[0].Value=true;
   Application.DoEvents();
   int navigation=0,grid=0;
   InvalidateEventHandler onNav=(s,e)=>navigation++,onGrid=(s,e)=>grid++;
   nav12[1].Invalidated+=onNav;bag.Invalidated+=onGrid;
   try{
    for(int k=0;k<3;k++){
     OnDeactivate(EventArgs.Empty);OnActivated(EventArgs.Empty);
     check(paintQueued,"focus schedules redraw "+k);
     Application.DoEvents();
    }
    check(!paintQueued&&navigation>=3&&grid>=3,"activation requests redraw of navigation and inventory with wallpaper");
    WindowState=FormWindowState.Minimized;Application.DoEvents();
    check(!settlePaint.Enabled,"no repaint loop while minimized");
    WindowState=FormWindowState.Normal;Application.DoEvents();
    System.Threading.Thread.Sleep(220);Application.DoEvents();
    check(!settlePaint.Enabled&&planner.Visible&&planner.BackgroundImage==wall&&true.Equals(first.Cells[0].Value),"restore keeps theme and checks and settles");
    using(var b=new Bitmap(Width,Height)){DrawToBitmap(b,new Rectangle(Point.Empty,b.Size));b.Save("restore-check.png");}
    Hide();Show();Application.DoEvents();
    check(planner.Visible&&true.Equals(first.Cells[0].Value),"hide and reopen preserves planner state");
   }finally{
    nav12[1].Invalidated-=onNav;bag.Invalidated-=onGrid;first.Cells[0].Value=saved;
    planner.BackgroundImage=prior;planner.BackgroundImageLayout=oldLayout;
   }
  }
 }
 internal void CheckScale(Action<bool,string> check){
  var original=ClientSize;
  OpenAssistant();SetSlot(0,0,db["0"]);SetSlot(1,0,db["1"]);OpenPicker(1,1);
  foreach(var sz in new[]{new Size(2048,1230),new Size(2560,1550),new Size(1706,1010),new Size(1130,670),new Size(1450,830),new Size(2048,1230)}){
   PreviewLayout(sz.Width,sz.Height);var a=halves[0].title.Parent;var b=halves[1].title.Parent;
   check(swapSides.Left>a.Right&&swapSides.Right<b.Left&&a.Width==b.Width&&b.Right==assistant.Width-22&&a.Left==22&&a.Right+50<=b.Left&&b.Bounds.Contains(picker.Bounds)&&pickerList.Bottom<picker.Height&&reasons.Parent.Right==b.Right&&personalItems.Parent.Bottom==reasons.Parent.Bottom&&reasons.Bottom<premium.Top&&personalItems.Bottom<personalItems.Parent.Height,"assistant and picker "+sz.Width);
   check(itemTitle.Right<searchRolimons.Left&&searchRolimons.Right<searchRoblox.Left&&searchRoblox.Right<=catalog.Width&&selectionLabel.Right<star.Left&&selectionLabel.Bottom<marketRolimons.Top&&marketRolimons.Right<marketRoblox.Left&&marketRoblox.Right<=marketRoblox.Parent.Width,"listing buttons fit "+sz.Width);
   check(bag.Right<give.Left&&targets.Bottom<size.Top&&results.Right<ownerTable.Left&&ownerTable.Right<=catalog.Width&&profile.Right==planner.Width-22,"trading lists "+sz.Width);
   check(card12.Width>=704&&choices.Width>=348&&watchLog.Width>=504,"reports builder and alerts "+sz.Width);
   if(sz.Width==2048){using(var bmp=new Bitmap(assistant.Width,assistant.Height)){assistant.DrawToBitmap(bmp,assistant.ClientRectangle);picker.DrawToBitmap(bmp,picker.Bounds);bmp.Save("assistant-wide.png");}}
  }
  OpenPicker(0,1);check(halves[0].title.Parent.Bounds.Contains(picker.Bounds),"left picker aligned");
  picker.Hide();ClearTrade();ClientSize=original;ArrangeRail();Switch(false);
 }
}

partial class TradeLens {
 internal static void CheckSync(Action<bool,string> check,string path){
  var prices=new System.Collections.Generic.Dictionary<string,Item>();
  foreach(var id in new[]{"22","33","44"})prices[id]=new Item{id=id,name="Item "+id,key="item "+id,value=1000,rap=900};
  var before=new Api{uid=0,ids={"22","22"},all={"22","22"}};
  var trade=new Api{uid=0,ids={"22"},all={"22","33"},held=1};
  using(var f=new TradeLens(path)){
   f.real=prices;f.ResetItems();f.ApplyInventory("Test",before,true);
   f.AddPlannerCopy(prices["44"]);f.AddPlannerCopy(prices["44"]);f.AddPlannerCopy(prices["33"]);
   f.bag.Rows[0].Cells[0].Value=true;
   f.ApplyInventory("Test",trade,false);
   check(f.Holdings.Count==4&&f.Holdings.Sum(x=>x.Price)==4000&&f.Holdings.Sum(x=>x.rap)==3600&&f.count.Text.Contains(TradeLens.Num(4000)),"held value and RAP in Planner");
   check(f.available["33"]==0&&!f.Unlocked().Any(x=>x.id=="33"),"held item visible but unavailable in Assistant and offers");
   f.Insights(4);var row=f.article.Controls.OfType<DataGridView>().Single().Rows[0];
   check(row.Cells[2].Value.ToString()=="2/2"&&row.Cells[3].Value.ToString()=="1"&&row.Cells[4].Value.ToString()==Num(2000)&&row.Cells[5].Value.ToString()==Num(1800),"Accounts includes held copies and excludes manual copies");
   check(f.owned.Count==3&&f.liveRows==1&&f.bag.Rows.Count==4&&!f.bag.Rows[3].Cells[0].ReadOnly,"trade removes one copy and shows selectable hold");
   check(true.Equals(f.bag.Rows[0].Cells[0].Value)&&f.Copies.added.SequenceEqual(new[]{"44","44"}),"keep checks and consume exactly the received manual copy");
  }
  using(var f=new TradeLens(path)){
   f.real=prices;f.ResetItems();check(f.owned.Count==3&&f.Copies.added.Count==2,"restart restores Market additions");
   check(f.Holdings.Count==4&&f.extra.players.First().held.Single()=="33","saved holds restored");
   f.extra.players.First().held=null;check(f.AccountHolds(f.extra.players.First()).Single()=="33","legacy account hold recovery");
   f.ApplyInventory("Test",new Api{uid=0,ids={"22"},all={"22","22","33"}},false);
   check(f.available["22"]==1&&f.Holdings.Count==5&&f.Unlocked().Count(x=>x.id=="22")==1,"same item held and available");
   f.ClearChecks();f.bag.Rows[3].Cells[0].Value=true;f.RebuildInventory(true);
   check(f.CheckedHold()&&!true.Equals(f.bag.Rows[0].Cells[0].Value)&&f.give.Rows.Count==1,"held copy stays selected over available duplicate");
   f.bag.Rows[0].Cells[0].Value=true;f.size.SelectedIndex=1;f.Plan();check(f.give.Rows.Count==2&&f.detail.Text.Contains("Preview only")&&f.action.Text.Contains("Downgrade"),"mixed held downgrade preview");f.ClearChecks();
   f.ApplyInventory("Test",trade,true);check(f.owned.Count==3,"load inventory retains manual duplicates");
   f.ApplyInventory("Test",new Api{uid=0,ids={"33","44"},all={"33","44"}},false);
   check(f.owned.Count==3&&f.liveRows==2&&f.Copies.added.Count==1&&f.bag.Rows.Count==3,"release hold and reconcile one duplicate");
   f.ApplyInventory("Test",new Api{uid=0},false);check(f.owned.Count==1&&f.liveRows==0,"empty public inventory clears stale trades only");
   f.SelectAccount("Other",42);f.RebuildInventory(false);check(f.owned.Count==0,"manual copies stay account specific");
   f.SelectAccount("Test",0);f.RebuildInventory(false);check(f.owned.Count==1,"return to saved additions");
   f.ApplyInventory("Test",new Api{uid=0,all={"44"}},false);
   check(f.Holdings.Count==1&&f.owned.Count==0&&f.give.Rows.Count==0&&f.count.Text.Contains(Num(900)),"held only account shows RAP with no offers");
   f.bag.Rows[0].Cells[0].Value=true;f.Plan();check(f.give.Rows.Count==1&&f.detail.Text.Contains("Preview only")&&!f.Unlocked().Any(),"held only manual preview without automatic eligibility");
   f.ApplyInventory("Test",new Api{uid=0,all={"44"},ids={"44"}},false);
   check(!f.CheckedHold()&&true.Equals(f.bag.Rows[0].Cells[0].Value)&&!f.detail.Text.Contains("Preview only"),"released copy keeps check without warning");
   check(f.Holdings.Count==1&&f.owned.Count==1&&f.available["44"]==1,"release hold without duplicate valuation");
   f.ClearPlanner();check(f.owned.Count==0&&f.currentUid<0,"clear stops sync");
  }
 }
}

partial class TradeLens {
 internal static void TestAccounts13(Action<bool,string> check,string path){
  Task.Run(()=>LoginChecks13.Run(check)).GetAwaiter().GetResult();
  check(Roblox13.Challenge("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk")=="E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM","PKCE S256 reference");
  check(Roblox13.Callback("/oauth/callback?code=x&state=wrong","ok")==null&&Roblox13.Callback("/oauth/callback?code=x&state=ok","ok")=="x"&&Roblox13.Callback("/other?code=x&state=ok","ok")==null,"callback state and path");
  var ids=new System.Collections.Generic.List<string>();
  var obj=Market.Json().Deserialize<System.Collections.Generic.Dictionary<string,object>>(@"{""inventoryItems"":[{""path"":""a"",""assetDetails"":{""assetId"":""22""}},{""path"":""a"",""assetDetails"":{""assetId"":""22""}},{""path"":""b"",""assetDetails"":{""assetId"":""22""}}],""nextPageToken"":""second""}");
  check(Roblox13.Page(obj,new System.Collections.Generic.HashSet<string>(),ids)=="second"&&ids.Count==2,"cloud inventory pages preserve distinct copies");
  var api=new Api();api.Load("1234",(url,data)=>Task.FromResult(@"{""data"":[{""assetId"":22}]}")).Wait();
  check(api.uid==1234&&api.ids.Count==1,"public ID without OAuth");
  var db13=new System.Collections.Generic.Dictionary<string,Item>();
  foreach(var id in new[]{"22","33","44"})db13[id]=new Item{id=id,name="Item "+id,key="item "+id,value=1000,rap=950,d=3,t=2};
  using(var f=new TradeLens(path)){
   f.real=db13;f.ResetItems();f.currentUid=1234;f.currentUser="Player";
   f.Copies.live.Add("22");f.Copies.held.Add("33");f.ReadInventory();f.FillBag();f.Record13();
   f.Copies.live.Add("33");f.Copies.held.Clear();f.Copies.added.Add("44");f.ReadInventory();f.FillBag();f.Record13();
   check(f.Book(1234).history.Count==2&&f.Book(1234).history.Last().total==2000&&f.Book(1234).log.Any(s=>s.Contains("Hold released")),"hold release timeline excludes manual additions");
   check(f.Badge13("22")!=""&&f.Badge13("44")=="","ownership distinguishes manual inventory");
   f.Hub.links.Add(new Link13{id=1234,name="Player",display="Test Player",refresh="test-refresh-only",access="test-access-only"});f.Hub.active=1234;
   f.SetSlot(0,0,db13["22"]);f.SetSlot(1,0,db13["33"]);f.SaveOffer();
   f.busy=true;
   using(var timer=new Timer{Interval=200}){
    Exception error=null;
    timer.Tick+=(s,e)=>{timer.Stop();try{
     for(int i=0;i<6;i++){
      f.Show13(i);check(f.page13.Controls.Count>2,"account center page "+i);
      using(var b=new Bitmap(f.center13.Width,f.center13.Height)){f.center13.DrawToBitmap(b,new Rectangle(Point.Empty,b.Size));b.Save("center"+i+".png");}
     }
    }catch(Exception ex){error=ex;}finally{f.center13.Close();}};
    timer.Start();f.Center13(0);if(error!=null)throw error;
   }
   f.SaveInputs();check(!Market.Json().Serialize(f.inputs).Contains("test-access-only"),"access tokens excluded from serialization");
  }
  using(var f=new TradeLens(path)){
#if WINDOWS_OCR
   check(f.Link!=null&&f.Link.refresh=="test-refresh-only"&&f.Link.access==null,"protected session restoration");
#else
   check(f.Hub.links.Count==0,"portable sessions stay in memory");
#endif
   check(f.Book(1234).history.Count==2&&f.journal.First().owner==1234,"per-account history restored");
  }
 }
}

static class LoginChecks13 {
 internal static async Task Run(Action<bool,string> check){
  string challenge="",callback="",token="";bool rotated=false;
  Roblox13.BrowserTest=url=>{
   var q=System.Web.HttpUtility.ParseQueryString(new Uri(url).Query);
   challenge=q["code_challenge"];callback=q["redirect_uri"];
   if(q["client_id"]!=Roblox13.Client||q["scope"]!="openid profile user.inventory-item:read"||q["code_challenge_method"]!="S256"||callback!=Roblox13.Redirect)throw new Exception("authorize url");
   using(var c=new System.Net.Sockets.TcpClient()){
    c.Connect(System.Net.IPAddress.Loopback,43819);
    var bytes=System.Text.Encoding.ASCII.GetBytes("GET /oauth/callback?state="+q["state"]+"&code=example HTTP/1.1\r\nHost: localhost:43819\r\nConnection: close\r\n\r\n");
    c.GetStream().Write(bytes,0,bytes.Length);
   }
  };
  Roblox13.ResponseTest=(url,bearer,form)=>{
   if(url.EndsWith("/userinfo")){
    if(bearer!="testA")throw new Exception("missing bearer");
    return @"{""sub"":""312"",""preferred_username"":""Trial"",""name"":""Example""}";
   }
   if(url.EndsWith("/token")){
    if(form.ContainsKey("client_secret")||form["client_id"]!=Roblox13.Client)throw new Exception("unexpected OAuth client");
    if(form["grant_type"]=="refresh_token"){
     if(form["refresh_token"]!="testR")throw new Exception("bad renewal");
     rotated=true;return @"{""access_token"":""testB"",""refresh_token"":""next"",""expires_in"":900}";
    }
    if(form["redirect_uri"]!=callback||form["code"]!="example"||Roblox13.Challenge(form["code_verifier"])!=challenge)throw new Exception("bad code");
    return @"{""access_token"":""testA"",""refresh_token"":""testR"",""expires_in"":900}";
   }
   if(url.EndsWith("/revoke")){token=form["token"];return "{}";}
   if(bearer!="testB"||!url.Contains("/312/inventory-items"))throw new Exception("wrong account");
   return @"{""inventoryItems"":[{""assetDetails"":{""assetId"":""22""}}]}";
  };
  try{
   using(var timeout=new System.Threading.CancellationTokenSource(10000)){
    var l=await Roblox13.SignIn(timeout.Token,true);
    check(l.id==312&&l.name=="Trial"&&l.inventory,"loopback browser callback and simulated Roblox grant");
    l.until=0;bool saved=false;
    var items=await Roblox13.Inventory(l,()=>saved=true,timeout.Token);
    check(saved&&rotated&&items.Single()=="22"&&l.refresh=="next","rotating refresh grant and authorized inventory");
    await Roblox13.Revoke(l);check(token=="next","disconnect revokes latest refresh grant");
   }
  }finally{Roblox13.BrowserTest=null;Roblox13.ResponseTest=null;}
 }
}
