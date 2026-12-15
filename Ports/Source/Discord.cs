using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using Dict=System.Collections.Generic.Dictionary<string,object>;

class LocalSocket:System.Net.EndPoint{
 readonly byte[] path;
 public LocalSocket(string file){path=Encoding.UTF8.GetBytes(file);if(path.Length>=108)throw new IOException();}
 public override System.Net.Sockets.AddressFamily AddressFamily{get{return System.Net.Sockets.AddressFamily.Unix;}}
 public override System.Net.SocketAddress Serialize(){var a=new System.Net.SocketAddress(AddressFamily,3+path.Length);for(int i=0;i<path.Length;i++)a[i+2]=path[i];return a;}
}
class PresenceClient {
 public const string AppId="1581968794279219233";
 public volatile string status="Off";
 volatile string desired="";
 volatile bool stopped;
 Thread worker;
 string pipePrefix;
 public PresenceClient(string prefix="discord-ipc-"){pipePrefix=prefix;}
 public static string Activity(string tab,string stats,string image=null){
  var body=new Dict{{"details",tab},{"type",0}};
  if(!String.IsNullOrEmpty(image))body.Add("assets",new {large_image=image});
  if(!String.IsNullOrEmpty(stats))body.Add("state",stats);
  return Market.Json().Serialize(body);
 }
 public void Update(string tab,string stats,string image=null){
  desired=Activity(tab,stats,image);
  if(worker!=null||pipePrefix=="test")return;
  status="Connecting to Discord desktop…";
  worker=new Thread(Run){IsBackground=true};worker.Start();
 }
 public void Stop(){stopped=true;if(worker!=null)worker.Join(400);}
 internal static void Write(Stream stream,int op,string text){
  var bytes=Encoding.UTF8.GetBytes(text);
  var buffer=new byte[8+bytes.Length];
  Buffer.BlockCopy(BitConverter.GetBytes(op),0,buffer,0,4);
  Buffer.BlockCopy(BitConverter.GetBytes(bytes.Length),0,buffer,4,4);
  Buffer.BlockCopy(bytes,0,buffer,8,bytes.Length);
  stream.Write(buffer,0,buffer.Length);stream.Flush();
 }
 static async Task<byte[]> Receive(Stream s,int n){
  var b=new byte[n];int pos=0;
  while(pos<n){int read=await s.ReadAsync(b,pos,n-pos).ConfigureAwait(false);if(read==0)throw new EndOfStreamException();pos+=read;}
  return b;
 }
 internal static async Task<Tuple<int,string>> Frame(Stream s){
  var header=await Receive(s,8).ConfigureAwait(false);int len=BitConverter.ToInt32(header,4);
  if(len<0||len>1048576)throw new IOException();
  return Tuple.Create(BitConverter.ToInt32(header,0),Encoding.UTF8.GetString(await Receive(s,len).ConfigureAwait(false)));
 }
 static string Field(Dict d,string key){return d.ContainsKey(key)?Convert.ToString(d[key]):"";}
 internal static string Command(string activity,string nonce){
  return Market.Json().Serialize(new{cmd="SET_ACTIVITY",args=new{pid=Process.GetCurrentProcess().Id,activity=activity==null?null:Market.Json().Deserialize<Dict>(activity)},nonce=nonce});
 }
 internal void Session(Stream pipe){
  Write(pipe,0,Market.Json().Serialize(new{v=1,client_id=AppId}));
  var read=Frame(pipe);bool ready=false;string sent="",pending="";
  var timer=Stopwatch.StartNew();long last=-5000,deadline=10000;
  while(!stopped){
   if(read.Wait(100)){
    var packet=read.Result;
    if(packet.Item1==2)throw new IOException();
    if(packet.Item1==3)Write(pipe,4,packet.Item2);
    if(packet.Item1==1){
     var msg=Market.Json().Deserialize<Dict>(packet.Item2);
     if(Field(msg,"evt")=="ERROR"){status="Discord rejected the update. Check your Discord activity settings and try again.";return;}
     if(Field(msg,"evt")=="READY")ready=true;
     if(pending!=""&&Field(msg,"nonce")==pending&&Field(msg,"cmd")=="SET_ACTIVITY"){pending="";status="Connected • Discord accepted the update";}
    }
    read=Frame(pipe);
   }
   long now=timer.ElapsedMilliseconds;
   if((!ready||pending!="")&&now>deadline)throw new IOException();
   string latest=desired;
   if(ready&&latest!=sent&&pending==""){
    status="Connected • Updating activity…";
    if(now-last<4200)continue;
    pending=Guid.NewGuid().ToString("N");Write(pipe,1,Command(latest,pending));
    sent=latest;last=now;deadline=now+10000;
   }
  }
  if(ready)Write(pipe,1,Command(null,Guid.NewGuid().ToString("N")));
 }
 void Run(){
  while(!stopped){
   bool connected=false;
   for(int i=0;i<10&&!stopped;i++){
    try{
     string runtime=Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");
     if(String.IsNullOrEmpty(runtime)||!Path.IsPathRooted(runtime))break;
     using(var socket=new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.Unix,System.Net.Sockets.SocketType.Stream,System.Net.Sockets.ProtocolType.Unspecified)){
      socket.Connect(new LocalSocket(Path.Combine(runtime,pipePrefix+i)));
      using(var p=new System.Net.Sockets.NetworkStream(socket)){connected=true;status="Waiting for Discord…";Session(p);}
     }
    }catch{if(connected)status="Discord disconnected. Retrying…";}
    if(connected)break;
   }
   if(!connected)status="Waiting for Discord desktop. Open Discord and sign in.";
   for(int n=0;n<100&&!stopped;n++)Thread.Sleep(100);
  }
 }
}
partial class TradeLens {
 Panel discordView;Button discordTab;CheckBox shareTab,shareTotals;
 Label rpcStatus,previewTab,previewStats,accountLabel,accountStats,accountNote;
 string activeTab="Planner",loadedAccount="";

 PresenceClient rpc;System.Windows.Forms.Timer rpcTimer;
 string settingsPath{get{return Path.Combine(folder,"presence.txt");}}
 void SetupDiscord(){
  discordView=new Panel{Bounds=planner.Bounds,BackColor=bg,Anchor=wide|AnchorStyles.Bottom,Visible=false};
  Controls.Add(discordView);discordView.SendToBack();
  Caption(discordView,"Discord Rich Presence",22,12,800,44,19,ink,true);
  Caption(discordView,"Choose what appears on your Discord profile while TradeLens is running.",22,55,1030,31,11,muted);
  var settings=Place(discordView,new Panel{BackColor=panel},22,105,526,322);
  Caption(settings,"Sharing settings",20,14,480,36,14,ink,true);
  shareTab=Place(settings,new CheckBox{Text="Show my active tab on Discord",ForeColor=ink,Font=new Font("Segoe UI",11,FontStyle.Bold)},20,63,490,32);
  Caption(settings,"Only the tab name is shared by default. Your searches,\nusername and trade details stay private.",40,95,465,50,10,muted);
  shareTotals=Place(settings,new CheckBox{Text="Also show account Value and RAP",ForeColor=ink,Font=new Font("Segoe UI",11,FontStyle.Bold)},20,158,490,32);
  Caption(settings,"Uses only the account loaded below. Planner and Webhooks\nhave no effect on these totals.",40,192,470,49,10,muted);
  var invite=Act(settings,"Join our community server!",20,257,300,39,()=>{
   try{System.Diagnostics.Process.Start("https://discord.gg/D6SyGsvt9U");}
   catch{MessageBox.Show("Open https://discord.gg/D6SyGsvt9U in your browser.","TradeLens");}
  });
  invite.FlatAppearance.BorderSize=0;invite.TextAlign=ContentAlignment.MiddleLeft;
  invite.Font=new Font("Segoe UI",11,FontStyle.Underline);invite.ForeColor=mint;
  invite.BackColor=panel;invite.Name="CommunityInvite";
  var previewCard=Place(discordView,new Panel{BackColor=panel},568,105,540,322);
  Caption(previewCard,"Activity preview",20,14,490,36,14,ink,true);
  Place(previewCard,new PictureBox{Image=new Bitmap(PortableLogo),SizeMode=PictureBoxSizeMode.Zoom},22,78,68,68);
  Caption(previewCard,"TradeLens",108,60,405,34,15,ink,true);
  previewTab=Caption(previewCard,"",108,98,415,29,11,ink);
  previewStats=Caption(previewCard,"",108,128,421,30,10,muted);
  rpcStatus=Caption(previewCard,"",20,175,490,56,10,mint,true);
  Caption(previewCard,"Keep Discord desktop open. Your Discord activity privacy\nsettings control who can see your presence.",20,241,490,62,10,muted);
  var account=Place(discordView,new Panel{BackColor=panel},22,446,1086,147);
  accountLabel=Caption(account,"",20,7,478,34,11,ink,true);
  discordAccount=Place(account,new TextBox{MaxLength=21,BackColor=tile,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",12)},20,51,241,30);
  discordAccount.AccessibleName="Discord Roblox username or user ID";
  loadDiscord=Act(account,"Load account",270,47,137,36,LoadDiscordAccount);
  Act(account,"Clear",416,47,76,36,ClearDiscordAccount);
  discordAccount.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;LoadDiscordAccount();}};
  accountStats=Caption(account,"",512,12,554,79,13,mint,true);
  accountNote=Caption(account,"",20,91,1046,44,10,muted);
  try{var prefs=File.ReadAllLines(settingsPath);shareTab.Checked=prefs[0]=="on";shareTotals.Checked=prefs.Length>1&&prefs[1]=="on";}catch{}
  if(Environment.OSVersion.Platform!=PlatformID.Unix){shareTab.Checked=shareTotals.Checked=false;shareTab.Enabled=shareTotals.Enabled=false;shareTab.Text="Sharing unavailable through Wine";}
  shareTab.CheckedChanged+=(s,e)=>SavePresence();shareTotals.CheckedChanged+=(s,e)=>SavePresence();
  rpcTimer=new System.Windows.Forms.Timer{Interval=500};rpcTimer.Tick+=(s,e)=>UpdateStatus();rpcTimer.Start();
  Shown+=(s,e)=>UpdatePresence();
  FormClosed+=(s,e)=>{rpcTimer.Dispose();if(rpc!=null)rpc.Stop();};
  UpdatePreview();
 }
 void SavePresence(){
  try{Directory.CreateDirectory(folder);File.WriteAllLines(settingsPath,new[]{shareTab.Checked?"on":"off",shareTotals.Checked?"on":"off"});}catch{MessageBox.Show("Could not save Discord settings. Changes apply to this session.");}
  UpdatePresence();
 }
 void OpenDiscord(){
  HideHooks();planner.Visible=assistant.Visible=catalog.Visible=false;discordView.Visible=true;
  foreach(var b in new[]{plannerTab,searchTab,assistTab}){b.BackColor=panel;b.ForeColor=ink;}
  discordTab.BackColor=mint;discordTab.ForeColor=bg;
  activeTab="Discord";HeaderColors(activeTab);UpdatePresence();
 }
 void PresenceTab(string tab){
  HideHooks();discordView.Visible=false;discordTab.BackColor=panel;discordTab.ForeColor=ink;
  activeTab=tab;HeaderColors(tab);UpdatePresence();
 }
 void UpdateStatus(){rpcStatus.Text=rpc==null?"Sharing is off":rpc.status;}
 TextBox discordAccount;
 Button loadDiscord;
 string discordStats="",discordNote="Enter a username or numeric Roblox user ID. This account is separate from Planner and Webhooks.";
 int discordVersion;
 void ClearDiscordAccount(){
  Hub.discord=0;
  discordVersion++;discordAccount.Clear();loadedAccount=discordStats="";
  discordNote="No account linked. Discord will only show the active tab if sharing is enabled.";
  discordAccount.Enabled=loadDiscord.Enabled=true;UpdatePresence();
 }
 async void LoadDiscordAccount(){
  Hub.discord=0;
  string raw=discordAccount.Text.Trim();
  if(raw.Length==0){ClearDiscordAccount();return;}
  int token=++discordVersion;
  discordAccount.Enabled=loadDiscord.Enabled=false;loadedAccount=discordStats="";
  discordNote="Reading public inventory and prices…";UpdatePresence();
  try{
   var prices=await GetPresencePrices();
   if(IsDisposed||token!=discordVersion)return;
   await FetchDiscord(raw,prices,Api.Request,token);
  }catch(Exception ex){
   if(!IsDisposed&&token==discordVersion)discordNote="Could not load this account. "+ex.Message;
  }finally{
   if(!IsDisposed&&token==discordVersion){discordAccount.Enabled=loadDiscord.Enabled=true;UpdatePresence();}
  }
 }
 async Task<Dictionary<string,Item>> GetPresencePrices(){
  if(File.Exists(cache)&&DateTime.UtcNow-File.GetLastWriteTimeUtc(cache)<TimeSpan.FromSeconds(90)){
   try{return Market.Parse(File.ReadAllText(cache));}catch{}
  }
  var raw=await LimitedIndex.Live();
  var prices=Market.Parse(raw);
  try{Directory.CreateDirectory(folder);File.WriteAllText(cache,raw);}catch{}
  return prices;
 }
 internal async Task FetchDiscord(string raw,Dictionary<string,Item> prices,Func<string,string,Task<string>> request,int token){
  var api=new Api();long uid;
  bool byId=long.TryParse(raw,out uid);
  if(byId)await api.LoadId(uid,request);else await api.Load(raw.TrimStart('@'),request);
  if(IsDisposed||token!=discordVersion)return;
  loadedAccount=byId?"ID "+uid:"@"+raw.TrimStart('@');
  discordStats="";
  if(api.all.Any(id=>!prices.ContainsKey(id)||prices[id].rap<=0)){
   discordNote="Some items lack prices. Discord totals are hidden until a complete lookup is available.";return;
  }
  var items=api.all.Select(id=>prices[id]).ToArray();
  discordStats="Value "+items.Sum(x=>x.Price).ToString("N0")+"  |  RAP "+items.Sum(x=>x.rap).ToString("N0");
  discordNote="Updated "+DateTime.Now.ToString("t")+"   •   "+items.Length+" copies including holds. RAP fills in missing values. Click Load account to refresh.";
 }
 string UpdatePreview(){
  shareTotals.ForeColor=themes[4][shareTab.Checked?3:4];
  accountLabel.Text="Discord profile • Roblox username or ID";
  accountStats.Text=loadedAccount==""?"No account loaded":loadedAccount+"   /   "+(discordStats==""?"Totals unavailable":discordStats);
  accountNote.Text=discordNote;
  previewTab.Text=activeTab;previewStats.Text=shareTotals.Checked&&shareTab.Checked?discordStats:"";
  return previewStats.Text;
 }

 void UpdatePresence(){
  string stats=UpdatePreview();
  if(shareTab.Checked&&!background&&!privacy13){
   if(rpc==null)rpc=new PresenceClient();
   rpc.Update(activeTab,stats,Hub.avatar&&Link!=null&&Hub.discord==Link.id&&Link.picture!=null&&Link.picture.StartsWith("https://",StringComparison.OrdinalIgnoreCase)?Link.picture:null);
  }else if(rpc!=null){rpc.Stop();rpc=null;}
  UpdateStatus();
 }
}



