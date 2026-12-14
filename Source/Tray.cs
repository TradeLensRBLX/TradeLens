using System;
using System.Windows.Forms;

partial class TradeLens {
 NotifyIcon tray;
 bool quitting,background;
 void SetupTray(){
  var menu=new ContextMenuStrip();
  menu.Items.Add("Open TradeLens",null,(s,e)=>RestoreWindow());
  menu.Items.Add("Stop monitoring",null,(s,e)=>StopFromTray());
  menu.Items.Add(new ToolStripSeparator());
  menu.Items.Add("Exit TradeLens",null,(s,e)=>QuitFromTray());
  tray=new NotifyIcon{Icon=Icon,Text="TradeLens - Monitoring every 3 minutes",ContextMenuStrip=menu};
  tray.DoubleClick+=(s,e)=>RestoreWindow();
  FormClosing+=(s,e)=>{
   if(quitting||watch==null||e.CloseReason!=CloseReason.UserClosing)return;
   e.Cancel=true;
   if(background)return;
   background=true;
   tray.Visible=true;
   poll.Stop();rpcTimer.Stop();
   if(rpc!=null){rpc.Stop();rpc=null;}
   Hide();
   if(ShowInTaskbar)tray.ShowBalloonTip(4000,"TradeLens is monitoring","Webhook alerts are still active. Right-click the tray icon to stop monitoring or exit.",ToolTipIcon.Info);
  };
  Disposed+=(s,e)=>{tray.Visible=false;tray.Dispose();menu.Dispose();};
 }
 void RestoreWindow(){
  if(IsDisposed||quitting)return;
  bool wasHidden=background;
  background=false;
  if(!Visible)Show();
  if(WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;
  tray.Visible=watch!=null&&extra.desktop;
  if(wasHidden){poll.Start();rpcTimer.Start();UpdatePresence();}
  Activate();
 }
 void StopFromTray(){
  if(watch!=null)ToggleWatch();
  RestoreWindow();OpenHooks();
 }
 void QuitFromTray(){quitting=true;Close();}
 static void RunSingleInstance(){
  bool first;
  using(var signal=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,@"Local\TradeLens.Show.4BEF2389",out first)){
   if(!first){signal.Set();return;}
   using(var window=new TradeLens())
   using(var listen=new Timer{Interval=500}){
    listen.Tick+=(s,e)=>{if(signal.WaitOne(0))window.RestoreWindow();};
    listen.Start();
    Application.Run(window);
   }
  }
 }
}
