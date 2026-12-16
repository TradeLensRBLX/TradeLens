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
     using(var p=new NamedPipeClientStream(".",pipePrefix+i,PipeDirection.InOut,PipeOptions.Asynchronous,System.Security.Principal.TokenImpersonationLevel.Identification)){
      p.Connect(120);connected=true;status="Waiting for Discord…";Session(p);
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
  Caption(discordView,"Discord Rich Presence",22,9,650,45,19,ink,true);
  var settings=Place(discordView,new Panel{BackColor=panel},22,65,656,143);
  Caption(settings,"Sharing settings",15,4,620,30,13,ink,true);
  shareTab=Place(settings,new CheckBox{Text="Show my active tab on Discord",ForeColor=ink,Font=new Font("Segoe UI",11,FontStyle.Bold)},16,36,620,29);
  shareTotals=Place(settings,new CheckBox{Text="Also show account Value and RAP",ForeColor=ink,Font=new Font("Segoe UI",11,FontStyle.Bold)},16,65,620,29);
  Caption(settings,"Totals use the account below. Searches and trade details stay private.\nThe public community widget works even when sharing is off.",17,94,618,45,10,muted);
  var previewCard=Place(discordView,new Panel{BackColor=panel},22,221,656,165);
  Caption(previewCard,"Activity preview",15,6,285,29,13,ink,true);
  Place(previewCard,new PictureBox{Image=Icon.ToBitmap(),SizeMode=PictureBoxSizeMode.Zoom},16,44,68,68);
  Caption(previewCard,"TradeLens",98,37,540,26,13,ink,true);
  previewTab=Caption(previewCard,"",98,64,540,24,10,ink);
  previewStats=Caption(previewCard,"",98,90,544,26,10,muted);
  rpcStatus=Caption(previewCard,"",307,5,332,31,9,mint,true);
  Caption(previewCard,"Keep Discord desktop open and allow activity sharing to display your status.",16,119,630,36,10,muted);
  var account=Place(discordView,new Panel{BackColor=panel},22,399,656,195);
  accountLabel=Caption(account,"",16,6,630,31,11,ink,true);
  discordAccount=Place(account,new TextBox{MaxLength=21,BackColor=tile,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",12)},16,46,323,30);
  discordAccount.AccessibleName="Discord Roblox username or user ID";
  loadDiscord=Act(account,"Load account",348,41,170,36,LoadDiscordAccount);
  Act(account,"Clear",527,41,112,36,ClearDiscordAccount);
  discordAccount.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;LoadDiscordAccount();}};
  accountStats=Caption(account,"",16,80,620,59,12,mint,true);
  accountNote=Caption(account,"",16,140,621,49,10,muted);
  SetupCommunity();
  try{var prefs=File.ReadAllLines(settingsPath);shareTab.Checked=prefs[0]=="on";shareTotals.Checked=prefs.Length>1&&prefs[1]=="on";}catch{}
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



static class Community14 {
 public const string Server="1581984670332096574";
 public const string Invite="https://discord.gg/D6SyGsvt9U";
 public const string Url="https://discord.com/widget?id="+Server+"&theme=dark";
 public const string Html="<!doctype html><html><head><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><style>html,body,iframe{margin:0;width:100%;height:100%;border:0;display:block;overflow:hidden}body{background:#202225}</style></head><body>"+
  "<iframe src=\""+Url+"\" width=\"350\" height=\"500\" allowtransparency=\"true\" frameborder=\"0\" sandbox=\"allow-popups allow-popups-to-escape-sandbox allow-same-origin allow-scripts\"></iframe></body></html>";
 public static int Count(string raw){
  var obj=Market.Json().Deserialize<Dict>(raw);int n;
  if(Convert.ToString(obj["id"])!=Server||!int.TryParse(Convert.ToString(obj["presence_count"]),out n)||n<0)throw new FormatException();
  return n;
 }
}
partial class TradeLens {
 Button communityHome;
 Panel widgetHost;
 Label widgetHint;
 bool communityBusy,widgetStarted;
 DateTime communityNext=DateTime.MinValue;
 void SetupCommunity(){
  var card=Place(discordView,new Canvas12{BackColor=panel},694,16,414,578);
  widgetHost=Place(card,new Panel{BackColor=tile},32,12,350,500);
  widgetHint=Caption(widgetHost,"Loading Discord...",12,166,326,110,11,muted);
  widgetHint.TextAlign=ContentAlignment.MiddleCenter;
  var retry=Act(widgetHost,"Retry",113,288,124,35,()=>{
   var old=widgetHost.Controls["DiscordWidget"];
   if(old!=null)old.Dispose();
   widgetHost.Controls["RetryWidget"].Visible=false;
   widgetHint.Text="Loading Discord...";
   try{WidgetRuntime14.Register();StartWidget14();}catch{WidgetFallback14();}
  });
  retry.Name="RetryWidget";retry.Visible=false;
  Act(card,"Open in browser",32,524,169,40,()=>Browse(Community14.Url));
  var join=Act(card,"Join server",211,524,171,40,()=>Browse(Community14.Invite));
  join.BackColor=mint;join.ForeColor=bg;
  discordView.VisibleChanged+=(s,e)=>{
   if(!discordView.Visible||widgetStarted)return;
   widgetStarted=true;
#if WINDOWS_OCR
   try{WidgetRuntime14.Register();StartWidget14();}
   catch(Exception ex){WidgetFallback14();widgetHint.Text+=" "+ex.GetBaseException().GetType().Name;}
#else
   widgetHint.Text="Use Open in browser to view the official Discord widget on this platform.";
#endif
  };
  var timer=new System.Windows.Forms.Timer{Interval=5000};
  timer.Tick+=(s,e)=>RefreshCommunity();
  Shown+=(s,e)=>{timer.Start();RefreshCommunity();};
  FormClosed+=(s,e)=>timer.Dispose();
 }
 void WidgetFallback14(){
  if(IsDisposed||widgetHost.IsDisposed)return;
  widgetHint.Text="Discord could not load here. Open the widget in your browser or check Microsoft Edge WebView2.";
  widgetHint.BringToFront();
  widgetHost.Controls["RetryWidget"].Visible=true;widgetHost.Controls["RetryWidget"].BringToFront();
 }
 async void RefreshCommunity(){
  if(IsDisposed||communityHome==null||!Visible||WindowState==FormWindowState.Minimized||!home.Visible||communityBusy||DateTime.UtcNow<communityNext)return;
  communityBusy=true;communityNext=DateTime.UtcNow.AddMinutes(1);
  try{
   int count=Community14.Count(await Api.Request("https://discord.com/api/v10/guilds/"+Community14.Server+"/widget.json",null));
   if(!IsDisposed)communityHome.Text="Discord   /   "+count.ToString("N0")+" online";
  }catch{if(!IsDisposed)communityHome.Text="Discord community";}
  finally{communityBusy=false;}
 }
}
#if WINDOWS_OCR
static class WidgetRuntime14 {
 static bool registered;
 static byte[] Resource(string name){
  using(var s=typeof(WidgetRuntime14).Assembly.GetManifestResourceStream(name))
  using(var b=new MemoryStream()){s.CopyTo(b);return b.ToArray();}
 }
 public static void Register(){
  if(registered)return;
  var loaded=new Dictionary<string,System.Reflection.Assembly>();
  AppDomain.CurrentDomain.AssemblyResolve+=(sender,args)=>{
   string n=new System.Reflection.AssemblyName(args.Name).Name;
   if(n!="Microsoft.Web.WebView2.Core"&&n!="Microsoft.Web.WebView2.WinForms")return null;
   lock(loaded){
    System.Reflection.Assembly asm;
    if(!loaded.TryGetValue(n,out asm))loaded[n]=asm=System.Reflection.Assembly.Load(Resource(n+".dll"));
    return asm;
   }
  };
  registered=true;
 }
 public static string Loader(string folder){
  string arch=Environment.Is64BitProcess?"x64":"x86";
  string root=Path.Combine(folder,"WebView2","1.0.2903.40",arch);
  Directory.CreateDirectory(root);
  var file=Path.Combine(root,"WebView2Loader.dll");
  byte[] expected=Resource("loader-"+arch);
  if(!File.Exists(file)||!File.ReadAllBytes(file).SequenceEqual(expected))File.WriteAllBytes(file,expected);
  foreach(string name in new[]{"WebView2.LICENSE.txt","WebView2.NOTICE.txt"})
   if(!File.Exists(Path.Combine(root,name)))File.WriteAllBytes(Path.Combine(root,name),Resource(name));
  return root;
 }
}
partial class TradeLens {
 static bool loaderSet14;
 async void StartWidget14(){
  Microsoft.Web.WebView2.WinForms.WebView2 web=null;
  try{
   if(!loaderSet14){
    Microsoft.Web.WebView2.Core.CoreWebView2Environment.SetLoaderDllFolderPath(WidgetRuntime14.Loader(folder));
    loaderSet14=true;
   }
   web=new Microsoft.Web.WebView2.WinForms.WebView2{Dock=DockStyle.Fill,Name="DiscordWidget",DefaultBackgroundColor=Color.FromArgb(32,34,37)};
   widgetHost.Controls.Add(web);web.BringToFront();
   var environment=await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null,Path.Combine(folder,"DiscordWidgetProfile"));
   if(web.IsDisposed||IsDisposed)return;
   await web.EnsureCoreWebView2Async(environment);
   if(web.IsDisposed||IsDisposed)return;
   var core=web.CoreWebView2;
   core.Settings.AreHostObjectsAllowed=false;
   core.Settings.IsWebMessageEnabled=false;
   core.Settings.AreDevToolsEnabled=false;
   core.Settings.AreDefaultContextMenusEnabled=false;
   core.Settings.IsStatusBarEnabled=false;
   core.PermissionRequested+=(s,e)=>e.State=Microsoft.Web.WebView2.Core.CoreWebView2PermissionState.Deny;
   core.DownloadStarting+=(s,e)=>e.Cancel=true;
   core.NewWindowRequested+=(s,e)=>{
    e.Handled=true;Uri url;
    if(e.IsUserInitiated&&Uri.TryCreate(e.Uri,UriKind.Absolute,out url)&&url.Scheme=="https"&&(url.Host=="discord.gg"||url.Host=="discord.com"||url.Host.EndsWith(".discord.com",StringComparison.OrdinalIgnoreCase)))Browse(url.AbsoluteUri);
   };
   core.NavigationStarting+=(s,e)=>{if(e.Uri!="about:blank"&&!e.Uri.StartsWith("data:text/html",StringComparison.OrdinalIgnoreCase))e.Cancel=true;};
   core.FrameNavigationCompleted+=(s,e)=>{if(!e.IsSuccess&&e.WebErrorStatus!=Microsoft.Web.WebView2.Core.CoreWebView2WebErrorStatus.OperationCanceled&&!web.IsDisposed){web.Visible=false;WidgetFallback14();}};
   core.NavigateToString(Community14.Html);
  }catch(Exception ex){if(web!=null&&!web.IsDisposed)web.Dispose();WidgetFallback14();widgetHint.Text+=" "+ex.GetBaseException().GetType().Name;}
 }
}
#endif
