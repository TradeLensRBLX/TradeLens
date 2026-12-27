using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Diagnostics;
using Dict=System.Collections.Generic.Dictionary<string,object>;

class ExtraSettings {
 public BotRule17[] rules17=new BotRule17[0];public string receipt17="";
 public string[] goals15=new string[0];
 public Dictionary<string,long> basis15=new Dictionary<string,long>();
 public long botTarget;public int botTolerance=5;public string botWanted="";public bool botNotify;
 public Account12[] players=new Account12[0];public string[] inbox=new string[0];public int unread;public long seen;public string[][] undo12=new string[0][];
 public string[] locked=new string[0],banned=new string[0];public string partner="",builderQuery="";public int strategy,reportRange;
 public int split=0;public string[] accounts=new string[0],practice=new string[0],compare=new string[0];
 [System.Web.Script.Serialization.ScriptIgnore] public string exitUrl="",reportUrl="";
 public string wallpaper="",signature="TradeLens",icon="",summaryKey="",query="",milestones="10000, 50000, 100000, 1000000";
 public bool daily,celebrate,autoCheck;public bool desktop{get{return false;}}
 public int hour=18,shade=75,discount=10,profit=5;
 public int[] colors={AlertCard.Green,AlertCard.Red,AlertCard.Blue};
 public Dictionary<string,long> levels=new Dictionary<string,long>();
}
class TradeAd {
 public long uid,stamp;public string name;
 public string[] give,take;
 public long offeredCash,askedCash;
 public string tags="";
 static string[] Values(object side,string key){
  var fields=side as Dict;
  var seq=fields==null?(key=="items"?side as IList:null):(fields.ContainsKey(key)?fields[key] as IList:null);
  return seq==null?new string[0]:seq.Cast<object>().Select(a=>Convert.ToString(a)).ToArray();
 }
 static long Cash(object side){
  var d=side as Dict;long n;
  return d!=null&&d.ContainsKey("robux")&&long.TryParse(Convert.ToString(d["robux"]),out n)&&n>=0&&n<=1000000000?n:0;
 }
 static string TagName(string v){
  string[] names={"","demand","rares","Robux","any","upgrade","downgrade","RAP","wishlist","projecteds","adds"};
  int i;return int.TryParse(v,out i)&&i>0&&i<names.Length?names[i]:"other";
 }
 public static IEnumerable<TradeAd> Parse(string raw){
  var obj=Market.Json().Deserialize<Dict>(raw);
  foreach(var row in (IList)obj["trade_ads"]){
   var a=row as IList;long uid,t;
   if(a==null||a.Count<6||!long.TryParse(Convert.ToString(a[2]),out uid)||uid<=0||!long.TryParse(Convert.ToString(a[1]),out t))continue;
   if(t>1000000000000)t/=1000;
   if(t<1200000000||t>Reading.Now+300)continue;
   if(Values(a[4],"items").Length==0)continue;
   yield return new TradeAd{uid=uid,stamp=t,name=Convert.ToString(a[3]),give=Values(a[4],"items"),take=Values(a[5],"items"),offeredCash=Cash(a[4]),askedCash=Cash(a[5]),tags=String.Join(", ",Values(a[5],"tags").Select(TagName))};
  }
 }
 public bool Match(IEnumerable<Item> bag){return take.Length>0&&take.GroupBy(id=>id).All(g=>bag.Count(x=>x.id==g.Key)>=g.Count());}
}
partial class TradeLens {
 ExtraSettings extra=new ExtraSettings();
 Panel toolsPage,desk;Button[] toolNav;Label toolInfo,toolFoot;int toolIndex,toolVersion;
 TextBox toolQuery;ListBox suggestions;Item focusItem;
 string[] sections={"Trade finder","Deals & sales","Compare items","Heatmap","Portfolio","Trade simulator","Alert settings","Accounts & app","Profit calendar","Cost & risk","Market radar","Price history","Dream items"};
 List<TradeAd> ads;DateTime adTime;
 void SetupTools(){
  toolsPage=new Panel{Bounds=planner.Bounds,Visible=false,Anchor=wide|AnchorStyles.Bottom,BackColor=bg};
  Controls.Add(toolsPage);toolsPage.SendToBack();
  Caption(toolsPage,"Tools",22,5,170,46,20,ink,true);
  toolNav=new Button[sections.Length];
  for(int i=0;i<sections.Length;i++){int k=i;toolNav[i]=Act(toolsPage,sections[i],22,59+30*i,176,28,()=>SelectTool(k));}
  source=Caption(toolsPage,"",22,451,175,77,9,muted);
  Caption(toolsPage,"TradeLens   /   v15.3.0",22,532,175,38,10,muted,true);
  desk=Place(toolsPage,new Panel{BackColor=panel},212,61,896,527);desk.Anchor=wide;
  toolInfo=Caption(toolsPage,"",212,5,475,45,15,ink,true);
  toolQuery=Place(toolsPage,new TextBox{BackColor=tile,ForeColor=ink,Font=new Font("Segoe UI",11),BorderStyle=BorderStyle.FixedSingle},693,14,415,32);
  toolQuery.AccessibleName="Choose a limited by name, acronym or ID";
  suggestions=Place(toolsPage,new ListBox{BackColor=tile,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,IntegralHeight=false},693,44,415,200);
  suggestions.Visible=false;suggestions.BringToFront();
  toolQuery.TextChanged+=(s,e)=>{
   if(!toolQuery.Focused)return;
   string q=toolQuery.Text.Trim().ToLowerInvariant();suggestions.Items.Clear();
   if(q!="")suggestions.Items.AddRange(Item.Find(db.Values,q).Take(30).ToArray());
   suggestions.Visible=suggestions.Items.Count>0;if(suggestions.Visible)suggestions.SelectedIndex=0;
  };
  Action choose=()=>{var x=suggestions.SelectedItem as Item;if(x==null)return;focusItem=x;toolQuery.Text=x.name;extra.query=x.id;SelectTool(toolIndex);};
  suggestions.MouseClick+=(s,e)=>choose();
  toolQuery.KeyDown+=(s,e)=>{
   if(e.KeyCode==Keys.Escape)suggestions.Hide();
   if(!suggestions.Visible)return;
   if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;choose();}
   else if(e.KeyCode==Keys.Up||e.KeyCode==Keys.Down){e.SuppressKeyPress=true;suggestions.SelectedIndex=Math.Max(0,Math.Min(suggestions.Items.Count-1,suggestions.SelectedIndex+(e.KeyCode==Keys.Down?1:-1)));}
  };
  toolQuery.Leave+=(s,e)=>BeginInvoke(new Action(()=>{if(!suggestions.Focused)suggestions.Hide();}));
  suggestions.Leave+=(s,e)=>suggestions.Hide();
  toolFoot=Caption(toolsPage,"Search for an item in the upper right.",212,590,894,32,10,muted);toolFoot.Anchor=low;
 }
 void OpenTools(int page){
  PresenceTab("Tools");assistant.Visible=planner.Visible=catalog.Visible=false;
  Item selected;db.TryGetValue(extra.query??"",out selected);
  focusItem=selected??chosen??db.Values.FirstOrDefault();
  SelectTool(page);
 }
 void SelectTool(int page){
  toolIndex=page;ColorRail();toolVersion++;suggestions.Hide();
  while(desk.Controls.Count>0)desk.Controls[0].Dispose();
  toolInfo.Text=sections[page];toolFoot.Text="Search by item name, acronym or ID at the top right.";
  toolQuery.Visible=page<3||page==5||page==6||page==11||page==12;
  toolQuery.Text=focusItem==null?"":focusItem.name;suggestions.Hide();
  if(page<6&&db.Count==0)Note("Load the catalog with Refresh to use these tools.",15,15,840);
  else switch(page){
   case 0:Finder();break;case 1:Sales();break;case 2:Comparison();break;case 3:Heatmap();break;
   case 4:Portfolio();break;case 5:Practice();break;case 6:AlertSettings();break;case 7:AppSettings();break;
   case 8:Calendar15();break;case 9:Basis15();break;case 10:Radar15();break;case 11:Candles15();break;case 12:Goals15();break;
  }
  RememberLayout(desk);FitGrid(desk,896,527);StyleTools();
 }
 void StyleTools(){
  if(toolsPage==null)return;var p=themes[7];PaintTree(toolsPage,p);
  for(int i=0;i<sections.Length;i++){toolNav[i].BackColor=p[toolIndex==i?5:2];toolNav[i].ForeColor=p[toolIndex==i?13:3];}
  foreach(Button b in desk.Controls.OfType<Button>().Where(b=>b.Tag is Color)){b.BackColor=(Color)b.Tag;b.ForeColor=Palette.Contrast(b.BackColor);}
 }
 Label Note(string text,int x,int y,int w,int h=32,bool strong=false){return Caption(desk,text,x,y,w,h,strong?11:10,strong?ink:muted,strong);}
 Button Do(string text,int x,int y,int w,Action run){return Act(desk,text,x,y,w,36,run);}
 DataGridView Sheet(int y,int h,params string[] columns){
  var table=Place(desk,new DataGridView{ReadOnly=true,MultiSelect=false,RowHeadersVisible=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,BorderStyle=BorderStyle.None,EnableHeadersVisualStyles=false,ColumnHeadersHeight=34,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill},16,y,864,h);
  table.Anchor=wide|AnchorStyles.Bottom;table.RowTemplate.Height=34;
  foreach(var name in columns)table.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=name,FillWeight=name=="Item"?200:100,SortMode=DataGridViewColumnSortMode.NotSortable});
  return table;
 }
 static string Num(long n){return n.ToString("N0");}
 void Browse(string url){try{Process.Start(url);}catch{MessageBox.Show("Could not open "+url);}}
 void Finder(){
  var item=focusItem;var grid=Sheet(94,311,"Trader","Offering","Requesting","Est. gain","Fit","Posted");
  var detail=Note("Load recent ads to find requests you can fill with your Planner inventory.",16,405,855,63);
  var filter=Place(desk,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},17,54,340,32);
  filter.Items.AddRange(new[]{"Fits my inventory","Offering selected item","Requesting selected item","All recent ads"});filter.SelectedIndex=0;
  var headline=Note("Ranked by matching requests, then estimated gain. Ads may expire.",16,6,858,40,true);
  Func<string[],string> names=v=>v.Length==0?"Open to offers":String.Join(" + ",v.Select(id=>db.ContainsKey(id)?db[id].name:"ID "+id));
  Func<TradeAd,long?> gain=a=>a.take.Length==0||a.give.Length==0||!a.take.Concat(a.give).All(db.ContainsKey)?(long?)null:a.give.Sum(k=>db[k].Price)+Evaluation.Net(a.offeredCash)-a.take.Sum(k=>db[k].Price)-a.askedCash;
  Func<TradeAd> pick=()=>grid.CurrentRow==null?null:grid.CurrentRow.Tag as TradeAd;
  grid.CurrentCellChanged+=(s,e)=>{var a=pick();if(a!=null)detail.Text="You get   "+names(a.give)+(a.offeredCash>0?" + "+Num(a.offeredCash)+" R$":"")+"\nYou give   "+names(a.take)+(a.askedCash>0?" + "+Num(a.askedCash)+" R$":"")+(a.tags!=""?"   •   "+a.tags:"");};
  Action render=()=>{
   grid.Rows.Clear();if(ads==null)return;
   var rows=ads.Where(a=>a.uid!=currentUid&&!a.give.Any(id=>extra.banned.Contains(id))&&!a.take.Any(id=>extra.locked.Contains(id))&&(filter.SelectedIndex==0?a.Match(owned):filter.SelectedIndex==1?a.give.Contains(item.id):filter.SelectedIndex==2?a.take.Contains(item.id):true)).OrderByDescending(a=>a.Match(owned)).ThenByDescending(gain);
   foreach(var a in rows){
    var delta=gain(a);int i=grid.Rows.Add(a.name,names(a.give),names(a.take),delta.HasValue?Evaluation.Signed(delta.Value):"—",a.Match(owned)?"Match":"Check",DateTimeOffset.FromUnixTimeSeconds(a.stamp).LocalDateTime.ToString("g"));grid.Rows[i].Tag=a;
   }
   if(grid.Rows.Count>0){grid.CurrentCell=null;grid.CurrentCell=grid.Rows[0].Cells[0];}else detail.Text="No matches. Try All recent ads or choose another item.";
   var asks=ads.Where(a=>a.give.Length==1&&a.give[0]==item.id&&a.offeredCash==0&&a.tags==""&&gain(a).HasValue).Select(a=>-gain(a).Value).OrderBy(x=>x).ToArray();
   headline.Text=grid.Rows.Count+" matches   •   "+(asks.Length==0?"No single-item asks for this limited":"Median requested premium   "+Evaluation.Signed((long)(((decimal)asks[(asks.Length-1)/2]+asks[asks.Length/2])/2))+"   •   "+asks.Length+" ads");
  };
  filter.SelectedIndexChanged+=(s,e)=>render();
  int version=toolVersion;
  var fetch=Do("Load recent ads",371,50,179,()=>{});
  fetch.Click+=async(s,e)=>{
   if(ads!=null&&DateTime.UtcNow-adTime<TimeSpan.FromMinutes(1)){render();return;}
   fetch.Enabled=false;detail.Text="Reading public trade ads…";
   try{
    var raw=await Api.Request("https://api.rolimons.com/tradeads/v1/getrecentads",null);
    if(version!=toolVersion||IsDisposed)return;
    ads=TradeAd.Parse(raw).ToList();adTime=DateTime.UtcNow;render();if(ads.Count==0)detail.Text="No usable ads returned. Open Rolimon's to check the feed.";
   }catch{if(version==toolVersion&&!IsDisposed)detail.Text="Trade ad feed unavailable. Try again later or open Rolimon's.";}
   finally{if(!fetch.IsDisposed)fetch.Enabled=true;}
  };
  Do("Open Rolimon's",563,50,174,()=>Browse("https://www.rolimons.com/tradeads"));
  Do("Review in Assistant",16,474,215,()=>{var a=pick();if(a==null)return;if(!gain(a).HasValue||a.take.Length>4||a.give.Length>4){detail.Text="This ad needs manual review. Select an ad with priced items on both sides.";return;}
   RecallOffer(new SavedOffer{give=a.take,take=a.give,money=new decimal[]{a.askedCash,0,a.offeredCash,0}});OpenAssistant();});
  Do("View profile",245,474,160,()=>{if(pick()!=null)Browse(OwnersPage.Link(pick().uid,false));});
  Do("Open trade",418,474,155,()=>{if(pick()!=null)Browse(OwnersPage.Link(pick().uid,true));});
  toolFoot.Text="Estimates include net Robux. Tags may imply extra requests. Premiums are advertised asks only.";
  render();
 }
 static long Volume(string raw,DateTime now){
  var doc=Market.Json().Deserialize<Dict>(raw);long total=0;bool any=false;
  foreach(Dict point in (IList)doc["volumeDataPoints"]){
   DateTimeOffset date;long n;
   if(DateTimeOffset.TryParse(Convert.ToString(point["date"]),out date)&&long.TryParse(Convert.ToString(point["value"]),out n)&&n>=0&&date.UtcDateTime.Date>now.Date.AddDays(-7)&&date.UtcDateTime.Date<=now.Date){total+=n;any=true;}
  }return any?total:-1;
 }
 void Sales(){
  var item=focusItem;int version=toolVersion;
  var title=Note("Select a limited, then check public Roblox listings and resale volume.",16,8,860,41,true);
  var grid=Sheet(104,310,"Item","Lowest R$","Value","RAP","vs estimate","7d sales","Activity");
  var detail=Note("Discounts compare the lowest returned listing to Value, or RAP if unvalued.",16,416,850,49);
  var single=Do("Check item",16,54,141,()=>{});var multi=Do("Scan watchlist",168,54,201,()=>{});
  Note("Min. discount %",390,55,130);var min=NumberBox(519,57,95,0,100,extra.discount);min.ValueChanged+=(s,e)=>extra.discount=(int)min.Value;
  Func<Item[],Task> scan=async items=>{
   single.Enabled=multi.Enabled=false;grid.Rows.Clear();int deals=0;
   try{
    foreach(var x in items){
     if(version!=toolVersion||IsDisposed)return;
     detail.Text="Checking "+x.name+"…";long price=-1,vol=-1;
     if(!x.id.StartsWith("b:"))try{var page=await OwnersPage.Listings(x.id,"","",Api.Request);price=page.lowest;}catch{}
     if(version!=toolVersion||IsDisposed)return;
     if(!x.id.StartsWith("b:"))try{vol=Volume(await Api.Request("https://economy.roblox.com/v1/assets/"+x.id+"/resale-data",null),DateTime.UtcNow);}catch{}
     if(version!=toolVersion||IsDisposed)return;
     if(vol>=0)volumes[x.id]=vol;
     var delta=PriceChange(x.Price,price);bool deal=price>0&&delta.HasValue&&delta.Value<=-(double)min.Value&&!x.projected;
     if(deal)deals++;
     int i=grid.Rows.Add(x.name,Market.Number(price),Market.Number(x.value),Market.Number(x.rap),Pct(delta),vol<0?"—":Num(vol),vol<0?"Unknown":vol>=70?"High":vol>=7?"Medium":"Low");
     grid.Rows[i].Tag=x;if(deal)grid.Rows[i].Cells[0].Value="Deal   /   "+x.name;grid.Rows[i].Cells[4].Style.ForeColor=themes[7][x.projected?8:deal?6:3];
     if(items.Length>1)await Task.Delay(1000);
    }
    if(version==toolVersion&& !IsDisposed)detail.Text=items.Length==0?"Watch an item first in Market.":deals+" qualifying deals. Projected items excluded. A dash means the source returned no usable data.";
   }finally{if(!single.IsDisposed)single.Enabled=multi.Enabled=true;}
  };
  single.Click+=async(s,e)=>await scan(new[]{item});multi.Click+=async(s,e)=>await scan(stars.Where(db.ContainsKey).Select(id=>db[id]).ToArray());
  Do("Open listing",16,473,170,()=>{if(grid.CurrentRow!=null){var target=(Item)grid.CurrentRow.Tag;Browse(target.id.StartsWith("b:")?"https://www.roblox.com/bundles/"+target.bundle:"https://www.roblox.com/catalog/"+target.id);}});
  Do("Rolimon's Deals",340,473,192,OpenDeals16);
  Do("Compare",198,473,130,()=>{if(grid.CurrentRow!=null){focusItem=(Item)grid.CurrentRow.Tag;SelectTool(2);}});
  toolFoot.Text="High activity means 70+ reported sales in 7 days. Medium means 7–69. Switch tools to stop scanning.";
 }
}
