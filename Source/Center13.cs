using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;

class Snapshot13 {
 public long time,total,rap;
 public Dictionary<string,int> count=new Dictionary<string,int>(),held=new Dictionary<string,int>();
 public Dictionary<string,long> price=new Dictionary<string,long>();
 public Dictionary<string,string> trend=new Dictionary<string,string>();
}
class Book13 {
 public List<Snapshot13> history=new List<Snapshot13>();
 public List<string> log=new List<string>();
 public long best,bestRAP,goal=10000;
 public int style=1;
 public bool arrivals=true,release=true,risk=true,changes=true,drop=true,goals=true,offers=true,daily,weekly;
 public string day="",week="";
 public Dictionary<string,long> margins=new Dictionary<string,long>();
#if WINDOWS_OCR
 public string webhook="";
#else
 [System.Web.Script.Serialization.ScriptIgnore] public string webhook="";
#endif
}
class Hub13 {
 public Dictionary<string,Book13> books=new Dictionary<string,Book13>();
#if WINDOWS_OCR
 public List<Link13> links=new List<Link13>();
#else
 [System.Web.Script.Serialization.ScriptIgnore] public List<Link13> links=new List<Link13>();
#endif
 public long active,discord;
 public bool avatar;
}
partial class TradeLens {
 Hub13 Hub{get{return inputs.hub;}}
 Link13 Link{get{return Hub.links.FirstOrDefault(l=>l.id==Hub.active&&l.id==currentUid);}}
 Book13 Book(long uid){
  Book13 b;var key=uid.ToString();
  if(!Hub.books.TryGetValue(key,out b))Hub.books[key]=b=new Book13();return b;
 }
 string Badge13(string id){
  if(sample||currentUid<=0||!inputs.plans.ContainsKey(currentUid.ToString()))return "";
  var p=Copies;int n=p.live.Count(x=>x==id)+p.held.Count(x=>x==id);
  return n>0?"OWNED x"+n+"    ":"";
 }
 bool cloudBusy;
 async Task<Api> LinkedInventory(Link13 link,CancellationToken token){
  if(cloudBusy)throw new InvalidOperationException("Inventory refresh already running.");
  cloudBusy=true;
  try{
   var ids=await Roblox13.Inventory(link,SaveInputs,token);token.ThrowIfCancellationRequested();
   if(!Hub.links.Contains(link))throw new OperationCanceledException();
   var a=new Api{uid=link.id};
   a.all=ids.Where(db.ContainsKey).ToList();
   try{
    var publicList=new Api();await publicList.LoadId(link.id,Api.Request);
    // Public collectibles expose holds. Prefer their complete copy list when available.
    if(publicList.all.Count>0||a.all.Count==0)return publicList;
   }catch{token.ThrowIfCancellationRequested();}
   a.unknown=true;a.held=a.all.Count;return a;
  }finally{cloudBusy=false;}
 }
 async Task LoadLink(Link13 link,CancellationToken token){
  if(busy||db.Count==0||sample)throw new InvalidOperationException("Wait for prices to load, then choose Use account.");
  busy=true;syncVersion++;syncing=false;State();
  try{
   await Roblox13.Renew(link,SaveInputs);token.ThrowIfCancellationRequested();
   Api a=null;
   if(link.inventory){try{a=await LinkedInventory(link,token);}catch(OperationCanceledException){throw;}catch{token.ThrowIfCancellationRequested();Tell13("Connected. Trying public inventory because Open Cloud was unavailable.");}}
   if(a==null){a=new Api();await a.LoadId(link.id,Api.Request);}
   token.ThrowIfCancellationRequested();if(IsDisposed||!Hub.links.Contains(link))return;
   Hub.active=link.id;user.Text=link.name;ApplyInventory(link.name,a,true);SaveInputs();
  }finally{busy=false;if(!IsDisposed)State();}
 }
 async Task Refresh13(Api a,long id){
  var link=Link;
  if(link!=null){
   if(cloudBusy||working13)throw new InvalidOperationException("Complete the account change first.");
   await Roblox13.Renew(link,SaveInputs);
   if(link!=Link)throw new OperationCanceledException();
  }
  if(link!=null&&link.inventory){
   try{await a.LoadId(id,Api.Request);if(a.all.Count!=0||Copies.live.Count+Copies.held.Count==0)return;}catch{if(link!=Link)throw;}
   var result=await LinkedInventory(link,CancellationToken.None);
   a.ids=result.ids;a.all=result.all;a.held=result.held;a.unknown=result.unknown;
  }else await a.LoadId(id,Api.Request);
 }
 bool privacy13;
 void Privacy13(){
  if(privacy13)return;
  privacy13=true;UpdatePresence();
  using(var cover=new Form{Text="TradeLens   /   Privacy mode",BackColor=bg,FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,Bounds=Bounds,ShowInTaskbar=false}){
   var center=Place(cover,new Panel{BackColor=panel},(cover.Width-490)/2,(cover.Height-190)/2,490,190);
   Caption(center,"TradeLens   /   Privacy mode",24,18,444,46,18,ink,true);
   Caption(center,"Account details are hidden. Rich Presence is paused.",24,68,444,32,11,muted);
   Act(center,"Return to TradeLens",24,117,442,45,cover.Close);
   PaintTree(cover,themes[1]);cover.ShowDialog(this);
  }
  privacy13=false;UpdatePresence();
 }
 Form center13;Panel page13;Label status13;Button[] tabs13;
 CancellationTokenSource auth13;
 int section13;
 bool working13;
 string FormatTime13(long t){return DateTimeOffset.FromUnixTimeSeconds(t).LocalDateTime.ToString("g");}
 void OpenCenter(){Center13(0);}
 void Center13(int index){
  if(center13!=null||working13)return;
  using(var d=new Form{Text="TradeLens   /   Account center",Icon=Icon,ClientSize=new Size(1030,625),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,AutoScaleMode=AutoScaleMode.None,BackColor=bg}){
   center13=d;
   Caption(d,"TradeLens",18,9,174,50,19,ink,true);
   string[] names={"Accounts","Trade Viewer","Portfolio","Activity","Trade ideas","Alert settings"};
   tabs13=names.Select((name,i)=>Act(d,name,14,76+i*48,163,42,()=>Show13(i))).ToArray();
   Act(d,"Privacy mode",14,465,163,39,()=>{d.Close();BeginInvoke(new Action(Privacy13));});
   Act(d,"Done",14,514,163,39,d.Close);
   status13=Caption(d,"",18,565,992,50,10,muted);
   page13=Place(d,new Panel{BackColor=panel},192,14,822,540);
   d.FormClosing+=(s,e)=>{if(auth13!=null)auth13.Cancel();};
   PaintTree(d,themes[1]);Show13(index);
   try{d.ShowDialog(this);}finally{center13=null;page13=null;status13=null;SaveInputs();}
  }
 }
 void Tell13(string t){if(status13!=null&&!status13.IsDisposed)status13.Text=t;}
 void Show13(int i){
  if(working13)return;
  section13=i;while(page13.Controls.Count>0)page13.Controls[0].Dispose();
  Tell13(currentUid>0?currentUser+"   /   Roblox ID "+currentUid+"     •     "+(Link==null?"Public lookup":"Connected via Roblox"):"No account required. Enter a username or Roblox ID to begin.");
  if(i==0)Accounts13();if(i==1)Viewer13();if(i==2)Stats13();if(i==3)Timeline13();if(i==4)Ideas13();if(i==5)Alerts13();
  var p=themes[1];PaintTree(page13,p);
  for(int k=0;k<tabs13.Length;k++){tabs13[k].BackColor=p[k==i?5:2];tabs13[k].ForeColor=p[k==i?13:3];}
 }
 void Head13(string title,string subtitle){
  Caption(page13,title,20,9,785,40,17,ink,true);Caption(page13,subtitle,20,50,782,28,10,muted);
 }
 TextBox Field13(string text,int x,int y,int w){
  return Place(page13,new TextBox{Text=text,Font=new Font("Segoe UI",11),BorderStyle=BorderStyle.FixedSingle,BackColor=tile,ForeColor=ink},x,y,w,31);
 }
 Button Do13(string text,int x,int y,int w,Action fn){return Act(page13,text,x,y,w,37,fn);}
 TextBox Body13(int y,int height){
  return Place(page13,new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BorderStyle=BorderStyle.None,Font=new Font("Segoe UI",11),BackColor=tile,ForeColor=ink},20,y,782,height);
 }
 CheckBox Toggle13(string label,bool value,int x,int y,int w,Action<bool> set){
  var c=Place(page13,new CheckBox{Text=label,Checked=value,Font=new Font("Segoe UI",10),ForeColor=ink},x,y,w,32);
  c.CheckedChanged+=(s,e)=>set(c.Checked);return c;
 }
 void Leave13(Action action){center13.Close();BeginInvoke(action);}
 async void Run13(Func<CancellationToken,Task<string>> fn){
  if(working13||syncing||busy){Tell13("Wait for the current refresh to finish.");return;}
  var owner=center13;working13=true;string message="";
  using(var cts=new CancellationTokenSource(TimeSpan.FromMinutes(3))){
   auth13=cts;
   try{message=await fn(cts.Token);}
   catch(OperationCanceledException){message="Cancelled or timed out. Try again.";}
   catch(InvalidOperationException ex){message=ex.Message;}
   catch(System.Net.Sockets.SocketException){message="Cannot open localhost port 43819. Close any other sign-in attempt and retry.";}
   catch{message="Connection failed. Check your internet, redirect URL and app permissions. Public lookup remains available.";}
   finally{working13=false;auth13=null;}
  }
  if(center13==owner&&owner!=null){Show13(section13);Tell13(message);}
 }
 async void Avatar13(PictureBox pic,long id){
  if(busy)return;
  try{var img=await Thumbs.Avatar(id);if(pic.IsDisposed||currentUid!=id){img.Dispose();return;}pic.Image=img;pic.Disposed+=(s,e)=>img.Dispose();}catch{}
 }
 void Accounts13(){
  Head13("Roblox accounts","Look up any public inventory, or connect your own account in the browser.");
  var field=Field13(user.Text,20,94,339);field.AccessibleName="Username or Roblox ID";
  var load=Do13("Look up name or ID",370,88,213,()=>{if(working13||busy||!lookup.Enabled||String.IsNullOrWhiteSpace(field.Text)){Tell13("Enter a username or ID after prices finish loading.");return;}string q=field.Text;Leave13(()=>{user.Text=q;Switch(false);Lookup();});});
  field.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;load.PerformClick();}};
  Do13("Saved inventories",594,88,208,()=>Leave13(()=>Insights(4)));
  var pic=Place(page13,new PictureBox{SizeMode=PictureBoxSizeMode.Zoom},20,144,80,80);
  if(profile!=null&&profile.ReportAvatar!=null){pic.Image=new Bitmap(profile.ReportAvatar);pic.Disposed+=(s,e)=>pic.Image.Dispose();}
  if(currentUid>0&&pic.Image==null)Avatar13(pic,currentUid);
  string name=Link==null?currentUser:Link.display+"   @"+Link.name;
  Caption(page13,currentUid>0?name+"    /    "+currentUid:"No player loaded",117,144,680,35,13,ink,true);
  var items=Actual13();
  Caption(page13,items.Count+" copies     "+Market.Totals(items),117,183,681,35,11,mint,true);
  Caption(page13,"Connected accounts",20,235,360,35,13,ink,true);
  var list=Place(page13,new ListBox{BorderStyle=BorderStyle.None,IntegralHeight=false,Font=new Font("Segoe UI",11),BackColor=tile,ForeColor=ink},20,279,510,110);
  foreach(var l in Hub.links)list.Items.Add("@"+l.name+"    /    "+l.id+(l==Link?"    Active":""));
  if(list.Items.Count>0)list.SelectedIndex=Math.Max(0,Hub.links.IndexOf(Link));
  Func<Link13> pick=()=>list.SelectedIndex>=0&&list.SelectedIndex<Hub.links.Count?Hub.links[list.SelectedIndex]:null;
  Do13("Use account",545,279,257,()=>{var l=pick();if(l!=null)Run13(async ct=>{Tell13("Updating inventory…");await LoadLink(l,ct);return "Account loaded.";});});
  Do13("Disconnect",545,329,257,()=>{var l=pick();if(l==null||working13)return;
   Run13(async ct=>{Hub.links.Remove(l);if(Hub.books.ContainsKey(l.id.ToString()))Book(l.id).webhook="";if(Hub.active==l.id){Hub.active=0;syncVersion++;syncing=false;}if(Hub.discord==l.id){Hub.discord=0;Hub.avatar=false;ClearDiscordAccount();}SaveInputs();
    try{await Roblox13.Revoke(l);}catch{return "Disconnected locally. Check authorized apps on Roblox to revoke remote access.";}return "Disconnected. Saved Planner snapshots remain local.";});});
  var inv=Toggle13("Request inventory read access",true,20,398,311,b=>{});
  Do13("Connect with Roblox",20,440,262,()=>{bool read=inv.Checked;
   Run13(async ct=>{Tell13("Approve in your browser. Waiting up to three minutes…");
    var l=await Roblox13.SignIn(ct,read);ct.ThrowIfCancellationRequested();
    Hub.links.RemoveAll(x=>x.id==l.id);Hub.links.Add(l);SaveInputs();
    Tell13("Connected. Loading account…");await LoadLink(l,ct);return "Connected as @"+l.name+". You can switch back to public lookup at any time.";});});
  Do13("Cancel login",294,440,138,()=>{if(auth13!=null)auth13.Cancel();});
  Do13("Use for Discord",444,440,174,()=>{if(Link==null){Tell13("Use a connected account first.");return;}Hub.discord=Link.id;discordAccount.Text=Link.id.ToString();Presence13();SaveInputs();Tell13("Linked. Choose sharing options on the Discord page.");});
  Toggle13("Share avatar",Hub.avatar,640,441,166,v=>{Hub.avatar=v;UpdatePresence();});
  Caption(page13,"Sign-in is optional. No Roblox passwords or cookies. Ctrl+Shift+P opens privacy mode from the main window.",20,483,780,45,9,muted);
 }
 List<Item> Actual13(){
  if(currentUid<=0||sample||!inputs.plans.ContainsKey(currentUid.ToString()))return new List<Item>();
  return Copies.live.Concat(Copies.held).Where(db.ContainsKey).Select(id=>db[id]).ToList();
 }
 void Presence13(){
  if(Hub.discord==0)return;
  if(Link==null||Hub.discord!=Link.id){loadedAccount=discordStats="";discordNote="Return to the linked profile to share totals.";UpdatePresence();return;}
  var a=Actual13();loadedAccount="@"+Link.name;
  discordStats=a.Count==Copies.live.Count+Copies.held.Count&&a.All(x=>x.rap>0)?"Value "+Num(a.Sum(x=>x.Price))+"  |  RAP "+Num(a.Sum(x=>x.rap)):"";
  discordNote="Linked account. Totals include held copies and exclude manual items.";UpdatePresence();
 }
}
