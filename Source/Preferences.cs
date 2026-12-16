using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Win32;
using Dict=System.Collections.Generic.Dictionary<string,object>;

partial class TradeLens {
 const string Repo="https://github.com/TradeLensRBLX/TradeLens/releases/latest";
 const string LoginPath=@"Software\Microsoft\Windows\CurrentVersion\Run";
 string updateText="Current version 14.0.2";Image wallpaper;
 bool checkingRelease;
 void RememberAccount(string name){
  if(name!="")extra.accounts=new[]{name}.Concat(extra.accounts).Distinct(StringComparer.OrdinalIgnoreCase).Take(25).ToArray();
 }
 void ResumeWatch(bool loginStart,bool pollNow){
  if(watch!=null||sample||(!loginStart&&!inputs.resumeWatch))return;
  ChangeWatch(pollNow);
  if(watch==null){LogWatch("Resume skipped. "+watchStatus.Text);Alert12("Webhook monitoring could not resume. Check Webhooks.");}
  else if(loginStart)BeginInvoke(new Action(Close));
 }
 void StartExtras(){
  if(extra.wallpaper!="")ApplyWall();
  Disposed+=(s,e)=>{if(wallpaper!=null)wallpaper.Dispose();};
  Shown+=(s,e)=>{
   if(sample||busy)return;
   if(extra.autoCheck)CheckRelease(null);
   ResumeWatch(extra.autoMonitor&&LoginEnabled()&&Environment.GetCommandLineArgs().Contains("--monitor"),true);
  };
 }
 bool LoginEnabled(){
  try{using(var key=Registry.CurrentUser.OpenSubKey(LoginPath))return key!=null&&Convert.ToString(key.GetValue("TradeLens"))==LoginCommand();}catch{return false;}
 }
 string LoginCommand(){return "\""+Application.ExecutablePath+"\" --monitor";}
 void SetLogin(bool enable){
  using(var key=Registry.CurrentUser.CreateSubKey(LoginPath)){
   if(enable)key.SetValue("TradeLens",LoginCommand());
   else if(LoginEnabled())key.DeleteValue("TradeLens",false);
  }
 }
 static Version ReleaseVersion(string raw){
  var meta=Market.Json().Deserialize<Dict>(raw);
  Version v;if(!Version.TryParse(Convert.ToString(meta["tag_name"]).TrimStart('v','V'),out v))throw new FormatException();
  return new Version(v.Major,v.Minor,Math.Max(v.Build,0),Math.Max(v.Revision,0));
 }
 async void CheckRelease(Label label){
  if(checkingRelease)return;checkingRelease=true;
  if(label!=null)label.Text="Checking GitHub…";
  try{
   var latest=ReleaseVersion(await Api.Request("https://api.github.com/repos/TradeLensRBLX/TradeLens/releases/latest",null));
   if(IsDisposed)return;
   bool newer=latest>typeof(TradeLens).Assembly.GetName().Version;
   updateText=newer?"Update available   v"+latest.ToString(3):"Running v14.0.2   •   No newer stable release";
   if(newer&&!background&&MessageBox.Show(this,"TradeLens "+latest.ToString(3)+" is available. Open GitHub to download it?","TradeLens update",MessageBoxButtons.YesNo)==DialogResult.Yes)Browse(Repo);
  }catch{updateText="Could not check releases. Open GitHub to check manually.";}
  finally{checkingRelease=false;if(label!=null&&!label.IsDisposed)label.Text=updateText;}
 }
 void ApplyWall(){
  Bitmap image=null;
  if(extra.wallpaper!="")try{
   if(!Path.IsPathRooted(extra.wallpaper)||extra.wallpaper.StartsWith(@"\\")||new FileInfo(extra.wallpaper).Length>20000000)throw new Exception();
   using(var raw=Image.FromFile(extra.wallpaper)){
    image=new Bitmap(1340,780);
    using(var g=Graphics.FromImage(image)){
     float scale=Math.Max(1340f/raw.Width,780f/raw.Height);float w=raw.Width*scale,h=raw.Height*scale;
     g.DrawImage(raw,(1340-w)/2,(780-h)/2,w,h);
     using(var brush=new SolidBrush(Color.FromArgb(extra.shade*255/100,themes[0][0])))g.FillRectangle(brush,0,0,1340,780);
    }
   }
  }catch{if(image!=null)image.Dispose();image=null;extra.wallpaper="";toolFoot.Text="Choose a local PNG or JPEG under 20 MB.";}
  foreach(var c in new[]{marketPage,planner,assistant,catalog,themePage,toolsPage,studio,reports12,hooks,discordView}){
   c.BackgroundImageLayout=ImageLayout.Stretch;c.BackgroundImage=image;
  }
  var old=wallpaper;wallpaper=image;if(old!=null)old.Dispose();
 }
 void AppSettings(){
  Note("Saved Roblox accounts",16,9,500,35,true);
  var list=Place(desk,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},16,56,264,35);
  list.Items.AddRange(extra.accounts);if(list.Items.Count>0)list.SelectedIndex=0;
  Do("Load Planner",294,49,150,()=>{if(list.SelectedIndex>=0&&!busy){user.Text=list.Text;Switch(false);Lookup();}});
  Do("Load Discord",455,49,142,()=>{if(list.SelectedIndex>=0){discordAccount.Text=list.Text;OpenDiscord();LoadDiscordAccount();}});
  Do("Remove",609,49,115,()=>{extra.players=extra.players.Where(a=>a.name!=list.Text).ToArray();extra.accounts=extra.accounts.Where(a=>a!=list.Text).ToArray();SelectTool(7);});
  Do("Save Planner",735,49,142,()=>{RememberAccount(user.Text.Trim().TrimStart('@'));SelectTool(7);});
  Note("Successful Planner lookups are remembered here. Switching accounts leaves your webhook ID unchanged.",16,93,860);
  Note("Startup and releases",16,136,830,35,true);
  bool initial=LoginEnabled();
  var login=Option("Start TradeLens when I sign in to Windows",initial,16,175,421,b=>{});
  var resume=Option("Start monitoring in the tray at sign-in",extra.autoMonitor&&initial,450,175,406,b=>extra.autoMonitor=b);
  resume.Enabled=initial;
  login.CheckedChanged+=(s,e)=>{
   try{SetLogin(login.Checked);resume.Enabled=login.Checked;if(!login.Checked)resume.Checked=false;}
   catch{toolFoot.Text="Windows did not save the sign-in preference.";login.Enabled=false;resume.Enabled=false;}
  };
  Option("Check GitHub for updates on launch",extra.autoCheck,16,219,396,b=>extra.autoCheck=b);
  var label=Note(updateText,16,259,839,40);
  Do("Check now",450,217,173,()=>CheckRelease(label));Do("Open releases",635,217,242,()=>Browse(Repo));
  Note("Background image",16,316,541,36,true);
  Do("Choose image",16,366,166,()=>{using(var d=new OpenFileDialog{Filter="Local picture|*.jpg;*.jpeg;*.png"})if(d.ShowDialog(this)==DialogResult.OK){extra.wallpaper=d.FileName;ApplyWall();}});
  Do("Remove",195,366,132,()=>{extra.wallpaper="";ApplyWall();});
  Note("Overlay %",380,366,92);
  var shade=NumberBox(474,370,88,0,100,extra.shade);shade.ValueChanged+=(s,e)=>{extra.shade=(int)shade.Value;ApplyWall();};
  Note("Choose a local image under 20 MB. A higher overlay makes the image less visible.\nUpdates open the release page for your approval. If you move or replace the EXE, re-enable startup.",16,423,850,80);
  toolFoot.Text="Sign-in monitoring uses the saved webhook and Roblox ID. It only starts if you enable both options.";
 }
}
