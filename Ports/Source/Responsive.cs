using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.CompilerServices;
using System.Linq;

partial class TradeLens {
 // Keep the original coordinates. Repeated resizing must never accumulate rounding errors.
 sealed class Blueprint {public Rectangle rect;}
 readonly ConditionalWeakTable<Control,Blueprint> blueprints=new ConditionalWeakTable<Control,Blueprint>();
 Rectangle BaseRect(Control c){
  return blueprints.GetValue(c,x=>new Blueprint{rect=x.Bounds}).rect;
 }
 void RememberLayout(Control parent){
  foreach(Control c in parent.Controls){
   if(c is ProfileView)continue;
   BaseRect(c);c.Anchor=fixedPos;
   if(c is Panel||c is Button)RememberLayout(c);
  }
 }
 void PreparePages(){
  foreach(var page in new[]{assistant,planner,catalog,studio,reports12,toolsPage,discordView,hooks,themePage,insight}){
   page.Anchor=fixedPos;RememberLayout(page);
  }
 }
 // Reflow forms with their original grid. Inputs keep their native line height.
 void FitGrid(Control parent,int designWidth,int designHeight){
  if(parent==null||parent.IsDisposed)return;
  double sx=parent.Width/(double)designWidth,sy=parent.Height/(double)designHeight;
  parent.SuspendLayout();
  try{
   foreach(Control c in parent.Controls){
    var b=BaseRect(c);if(b.Width==0||b.Height==0)continue;
    int l=(int)Math.Round(b.Left*sx),r=(int)Math.Round(b.Right*sx);
    int t=(int)Math.Round(b.Top*sy),bottom=(int)Math.Round(b.Bottom*sy);
    int h=Math.Max(1,bottom-t);
    if(c is ComboBox||c is NumericUpDown||(c is TextBox&&!((TextBox)c).Multiline)){
     t+=Math.Max(0,(h-b.Height)/2);h=b.Height;
    }else if(c is Button&&c.Controls.Count==0&&h>b.Height+14){t+=(h-b.Height-14)/2;h=b.Height+14;}
    c.SetBounds(l,t,Math.Max(1,r-l),h);
    if(c is Panel||c is Button&&c.Controls.Count>0)FitGrid(c,b.Width,b.Height);
   }
  }finally{parent.ResumeLayout(false);}
 }
 Button swapSides;
 void FitAssistant(){
  int w=assistant.Width,h=assistant.Height;
  if(w<1130||h<610)return;
  int cardW=(w-94)/2, lift=Math.Min(134,(h-660)*35/100),topH=343+lift;
  int y=364+lift,tall=h-y-15;
  assistant.SuspendLayout();
  try{
   for(int k=0;k<2;k++){
    var a=halves[k];var card=a.title.Parent;
    card.SetBounds(k==0?22:w-22-cardW,10,cardW,topH);
    card.SuspendLayout();
    int extra=cardW-518;
    foreach(Control c in card.Controls){
     var b=BaseRect(c);
     if(b.Y<50){
      c.SetBounds(b.X+(c==a.title?0:extra),b.Y,b.Width+(c==a.title?extra:0),b.Height);
     }else if(b.Y>=200){
      int x=b.X,width=b.Width;
      if(c==a.robux)width+=extra/2;
      else if(c==a.usd){x+=extra/2;width+=extra-extra/2;}
      else if(b.Y<234&&b.X==268)x+=extra/2;
      else if(c==a.net||c==a.estimate||c==a.totals)width+=extra;
      c.SetBounds(x,b.Y+lift,width,b.Height);
     }
    }
    for(int i=0;i<4;i++){
     int stride=cardW-22;
     a.cells[i].SetBounds(15+i*stride/4,53,(i+1)*stride/4-i*stride/4-8,137+lift);
    }
    card.ResumeLayout(false);
   }
   swapSides.Location=new Point((w-swapSides.Width)/2,10+(topH-swapSides.Height)/2);
   int inventoryWidth=430+(w-1130)*2/5;
   var inv=personalItems.Parent;var box=reasons.Parent;
   inv.SetBounds(22,y,inventoryWidth,tall);
   box.SetBounds(inv.Right+13,y,w-inv.Right-35,tall);
   foreach(Control c in inv.Controls){
    var b=BaseRect(c);int dx=inventoryWidth-430;
    c.SetBounds(b.Left+(b.Left>250?dx:0),b.Top,b.Width+(b.Left<250&&b.Width>190?dx:0),b.Height+(c==personalItems?tall-281:0));
   }
   foreach(Control c in box.Controls){
    var b=BaseRect(c);int dx=box.Width-643;
    bool right=b.Y<45&&b.X>=394||b.Y==241&&b.X>=363;
    c.SetBounds(b.X+(right?dx:0),b.Y+(b.Y>=199?tall-281:0),b.Width+(c==difference||c==reasons||c==journalStatus||c==targetPrice?dx:0),b.Height+(c==reasons?tall-281:0));
   }
   FitPicker();
  }finally{assistant.ResumeLayout(false);}
 }
 void FitPicker(){
  var card=halves[side].title.Parent;
  picker.SetBounds(card.Left,card.Top+44,card.Width,card.Height-44);
  foreach(Control c in picker.Controls){
   var b=BaseRect(c);
   c.SetBounds(b.X+(c is Button?picker.Width-518:0),b.Y,b.Width+(c is Button?0:picker.Width-518),c==pickerList?picker.Height-94:b.Height);
  }
 }
 void FitTradingLists(Panel page){
  int dx=page.Width-1130,dy=page.Height-660;
  int split=page==planner?dx*2/5:dx/2;
  int start=page==planner?465:584;
  foreach(Control c in page.Controls){
   if(c is ProfileView){c.Width=page.Width-44;continue;}
   var b=BaseRect(c);int x=b.X,width=b.Width;
   if(b.X>=start){x+=split+(b.X-start)*(dx-split)/(1108-start);width+=(b.Right-start)*(dx-split)/(1108-start)-(b.X-start)*(dx-split)/(1108-start);}
   else{int span=page==planner?416:530;x+=(b.X-22)*split/span;width+=(b.Right-22)*split/span-(b.X-22)*split/span;}
   bool stretch=c==bag||c==targets||c==results||c==ownerTable;
   c.SetBounds(x,b.Y+(b.Y>=580?dy:0),width,b.Height+(stretch?dy:0));
  }
 }
 void FitPages(){
  FitAssistant();FitTradingLists(planner);FitTradingLists(catalog);
  foreach(var p in new[]{studio,toolsPage,reports12,insight,themePage,hooks,discordView})FitGrid(p,1130,p==toolsPage?660:Math.Min(660,Math.Max(610,p.Height)));
 }
}