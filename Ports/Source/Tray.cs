using System;
using System.IO;
using System.Windows.Forms;
partial class TradeLens {
 bool background { get {return false;} }
 void SetupTray(){
  FormClosing+=(s,e)=>{
   if(watch==null||e.CloseReason!=CloseReason.UserClosing)return;
   e.Cancel=true;WindowState=FormWindowState.Minimized;
  };
 }
 void StopFromTray(){if(watch!=null)ToggleWatch();WindowState=FormWindowState.Normal;OpenHooks();}
 static void RunSingleInstance(){
  using(var app=new TradeLens()){
   Directory.CreateDirectory(app.folder);
   FileStream guard;
   try{guard=new FileStream(Path.Combine(app.folder,"running.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);guard.Lock(0,1);}
   catch(IOException){MessageBox.Show("TradeLens is already running or the settings folder is unavailable.");return;}
   using(guard)Application.Run(app);
  }
 }
}
