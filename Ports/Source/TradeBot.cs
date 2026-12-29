using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Text;
using System.IO;
using System.Net.Http;
using Dict=System.Collections.Generic.Dictionary<string,object>;

class Match15 {
 public TradeAd ad;public bool fromOwner18;
 public Item[] receive;
 public long total,cost17;public BotRule17 rule17;public decimal Gain17{get{return cost17<=0?0:(total-cost17)*100m/cost17;}}
 public static bool Same(IEnumerable<string> a,IEnumerable<string> b){return a.OrderBy(s=>s).SequenceEqual(b.OrderBy(s=>s));}
 public static IEnumerable<Match15> Find(IEnumerable<TradeAd> ads,Dictionary<string,Item> db,string[] give,long uid,long target,int tolerance,string wanted,string[] banned,long now,BotRule17 rule=null){
  if(uid<=0||target<=0||tolerance<0||tolerance>25||give.Length<1||give.Length>4||give.Any(id=>!db.ContainsKey(id)))yield break;
  var cost=give.Sum(id=>db[id].Price);
  foreach(var ad in ads){
   if(ad.uid==uid||ad.uid<=0||ad.stamp<now-1800||ad.stamp>now+60||ad.askedCash!=0||ad.offeredCash!=0||ad.give.Length<1||ad.give.Length>4)continue;
   if(!Same(ad.take,give)||ad.give.Any(id=>!db.ContainsKey(id)||give.Contains(id)||banned.Contains(id)))continue;
   var items=ad.give.Select(id=>db[id]).ToArray();
   if(items.Any(x=>x.projected||x.hyped||x.Price<=0)||wanted!=""&&!items.Any(Item.Matcher(wanted)))continue;
   long sum=items.Sum(x=>x.Price);
   if(rule==null?(sum<cost||Math.Abs(sum-target)*100m>target*(decimal)tolerance):!rule.Accept(items.Length,cost,sum))continue;
   yield return new Match15{ad=ad,receive=items,total=sum,cost17=cost,rule17=rule,names17=give.Distinct().ToDictionary(id=>id,id=>db[id].name)};
  }
 }
 public Dictionary<string,string> names17;public override string ToString(){return (rule17==null?"":rule17.Direction+" +"+Gain17.ToString("0.##")+"%   /   "+String.Join(" + ",rule17.ids.Select(id=>names17[id]))+"  ->  ")+"@"+ad.name+"   /   "+Market.Number(total)+"   /   "+String.Join(" + ",receive.Select(x=>x.name));}
 public static string Receipt(long id,long peer,Item[] give,Item[] take){
  if(id<=0||peer<=0)throw new ArgumentException();
  Func<Item[],string> side=a=>String.Join("\n",a.Select(x=>x.name+"   "+Market.Number(x.Price)))+"\n**Est. "+Market.Number(a.Sum(x=>x.Price))+"**";
  return WatchState.Payload(new{title="Trade sent  #"+id,url="https://www.roblox.com/trades#outbound",color=0x79baff,
   description="Offer sent to [Roblox user "+peer+"](https://www.roblox.com/users/"+peer+"/profile). Acceptance pending.",
   fields=new[]{new{name="You give",value=side(give),inline=true},new{name="You request",value=side(take),inline=true}},footer=new{text="TradeLens  /  RAP substitutes for missing Value"}});
 }
}

partial class TradeLens {
 Label state19;
 bool follow19;
 void Progress19(string text){
  if(state19==null||state19.IsDisposed)return;
  state19.Text=text;state19.Visible=matches15.Items.Count==0;
  if(state19.Visible)state19.BringToFront();
 }
 void Target19(string[] ids){
  if(!follow19||running15||ids.Length<1||ids.Length>4||ids.Any(id=>!db.ContainsKey(id)))return;
  var n=ids.Sum(id=>db[id].Price);
  if(n>1&&n<=target15.Maximum)target15.Value=n;
 }
 void Hits19(IEnumerable<Match15> hits){
  var old=matches15.SelectedItem as Match15;
  matches15.BeginUpdate();
  try{
   matches15.Items.Clear();matches15.Items.AddRange(hits.ToArray());
   if(matches15.Items.Count>0){
    state19.Hide();
    matches15.SelectedIndex=Math.Max(0,old==null?0:matches15.Items.IndexOf(old));
   }
  }finally{matches15.EndUpdate();}
 }
#if CHECK13
 Func<string,string,Task<string>> fixture19;
#endif
 Form bot15;ListBox matches15;Label note15,offer15;
 TextBox wanted15;NumericUpDown target15,tolerance15;
 CheckBox auto15,notify15;Button scan15,stop15,review15,login15;
 string[] selected15;long owner15;bool running15,posting15;int epoch15;
 DateTime expires15;
 string[] Checked15(){
  if(sample||currentUid<=0||Copies.unknown)return new string[0];
  var rows=bag.Rows.Cast<DataGridViewRow>().Where(r=>true.Equals(r.Cells[0].Value)).ToArray();
  if(rows.Any(r=>r.Index>=liveRows||HeldRow(r)||r.Tag==null||Locked((Item)r.Tag)))return new string[0];
  return rows.Select(r=>((Item)r.Tag).id).ToArray();
 }
 void OpenBot15(){
  if(bot15!=null&&!bot15.IsDisposed){bot15.Activate();return;}
  var p=themes[1];
  bot15=new Form{Text="TradeLens   /   Trade Bot",Icon=Icon,ClientSize=new Size(864,594),AutoScaleMode=AutoScaleMode.None,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,StartPosition=FormStartPosition.CenterParent,BackColor=p[0]};
  var f=bot15;f.ShowInTaskbar=false;f.StartPosition=FormStartPosition.Manual;f.Location=new Point(Left+(Width-f.Width)/2,Top+(Height-f.Height)/2);
  Caption(f,"Trade Bot   /   v15.3.1",20,11,410,40,18,ink,true);
  active17=null;selected15=null;
  editRules17=Act(f,"Select items / rules",437,14,210,37,Editor17);
  route17=Act(f,String.IsNullOrEmpty(extra.receipt17)?"Webhook":"Webhook *",657,14,181,37,Webhook17);
  useRules17=Place(f,new CheckBox{Text="Use saved rules",Checked=Rules17().Any(r=>r.enabled),Font=new Font("Segoe UI",10,FontStyle.Bold)},22,54,192,30);
  Caption(f,"Off uses Planner checks. Rules use their own minimum gain instead of target and tolerance.",216,53,620,32,9,muted);
  useRules17.CheckedChanged+=(s,e)=>Reset17();
  offer15=Caption(f,"",22,84,820,38,11,mint,true);
  Caption(f,"Target value",22,130,106,23,10,ink,true);
  Caption(f,"Tolerance (%)",243,130,159,23,10,ink,true);
  Caption(f,"Must include (optional name, acronym or ID)",420,130,416,23,10,ink,true);
  target15=Place(f,new NumericUpDown{Minimum=1,Maximum=999999999999L,ThousandsSeparator=true,Font=new Font("Segoe UI",12)},22,157,201,31);
  tolerance15=Place(f,new NumericUpDown{Minimum=0,Maximum=25,Value=Math.Max(0,Math.Min(25,extra.botTolerance)),Font=new Font("Segoe UI",12)},243,157,150,31);
  wanted15=Place(f,new TextBox{Text=extra.botWanted??"",MaxLength=100,Font=new Font("Segoe UI",12)},420,157,418,31);
  var ids=Checked15();follow19=extra.botTarget<=1;
  target15.Value=Math.Max(1,Math.Min(999999999999L,extra.botTarget));Target19(ids);
  Act(f,"Use offer",133,125,90,28,()=>{if(!running15&&!useRules17.Checked){follow19=true;Target19(Checked15());}});
  auto15=Place(f,new CheckBox{Text="Auto-send one match without confirmation",ForeColor=ink,Font=new Font("Segoe UI",10,FontStyle.Bold)},22,198,405,29);
  notify15=Place(f,new CheckBox{Text="Send Discord receipt for confirmed trades",Checked=extra.botNotify,ForeColor=ink,Font=new Font("Segoe UI",10)},440,198,395,29);
  Caption(f,"No Robux, projected or hyped targets, or estimated losses. RAP fills missing values. Estimates can change.",22,230,820,25,9,muted);
  login15=Act(f,"Roblox sign-in  v",22,267,159,37,SignIn15);
  scan15=Act(f,"Find owners",192,267,218,37,Run15);
  stop15=Act(f,"Stop",421,267,94,37,Stop15);
  review15=Act(f,"Review in Assistant",526,267,186,37,()=>{
   var m=matches15.SelectedItem as Match15;if(m==null||running15||owner15!=currentUid||!Still17())return;
   if(halves.Any(h=>h.Filled.Length>0||h.Cash>0||h.usd.Value>0)&&MessageBox.Show(f,"Replace your Assistant draft?","Trade Bot",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
   RecallOffer(new SavedOffer{give=m.rule17==null?selected15:m.rule17.ids,take=m.ad.give,money=new decimal[4]});f.Close();OpenAssistant();
  });
  Act(f,"Outbound",722,267,116,37,()=>Browse("https://www.roblox.com/trades#outbound"));
  matches15=Place(f,new ListBox{Font=new Font("Segoe UI",10),IntegralHeight=false,HorizontalScrollbar=true,BorderStyle=BorderStyle.None},22,318,816,163);
  state19=Caption(f,"",22,318,816,163,11,ink,true);
  state19.TextAlign=ContentAlignment.MiddleCenter;
  Progress19("Select available items in Planner or choose a rule, then click Find owners.");
  note15=Caption(f,"Public owners and sellers only. These are proposed trades. Owners have not agreed to them.",22,488,820,91,10,muted);
  auto15.CheckedChanged+=(s,e)=>{
   scan15.Text=auto15.Checked?"Start auto-send":"Find owners";
   note15.Text=auto15.Checked?"Sends one offer to a public owner without a trade ad or another prompt. Scans every 3 minutes for up to 30 minutes. Verify your items first.":"Preview only. No offer will be sent.";
  };
#if !WINDOWS_OCR
  route17.Enabled=notify15.Enabled=auto15.Enabled=login15.Enabled=false;note15.Text="Preview mode. Signing in for auto-send requires the Windows WebView2 build.";
#endif
  Action reset19=()=>{matches15.Items.Clear();Progress19("Click Find owners to search with these settings.");};
  target15.ValueChanged+=(s,e)=>{if(target15.Focused)follow19=false;reset19();};tolerance15.ValueChanged+=(s,e)=>reset19();wanted15.TextChanged+=(s,e)=>reset19();
  if(useRules17.Checked)Reset17();
  long shownOwner=currentUid;
  var pulse=new System.Windows.Forms.Timer{Interval=500};
  Action show=()=>{
   if(shownOwner!=currentUid&&!posting15){
    if(running15)Stop15();
    shownOwner=currentUid;useRules17.Checked=Rules17().Any(r=>r.enabled);Reset17();
   }
   var giveIds=Checked15();if(!useRules17.Checked)Target19(giveIds);
   offer15.Text=giveIds.Length<1||giveIds.Length>4?"Load a public account and check 1–4 unlocked, available copies in Planner.":"Giving   "+String.Join(" + ",giveIds.Where(db.ContainsKey).Select(id=>db[id].name))+"   /   Est. "+Market.Number(giveIds.Where(db.ContainsKey).Sum(id=>db[id].Price));
   int ready=0;
   if(useRules17.Checked){
    var rules=Rules17().Where(r=>r.enabled).ToArray();ready=rules.Count(r=>Ready17(r,auto15.Checked));
    offer15.Text=currentUser+"   /   "+ready+" of "+rules.Length+" active rules eligible   /   Select items or check unavailable rules above.";
   }
   if(selected15!=null&&(currentUid!=owner15||!Still17())&&!posting15){
    if(running15)Stop15();matches15.Items.Clear();selected15=null;note15.Text="Planner selection changed. Start a new scan.";
   }
   scan15.Enabled=!clearing16&&!running15&&!busy;
   if(!running15&&matches15.Items.Count==0&&!state19.Visible)Progress19("Select items or rules, then click Find owners.");
   stop15.Enabled=running15&&!posting15;review15.Enabled=!running15&&matches15.SelectedItem!=null;
  };
  pulse.Tick+=(s,e)=>show();pulse.Start();show();
  f.FormClosing+=(s,e)=>{if(posting15&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;return;}Stop15();SaveBot15();pulse.Dispose();CloseLogin15();};
  PaintTree(f,p);scan15.BackColor=p[5];scan15.ForeColor=p[13];f.Show(this);
 }
 void SaveBot15(){
  extra.botTarget=(long)target15.Value;extra.botTolerance=(int)tolerance15.Value;extra.botWanted=wanted15.Text.Trim();extra.botNotify=notify15.Checked;SaveInputs();
 }
 void State15(bool on){
  running15=on;if(home!=null)home.Invalidate();
  foreach(Control c in new Control[]{target15,tolerance15,wanted15,notify15,scan15,review15})c.Enabled=!on;
#if WINDOWS_OCR
  login15.Enabled=auto15.Enabled=!on;
#endif
  editRules17.Enabled=useRules17.Enabled=!on;route17.Enabled=notify15.Enabled=false;
  target15.Enabled=tolerance15.Enabled=wanted15.Enabled=!on&&!useRules17.Checked;
  stop15.Enabled=on;
 }
 void Stop15(){
  if(posting15)return;
  epoch15++;State15(false);auto15.Checked=false;note15.Text="Stopped. No further offers will be sent.";if(matches15.Items.Count==0)Progress19("Search stopped.");
 }
 bool Current15(int epoch){
  return epoch==epoch15&&running15&&!bot15.IsDisposed&&currentUid==owner15&&Still17()&&Visible&&DateTime.UtcNow<expires15;
 }
 async void Run15(){
  if(running15||busy||clearing16)return;
  owner15=currentUid;active17=useRules17.Checked?Rules17().Where(r=>Ready17(r,auto15.Checked)).ToArray():null;
  selected15=active17==null?Checked15():active17.Length>0?active17[0].ids:new string[0];
  if(selected15.Length<1||selected15.Length>4){
   matches15.Items.Clear();
   Progress19(useRules17.Checked?"No eligible rules. Open Select items / rules to check availability and locks.":"Check 1-4 available copies in Planner or open Select items / rules.");
   note15.Text="Held, manual, protected and unverified copies cannot be offered.";return;
  }
  if(active17==null){
   Target19(selected15);
   if(selected15.Any(id=>!db.ContainsKey(id)||db[id].Price<=0||db[id].projected||db[id].hyped)){
    matches15.Items.Clear();Progress19("Choose priced items without a projection or hype flag.");return;
   }
   long cost=selected15.Sum(id=>db[id].Price);
   if(target15.Value*(100+tolerance15.Value)<cost*100m){
    matches15.Items.Clear();Progress19("Your target range is below the "+Num(cost)+" offer. Click Use offer or raise your target.");return;
   }
  }
  SaveBot15();bool automatic=auto15.Checked;
  string hook=Hook17();
  if(automatic&&notify15.Checked&&!WatchState.Valid(hook)){note15.Text="Configure a valid Trade Bot or default Discord webhook first.";return;}
  if(automatic&&active17==null&&selected15.GroupBy(id=>id).Any(g=>Copies.live.Count(id=>id==g.Key)>g.Count())){
   note15.Text="Multiple copies of the same limited are available. Select every copy of that item or use preview mode to avoid sending the wrong serial.";return;
  }
  if(automatic&&(loginForm15==null||loginForm15.IsDisposed)){note15.Text="Use Roblox sign-in first. Keep the window open or minimized while scanning.";return;}
  int epoch=++epoch15;expires15=DateTime.UtcNow.AddMinutes(30);
  State15(true);matches15.Items.Clear();Progress19("Searching public owners and sellers...");
  string message="Stopped. Check Planner or start a new scan.";
  try{
   while(Current15(epoch)){
    note15.Text="Checking public owners and sellers against your targets...";
    var prices=new Dictionary<string,Item>(db);
    if(automatic&&(marketStamp<=0||Reading.Now-marketStamp>600||info.StartsWith("Imported")||info.StartsWith("Offline"))){message="Refresh prices before auto-send.";break;}
    Func<string,string,Task<string>> request19=Api.Request;
#if CHECK13
    if(fixture19!=null)request19=fixture19;
#endif
    var hits=await Discover18(prices,epoch,request19);
    if(!Current15(epoch))break;
    Hits19(hits);if(hits.Length==0)Progress19(stats18);
    if(!automatic){message=hits.Length+" owner proposals. "+stats18+" Preview only. No offer sent.";break;}
    if(hits.Length>0){
     var hit=hits[0];
     var giving=(hit.rule17==null?selected15:hit.rule17.ids).Select(id=>prices[id]).ToArray();
     if(busy||Reading.Now-marketStamp>600||giving.Concat(hit.receive).Any(x=>!db.ContainsKey(x.id)||db[x.id].Price!=x.Price||db[x.id].projected||db[x.id].hyped)){message="Prices changed. Refresh Planner and check the updated offer.";break;}
     note15.Text="Verifying Roblox account, items and hold status...";
     long tradeId=await Send15(hit,giving,epoch);
     if(tradeId<=0){message="No confirmed send. Check Roblox Outbound before trying again.";break;}
     message="Roblox confirmed outgoing trade #"+tradeId+" to user "+hit.ad.uid+". Check Outbound for its status.";
     if(hook!=""){
      try{
       using(var body=new StringContent(Match15.Receipt(tradeId,hit.ad.uid,giving,hit.receive),Encoding.UTF8,"application/json"))
       using(var response=await senderClient.PostAsync(hook+"?wait=true",body))message+=response.IsSuccessStatusCode?" Discord receipt sent.":" Discord delivery failed.";
      }catch{message+=" Discord receipt unavailable.";}
     }
     break;
    }
    note15.Text=stats18+" No qualifying owners. Next scan in 3 minutes. Session ends at "+expires15.ToLocalTime().ToShortTimeString()+".";
    await Task.Delay(180000);
   }
  }catch(InvalidOperationException ex){message=posting15?"Delivery uncertain. Check Outbound before restarting.":ex.Message;}
   catch{message=posting15?"Delivery uncertain. Check Outbound before restarting.":"Could not verify the catalog, inventories or Roblox session. Nothing sent.";}
  finally{
   if(epoch==epoch15&&!bot15.IsDisposed){posting15=false;State15(false);auto15.Checked=false;note15.Text=message;if(matches15.Items.Count==0)Progress19(message.StartsWith("0 owner proposals.")?stats18:message);}
  }
 }
 bool clearing16=false;
 Form loginForm15=null;
 void CloseLogin15(){if(loginForm15!=null&&!loginForm15.IsDisposed)loginForm15.Close();}
 void SignIn15(){
#if WINDOWS_OCR
  if(loginForm15!=null&&!loginForm15.IsDisposed){
   if(loginForm15.WindowState==FormWindowState.Minimized)loginForm15.WindowState=FormWindowState.Normal;
   loginForm15.Activate();return;
  }
  var menu=new ContextMenuStrip();
  Action<bool,bool> open=(remember,clear)=>{
   if(running15||posting15||bot15.IsDisposed)return;
   try{WidgetRuntime14.Register();StartLogin15(remember,clear);}catch{note15.Text="Microsoft Edge WebView2 is required for Roblox sign-in.";}
  };
  menu.Items.Add("Roblox login (private)",null,(s,e)=>open(false,false));
  menu.Items.Add("Saved Roblox session (remember on this PC)",null,(s,e)=>open(true,false));
  menu.Items.Add("Clear saved Roblox session",null,(s,e)=>open(true,true));
  menu.Closed+=(s,e)=>{if(!bot15.IsDisposed)bot15.BeginInvoke(new Action(menu.Dispose));};
  menu.Show(login15,0,login15.Height);
#endif
 }
 Task<long> Send15(Match15 match,Item[] give,int epoch){
#if WINDOWS_OCR
  if(loginForm15==null||loginForm15.IsDisposed)throw new InvalidOperationException("Use Roblox sign-in before starting auto-send.");
  return Submit15(match,give,epoch);
#else
  throw new InvalidOperationException("Auto-send requires Windows.");
#endif
 }
#if WINDOWS_OCR
 async void StartLogin15(bool remember,bool clear){
  var f=new Form{Text="TradeLens   /   "+(clear?"Clear saved session":remember?"Saved Roblox session on this PC":"Private Roblox login"),ClientSize=new Size(860,650),StartPosition=FormStartPosition.CenterParent,Icon=Icon};
  loginForm15=f;
  if(clear){clearing16=true;auto15.Checked=false;scan15.Enabled=false;auto15.Enabled=false;}
  var web=new Microsoft.Web.WebView2.WinForms.WebView2{Dock=DockStyle.Fill,Name="Session"};
  var address=new Label{Dock=DockStyle.Top,Height=32,Text=clear?"Opening local profile...":"Opening Roblox...",TextAlign=ContentAlignment.MiddleLeft};
  f.Controls.Add(web);f.Controls.Add(address);
  f.FormClosed+=(s,e)=>{if(running15&&!posting15)Stop15();if(clear){clearing16=false;if(!bot15.IsDisposed)auto15.Enabled=true;}};
  f.Show(bot15);
  try{
   if(!loaderSet14){Microsoft.Web.WebView2.Core.CoreWebView2Environment.SetLoaderDllFolderPath(WidgetRuntime14.Loader(folder));loaderSet14=true;}
   var env=await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null,Path.Combine(folder,remember?"RememberedRoblox16":"TradeSession15"));
   var opts=env.CreateCoreWebView2ControllerOptions();opts.IsInPrivateModeEnabled=!remember;
   if(f.IsDisposed)return;
   await web.EnsureCoreWebView2Async(env,opts);
   if(f.IsDisposed)return;
   var core=web.CoreWebView2;
   if(clear){
    address.Text="Clearing Roblox site data from this TradeLens profile...";
    await core.Profile.ClearBrowsingDataAsync();
    if(!f.IsDisposed)f.Close();
    if(!note15.IsDisposed)note15.Text="Saved Roblox session removed from TradeLens on this PC.";
    return;
   }
   core.Settings.AreHostObjectsAllowed=false;core.Settings.IsWebMessageEnabled=false;
   core.Settings.IsPasswordAutosaveEnabled=false;core.Settings.IsGeneralAutofillEnabled=false;
   core.NewWindowRequested+=(s,e)=>e.Handled=true;
   core.DownloadStarting+=(s,e)=>e.Cancel=true;
   core.NavigationStarting+=(s,e)=>{
    Uri u;if(!Uri.TryCreate(e.Uri,UriKind.Absolute,out u)||u.Scheme!="https"||!u.IsDefaultPort||u.Host!="www.roblox.com"){e.Cancel=true;return;}
    address.Text=u.GetLeftPart(UriPartial.Authority)+(remember?"    /    Saved on this PC. Keep open while scanning. Close, then use Clear saved Roblox session to forget.":"    /    Private login. Keep open while scanning. Closing ends this session.");
   };
   core.Navigate("https://www.roblox.com/login");
  }catch{if(!f.IsDisposed)f.Close();if(!bot15.IsDisposed)note15.Text=clear?"Could not verify removal. Retry clearing the saved session.":"Could not open the Roblox window. Check WebView2.";}
 }
#if CHECK13
 Func<string,string,Dict> mock15;
#endif
 async Task<Dict> Roblox15(string path,string body,int epoch){
#if CHECK13
  if(mock15!=null)return mock15(path,body);
#endif
  if(!Current15(epoch)||loginForm15==null||loginForm15.IsDisposed)throw new InvalidOperationException("Session stopped.");
  var web=loginForm15.Controls["Session"] as Microsoft.Web.WebView2.WinForms.WebView2;
  if(web==null||web.CoreWebView2==null||web.Source==null||web.Source.GetLeftPart(UriPartial.Authority)!="https://www.roblox.com")throw new InvalidOperationException("Sign in to Roblox first.");
  var json=Market.Json();
  string url=path=="me"?"https://users.roblox.com/v1/users/authenticated":"https://trades.roblox.com/v2/"+path;
  // The browser owns the session. Only API response data returns to the app.
  var script=@"(async(url,body)=>{
    if(location.origin!=='https://www.roblox.com')return null;
    const opts={credentials:'include',redirect:'error',cache:'no-store'};
    if(body)Object.assign(opts,{method:'POST',body,headers:{'Content-Type':'application/json'}});
    let r=await fetch(url,opts);
    if(body && r.status===403 && r.headers.has('x-csrf-token') && !r.headers.has('rblx-challenge-id')){
      const rejection=await r.clone().json();
      if(rejection.errors?.[0]?.message==='Token Validation Failed'){
       opts.headers['X-CSRF-TOKEN']=r.headers.get('x-csrf-token');
       r=await fetch(url,opts);
      }
    }
    return r.ok?await r.json():{denied:r.status};
   })("+json.Serialize(url)+","+json.Serialize(body)+")";
  var task=web.CoreWebView2.CallDevToolsProtocolMethodAsync("Runtime.evaluate",json.Serialize(new{expression=script,awaitPromise=true,returnByValue=true}));
  if(await Task.WhenAny(task,Task.Delay(25000))!=task)throw new TimeoutException();
  var doc=json.Deserialize<Dict>(await task);
  var response=doc["result"] as Dict;
  var obj=response!=null&&response.ContainsKey("value")?response["value"] as Dict:null;
  if(obj==null||obj.ContainsKey("denied"))throw new InvalidOperationException("Roblox did not allow the request. Check your account, sign-in and trading permissions.");
  return obj;
 }
 async Task<string[]> Instances15(long uid,Item[] items,int epoch){
  var ids=new List<string>();var remaining=items.Select(i=>i.id).ToList();string cursor="";
  for(int page=0;page<10&&remaining.Count>0;page++){
   var doc=await Roblox15("users/"+uid+"/tradableItems?limit=25"+(cursor==""?"":"&cursor="+Uri.EscapeDataString(cursor)),null,epoch);
   if(Convert.ToInt64(doc["userId"])!=uid)throw new InvalidOperationException("Inventory identity mismatch.");
   foreach(Dict group in (IList)doc["items"]){
    foreach(Dict instance in (IList)group["instances"]){
     string key=Eligible15(instance);
     if(key==null||!remaining.Contains(key))continue;
     string copy=Convert.ToString(instance["collectibleItemInstanceId"]);Guid guid;
     if(!Guid.TryParse(copy,out guid)||guid==Guid.Empty||ids.Contains(guid.ToString()))continue;
     remaining.Remove(key);ids.Add(guid.ToString());
    }
   }
   cursor=doc.ContainsKey("nextPageCursor")?Convert.ToString(doc["nextPageCursor"]):"";
   if(cursor=="")break;
  }
  if(remaining.Count!=0)throw new InvalidOperationException("Could not verify every tradable copy. Nothing sent.");
  return ids.ToArray();
 }
 async Task<long> Submit15(Match15 hit,Item[] give,int epoch){
  var me=await Roblox15("me",null,epoch);
  if(Convert.ToInt64(me["id"])!=owner15)throw new InvalidOperationException("Sign in to the same account you loaded in Planner.");
  var mine=await Instances15(owner15,give,epoch);
  var theirs=await Instances15(hit.ad.uid,hit.receive,epoch);
  var again=await Roblox15("me",null,epoch);
  if(hit.fromOwner18&&(busy||marketStamp<=0||Reading.Now-marketStamp>600||give.Concat(hit.receive).Any(x=>!db.ContainsKey(x.id)||db[x.id].Price!=x.Price||db[x.id].projected||db[x.id].hyped)))throw new InvalidOperationException("Prices changed. Refresh before sending.");
  if(posting15||!Current15(epoch)||!auto15.Checked||Convert.ToInt64(again["id"])!=owner15||hit.ad.stamp<Reading.Now-1800||mine.Intersect(theirs).Any()||hit.receive.Any(i=>extra.banned.Contains(i.id)))throw new InvalidOperationException("Trade conditions changed. Nothing sent.");
  string body=Market.Json().Serialize(new{senderOffer=new{userId=owner15,robux=0,collectibleItemInstanceIds=mine},recipientOffer=new{userId=hit.ad.uid,robux=0,collectibleItemInstanceIds=theirs}});
  posting15=true;stop15.Enabled=false;note15.Text="Submitting one offer. Check Roblox Outbound for confirmation.";
  var response=await Roblox15("trades/send",body,epoch);
  return Convert.ToInt64(response["tradeId"]);
 }
#endif
 internal static string Eligible15(Dict instance){
  if(!instance.ContainsKey("isOnHold")||!false.Equals(instance["isOnHold"])||!instance.ContainsKey("itemTarget"))return null;
  var target=instance["itemTarget"] as Dict;
  if(target==null||!target.ContainsKey("itemType")||!target.ContainsKey("targetId"))return null;
  string kind=Convert.ToString(target["itemType"]);
  return kind=="Asset"||kind=="1"?Convert.ToString(target["targetId"]):null;
 }
}

#if CHECK13
partial class TradeLens {
 internal void BotCheck15(Action<bool,string> check){
  OpenBot15();Application.DoEvents();
  check(!auto15.Checked&&bot15.Visible,"Trade Bot defaults to preview");
  var oldNotify17=notify15.Checked;var oldHook17=extra.receipt17;
  notify15.Checked=true;extra.receipt17="";check(Hook17()==hookUrl.Text.Trim(),"Receipt fallback");
  extra.receipt17="test-destination";check(Hook17()=="test-destination","Separate receipt route");
  notify15.Checked=false;check(Hook17()=="","Receipts disabled");
  notify15.Checked=oldNotify17;extra.receipt17=oldHook17;
  var oldUid17=currentUid;var demo17=sample;var priorRules17=extra.rules17;
  currentUid=97773344;sample=false;
  var pool17=db.Values.Where(x=>!x.projected&&!x.hyped&&!Locked(x)&&x.Price>0).Take(5).Select(x=>x.id).ToList();
  inputs.plans["97773344"]=new PlannerCopies{live=pool17};
  if(pool17.Count==5){
   bot15.BeginInvoke(new Action(()=>{
    var dlg=Application.OpenForms.Cast<Form>().First(x=>x.Text.Contains("Item rules"));
    var checklist=dlg.Controls.OfType<CheckedListBox>().Single();
    Action<string> press=text=>dlg.Controls.OfType<Button>().Single(b=>b.Text==text).PerformClick();
    checklist.SetItemChecked(0,true);press("Add rule");
    dlg.Controls.OfType<ComboBox>().Single().SelectedIndex=1;
    for(int i=1;i<=4;i++)checklist.SetItemChecked(i,true);press("Add rule");
    dlg.Controls.OfType<ComboBox>().Single().SelectedIndex=0;
    dlg.Controls.OfType<NumericUpDown>().Single().Value=15;
    checklist.SetItemChecked(1,true);press("Add rule");
    using(var bmp=new Bitmap(dlg.Width,dlg.Height)){dlg.DrawToBitmap(bmp,new Rectangle(Point.Empty,dlg.Size));bmp.Save("rules17.png");}
    press("Save rules");
   }));
   Editor17();
   check(Rules17().Count()==3&&Rules17().Last().gain==15&&useRules17.Checked,"Save overlapping rules through editor");
   check(Rules17().All(r=>Ready17(r,true)),"Three eligible rules");
   Copies.live.Remove(Rules17().Last().ids[0]);
   check(Rules17().Count(r=>Ready17(r,true))==1,"Removing one item disables both dependent rules");
  }
  inputs.plans.Remove("97773344");extra.rules17=priorRules17;currentUid=oldUid17;sample=demo17;useRules17.Checked=false;Reset17();
  using(var bmp=new Bitmap(bot15.Width,bot15.Height)){bot15.DrawToBitmap(bmp,new Rectangle(Point.Empty,bot15.Size));bmp.Save("bot15.png");}
  var db15=new Dictionary<string,Item>();
  foreach(var id in new[]{"22","33","44"})db15[id]=new Item{id=id,key="hat "+id,name="Hat "+id,value=1000,rap=970};
  var ad=new TradeAd{uid=99,name="Other",take=new[]{"22"},give=new[]{"33"},stamp=Reading.Now};
  Func<long,int> hits=n=>Match15.Find(new[]{ad},db15,new[]{"22"},88,n,5,"hat",new string[0],Reading.Now).Count();
  check(hits(1000)==1&&hits(1100)==0,"target value and tolerance");
  db15["33"].value=999;check(hits(1000)==0,"reject estimated loss");
  db15["33"].value=1000;db15["33"].projected=true;check(hits(1000)==0,"reject projected");
  db15["33"].projected=false;ad.askedCash=1;check(hits(1000)==0,"reject cash request");
  ad.askedCash=0;ad.stamp-=4000;check(hits(1000)==0,"reject expired ad");ad.stamp=Reading.Now;
  var group17=new BotRule17{user=88,ids=new[]{"22","33","44","55"},upgrade=true,gain=3};
  var single17=new BotRule17{user=88,ids=new[]{"22"},gain=12};
  check(group17.Accept(1,4000,4120)&&!group17.Accept(4,4000,4500)&&!group17.Accept(2,4000,4119),"Group upgrade direction and minimum");
  check(single17.Accept(3,1000,1120)&&!single17.Accept(1,1000,1300)&&!single17.Accept(2,1000,1119),"Independent downgrade threshold");
  db15["55"]=new Item{id="55",value=1000};db15["66"]=new Item{id="66",value=4200};
  var fixture17=new[]{new TradeAd{uid=99,take=group17.ids.Reverse().ToArray(),give=new[]{"66"},stamp=Reading.Now},new TradeAd{uid=100,take=single17.ids,give=new[]{"33","44"},stamp=Reading.Now}};
  var both17=new[]{group17,single17}.SelectMany(r=>r.Find(fixture17,db15,new string[0],Reading.Now)).ToList();
  check(both17.Count==2&&both17.OrderByDescending(x=>x.Gain17).First().rule17==single17,"Overlapping group and single rule choose highest return");
  single17.enabled=false;
  check(!single17.Find(fixture17,db15,new string[0],Reading.Now).Any()&&!group17.Find(fixture17,db15,new[]{"66"},Reading.Now).Any(),"Paused rules and banned targets excluded");
  check(Market.Json().Deserialize<BotRule17>(Market.Json().Serialize(group17)).ids.Length==4,"Saved group round trip");
  var search18=new OwnerSearch18{prices=db15,user=88,rule=group17,outgoing=group17.ids,wanted="",banned=new string[0]};
  check(search18.Targets().First().id=="66"&&search18.Propose(99,"Owner","66",new[]{"66"},Reading.Now).total==4200,"Owner upgrade without a posted ad");
  check(search18.Propose(88,"Self","66",new[]{"66"},Reading.Now)==null&&search18.Propose(99,"Owner","66",new[]{"33"},Reading.Now)==null,"Reject own or stale owner data");
  single17.enabled=true;search18.rule=single17;search18.outgoing=single17.ids;search18.wanted="33";
  check(search18.Propose(99,"Owner","33",new[]{"33"},Reading.Now)==null&&search18.Propose(99,"Owner","33",new[]{"33","44"},Reading.Now).receive.Length==2,"Downgrade requires same owner for both items");
  search18.banned=new[]{"44"};check(search18.Propose(99,"Owner","33",new[]{"33","44"},Reading.Now)==null,"Respect blocked items in owner search");
  string receipt=Match15.Receipt(765,99,new[]{db15["22"]},new[]{db15["33"]});
  check(receipt.Contains("765")&&receipt.Contains("Hat 22")&&receipt.Contains("Hat 33")&&receipt.Contains("allowed_mentions"),"confirmed receipt with both sides");
  var copy=new Dict{{"itemTarget",new Dict{{"itemType","Asset"},{"targetId","22"}}}};
  check(Eligible15(copy)==null,"reject unknown hold");copy["isOnHold"]=true;check(Eligible15(copy)==null,"reject held copies");
  copy["isOnHold"]=false;check(Eligible15(copy)=="22","available asset verified");
#if WINDOWS_OCR
  WidgetRuntime14.Register();
  var oldSample=sample;var oldOwner=currentUid;int oldLive=liveRows;
  var prior=bag.Rows.Cast<DataGridViewRow>().Select(r=>r.Cells[0].Value).ToArray();
  filling=true;
  try{
   currentUid=owner15=88;sample=false;liveRows=1;
   foreach(DataGridViewRow row in bag.Rows)row.Cells[0].Value=row.Index==0;
   selected15=Checked15();expires15=DateTime.UtcNow.AddMinutes(1);running15=true;auto15.Checked=true;
   var oldActive18=active17;var oldRules18=extra.rules17;var oldBag18=Copies.live;
   var first18=(Item)bag.Rows[0].Tag;
   var local18=new Dictionary<string,Item>(db);
   local18["907070"]=new Item{id="907070",name="Desired",key="desired",value=first18.Price};
   local18["907071"]=new Item{id="907071",name="Add",key="add",value=100};
   Copies.live=new List<string>{first18.id};active17=new[]{new BotRule17{ids=new[]{first18.id},user=88,wanted="907070"}};
   var found18=Discover18(local18,epoch15,(url,body)=>{
    if(url.Contains("/owners?"))return Task.FromResult(@"{""data"":[{""owner"":{""id"":99,""type"":""User"",""name"":""Owner""}}]}");
    if(url.Contains("/users/99/assets/collectibles"))return Task.FromResult(@"{""data"":[{""assetId"":907070},{""assetId"":907071},{""assetId"":907072,""isOnHold"":true}]}");
    throw new Exception("Unexpected endpoint");
   }).GetAwaiter().GetResult();
   check(found18.Length==1&&found18[0].fromOwner18&&found18[0].ad.uid==99,"Public owner and inventory lookup without ads");
   active17=oldActive18;extra.rules17=oldRules18;Copies.live=oldBag18;
   var originalDb19=db;var oldBusy19=busy;var oldWanted19=wanted15.Text;
   db=local18;running15=false;busy=false;auto15.Checked=false;useRules17.Checked=false;scan15.Enabled=true;
   target15.Value=1;follow19=true;wanted15.Text="907070";ownerOffset18=0;
   fixture19=(url,body)=>{
    if(url.Contains("/owners?"))return Task.FromResult(@"{""data"":[{""owner"":{""id"":101,""name"":""Hidden1""}},{""owner"":{""id"":102,""name"":""Hidden2""}},{""owner"":{""id"":103,""name"":""Hidden3""}},{""owner"":{""id"":104,""name"":""Public""}}]}");
    if(url.Contains("/users/104/"))return Task.FromResult(@"{""data"":[{""assetId"":907070}]}");
    throw new Exception("Access denied.");
   };
   scan15.PerformClick();
   check(target15.Value==first18.Price&&matches15.Items.Count==1&&!state19.Visible,"Find owners repairs empty target and skips private inventories");
   using(var snap=new Bitmap(bot15.Width,bot15.Height)){bot15.DrawToBitmap(snap,new Rectangle(Point.Empty,bot15.Size));snap.Save("found19.png");}
   fixture19=(url,body)=>{throw new Exception("Rate limited. Please wait a minute.");};
   scan15.PerformClick();check(state19.Visible&&state19.Text.Contains("rate limit")&&matches15.Items.Count==0,"Rate limit replaces stale search results");
   follow19=false;target15.Value=1;scan15.PerformClick();check(state19.Visible&&state19.Text.Contains("Use offer"),"Unachievable target offers recovery");
   db=originalDb19;busy=oldBusy19;fixture19=null;wanted15.Text=oldWanted19;running15=true;auto15.Checked=true;
   int sent=0;long identity=88;
   var outgoing=(Item)bag.Rows[0].Tag;
   var hit=new Match15{ad=ad,receive=new[]{db15["33"]}};
   mock15=(path,body)=>{
    if(path=="me")return new Dict{{"id",identity}};
    if(path=="trades/send"){
     sent++;check(body.Contains("\"robux\":0")&&body.Contains("\"userId\":99")&&body.Contains("\"userId\":88")&&body.Contains("senderOffer")&&body.Contains("recipientOffer"),"zero Robux request to matching user");
     return new Dict{{"tradeId",12345L}};
    }
    bool mine=path.StartsWith("users/88/");
    var instance=new Dict{{"itemTarget",new Dict{{"itemType","Asset"},{"targetId",mine?outgoing.id:"33"}}},{"isOnHold",false},{"collectibleItemInstanceId",Guid.NewGuid().ToString()}};
    return new Dict{{"userId",mine?88:99},{"items",new[]{new Dict{{"instances",new[]{instance}}}}}};
   };
   identity=777;
   try{Submit15(hit,new[]{outgoing},epoch15).GetAwaiter().GetResult();}catch(InvalidOperationException){}
   check(sent==0,"different signed-in account never sends");
   identity=88;
   long result=Submit15(hit,new[]{outgoing},epoch15).GetAwaiter().GetResult();
   check(sent==1&&result==12345,"mock submission returns confirmed Roblox trade ID");
  }finally{
   mock15=null;sample=oldSample;currentUid=oldOwner;liveRows=oldLive;posting15=false;running15=false;
   for(int i=0;i<prior.Length;i++)bag.Rows[i].Cells[0].Value=prior[i];filling=false;
  }
#endif
  bot15.Close();
 }
}
#endif
