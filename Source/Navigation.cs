using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
partial class TradeLens {
 Button[] nav12,sideLinks;Label[] groups;
 Label title12,accountTitle;PictureBox accountPic;Button bell,shortcuts,credits;
 TextBox globalFind;
 // Request a fresh frame for every child window after switching back.
 // A restore can finish after Activated, so repeat once after the transition.
 readonly Timer settlePaint=new Timer{Interval=180};
 bool paintQueued,wasMinimized;
 void SetupRestorePaint(){
  Activated+=(s,e)=>QueueRestorePaint();
  VisibleChanged+=(s,e)=>{if(Visible)QueueRestorePaint();else settlePaint.Stop();};
  Resize+=(s,e)=>{
   bool minimized=WindowState==FormWindowState.Minimized;
   if(minimized)settlePaint.Stop();
   else if(wasMinimized)QueueRestorePaint();
   wasMinimized=minimized;
  };
  settlePaint.Tick+=(s,e)=>{settlePaint.Stop();PaintWorkspace();};
  Disposed+=(s,e)=>settlePaint.Dispose();
 }
 bool CanPaintWorkspace(){
  return !Disposing&&!IsDisposed&&IsHandleCreated&&Visible&&WindowState!=FormWindowState.Minimized;
 }
 void QueueRestorePaint(){
  if(paintQueued||!CanPaintWorkspace())return;
  paintQueued=true;
  BeginInvoke(new Action(()=>{
   paintQueued=false;
   if(!CanPaintWorkspace())return;
   settlePaint.Stop();settlePaint.Start();
   PaintWorkspace();
  }));
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern bool RedrawWindow(IntPtr hwnd,IntPtr rect,IntPtr region,uint flags);
 void InvalidateVisible(Control parent){
  parent.Invalidate();
  foreach(Control c in parent.Controls)if(c.Visible&&c.IsHandleCreated)InvalidateVisible(c);
 }
 void PaintWorkspace(){
  if(!CanPaintWorkspace())return;
  InvalidateVisible(this);
  const uint allChildren=0x80,updateNow=0x100;
  if(Environment.OSVersion.Platform==PlatformID.Win32NT&&Type.GetType("Mono.Runtime")==null){
   if(RedrawWindow(Handle,IntPtr.Zero,IntPtr.Zero,allChildren|updateNow))return;
  }
  Update();
 }
 bool navBusy;
 void SetupRail(){
  SetupHome();
  Btn("Home",0,0,80,OpenHome);
  Btn("Insights",0,0,80,()=>Insights(0));
  var controls=Controls.OfType<Button>().ToArray();
  nav12=new[]{"Home","Planner","Trade Assistant","Trade Builder","Item Search","Market","Tools","Insights","Reports","Discord","Webhooks","Themes"}.Select(n=>controls.First(b=>b.Text==n)).ToArray();
  credits=controls.First(b=>b.Text=="Credits");
  groups=new[]{"OVERVIEW","TRADING","MARKET","OTHER"}.Select(n=>Txt(n,13,0,155,24,9,muted,true)).ToArray();
  title12=Txt("",215,5,440,48,20,ink,true);
  accountTitle=Txt("",58,0,130,44,9,ink,true);accountTitle.Cursor=Cursors.Hand;accountTitle.Click+=(s,e)=>OpenCenter();
  accountPic=Put(new PictureBox{SizeMode=PictureBoxSizeMode.Zoom},10,0,42,42);
  globalFind=Put(new TextBox{Font=new Font("Segoe UI",11),BorderStyle=BorderStyle.FixedSingle,AccessibleName="Search limiteds and press Enter"},0,15,217,28);
  globalFind.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Switch(true);search.Text=globalFind.Text;FilterResults();globalFind.Clear();}};
  shortcuts=Btn("Search",0,0,72,()=>{Switch(true);if(globalFind.Text!=""){search.Text=globalFind.Text;globalFind.Clear();}search.Focus();});
  bell=Btn("Alerts",0,0,92,()=>Insights(5));
  sideLinks=new[]{Btn("Portfolio",0,0,80,()=>OpenTools(4)),Btn("Trade Viewer",0,0,80,()=>Center13(1)),Btn("Simulator",0,0,80,()=>OpenTools(5)),Btn("Heatmap",0,0,80,()=>OpenTools(3)),Btn("Watchlist",0,0,80,()=>{marketQuery.Clear();marketView.SelectedIndex=1;OpenMarket();})};
  string glyphs="\uE80F\uE8B7\uE8AB\uE710\uE721\uE9D2\uE713\uE946\uE9F9\uE8BD\uE715\uE790";
  glyphs+="\uE9D2\uE81C\uE768\uE80A\uE734";
  var all=nav12.Concat(sideLinks).ToArray();
  for(int i=0;i<all.Length;i++){
   var b=all[i];b.AccessibleName=b.Text;b.FlatAppearance.BorderSize=0;
   b.Tag=glyphs[i].ToString();
   b.Paint+=(s,e)=>{if(b.Padding.Left>0)using(var f=new Font("Segoe MDL2 Assets",11))TextRenderer.DrawText(e.Graphics,(string)b.Tag,f,new Rectangle(6,0,26,b.Height),b.ForeColor,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);};
  }
  KeyDown+=(s,e)=>{if(e.Control&&e.Shift&&e.KeyCode==Keys.P){e.SuppressKeyPress=true;Privacy13();}};
  KeyPreview=true;KeyDown+=(s,e)=>{if(e.Control&&e.KeyCode==Keys.K){e.SuppressKeyPress=true;if(globalFind.Visible){globalFind.Focus();globalFind.SelectAll();}else{Switch(true);search.Focus();search.SelectAll();}}};
  PreparePages();
  Resize+=(s,e)=>ArrangeRail();SetupRestorePaint();
  var screen=Screen.PrimaryScreen.WorkingArea;
  if(screen.Width>=1320)ClientSize=new Size(Math.Min(1450,screen.Width-20),Math.Max(670,Math.Min(840,screen.Height-44)));
  ArrangeRail();Shown+=(s,e)=>{if(!sample)OpenHome();};
 }
 void ArrangeRail(){LayoutWorkspace(ClientSize.Width,ClientSize.Height);}
 void LayoutWorkspace(int w,int h){
  if(nav12==null||navBusy||WindowState==FormWindowState.Minimized)return;navBusy=true;
  try{
   int offset=w>=1304?Math.Min(194,w-1130):0;
   bool side=offset>0;
   foreach(var page in new[]{home,insight,planner,catalog,assistant,marketPage,toolsPage,hooks,discordView,themePage,studio,reports12})
    page.SetBounds(offset,60,w-offset,h-60);
   FitPages();
   accountPic.Visible=accountTitle.Visible=title12.Visible=globalFind.Visible=shortcuts.Visible=side;
   accountPic.SetBounds(10,h-54,42,42);accountTitle.SetBounds(58,h-55,offset>0?offset-63:110,44);
   title12.SetBounds(offset+14,4,w-offset-611,50);
   globalFind.SetBounds(w-545,16,217,29);shortcuts.SetBounds(w-323,12,72,36);
   foreach(var g in groups)g.Visible=side;
   int y=61,x=3,step=Math.Min(43,(h-225)/17),j=0;
   int[] widths={49,60,103,94,81,55,46,63,61,61,74,59};
   foreach(var link in sideLinks)link.Visible=side;
   var all=nav12.Concat(sideLinks).ToArray();var order=side?new[]{0,12,1,2,3,13,14,4,5,15,16,6,7,8,9,10,11}:Enumerable.Range(0,nav12.Length).ToArray();
   foreach(int i in order){
    var b=all[i];
    b.TextAlign=side?ContentAlignment.MiddleLeft:ContentAlignment.MiddleCenter;
    b.Padding=side?new Padding(32,0,0,0):Padding.Empty;
    if(side){
     if(i==0||i==1||i==4||i==6){groups[j++].SetBounds(14,y,144,25);y+=26;}
     b.SetBounds(8,y,offset-16,step-2);y+=step;
    }else{b.SetBounds(x,12,widths[i],36);x+=widths[i]+2;}
   }
   refresh.SetBounds(w-147,12,70,36);credits.SetBounds(w-73,12,68,36);bell.SetBounds(w-246,12,94,36);
   var mark=Controls.OfType<PictureBox>().First(b=>b.AccessibleName=="TradeLens");mark.SizeMode=PictureBoxSizeMode.Zoom;mark.Width=Math.Max(124,offset-50);mark.Left=43;mark.Visible=side;
   var logo=Controls.OfType<PictureBox>().First(b=>b.AccessibleName=="TradeLens logo");logo.Left=6;logo.Visible=side;
   ColorRail();
  }finally{navBusy=false;}
 }
 void ColorRail(){
  if(nav12==null)return;
  var p=themes[0];foreach(var g in groups)g.ForeColor=p[4];
  title12.ForeColor=accountTitle.ForeColor=globalFind.ForeColor=p[3];globalFind.BackColor=p[10];
  title12.Text=activeTab=="Home"?(currentUser==""?"Your dashboard":"Welcome back, "+currentUser):"TradeLens   /   "+activeTab;
  accountTitle.Text=currentUser==""?"Accounts\nAdd a player":currentUser+"\n"+Num(Holdings.Sum(x=>x.Price))+" est.";
  accountPic.Image=profile==null?null:profile.ReportAvatar;
  bell.Text="Alerts"+(extra.unread>0?" ("+extra.unread+")":"");
  var selected=activeTab;
  if(sideLinks[0].Visible){if(activeTab=="Tools"&&toolIndex>=3&&toolIndex<=5)selected=new[]{"Heatmap","Portfolio","Simulator"}[toolIndex-3];if(activeTab=="Market"&&marketView.SelectedIndex==1)selected="Watchlist";}
  foreach(var b in nav12.Concat(sideLinks)){bool on=b.Text==selected;b.BackColor=p[on?5:0];b.ForeColor=p[on?13:3];}
 }
}