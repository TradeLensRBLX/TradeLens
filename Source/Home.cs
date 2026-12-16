using System;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;

class Canvas12:Panel { public Canvas12(){DoubleBuffered=true;ResizeRedraw=true;} }
partial class ProfileView {
 internal Reading[] History12 {get{return data.ToArray();}}
 internal Action refreshed;
}
partial class TradeLens {
 Canvas12 home;
 Panel insight;
 Plot timeline;
 Label hover12;
 Button[] spans;
 Button reviewHome,moreHome,summaryHome,accountsHome;
 int window12=1,releasePage;
 Item[] recent=new Item[0];
 static Item[] LatestLimiteds(IEnumerable<Item> items,long now){
  return items.Where(x=>x.limitedSince>=1136073600L&&x.limitedSince<=now)
   .OrderByDescending(x=>x.limitedSince).ThenBy(x=>x.name,StringComparer.OrdinalIgnoreCase).Take(30).ToArray();
 }
 void ShowRelease(Item item){
  Switch(true);search.Text=item.id;FilterResults();
 }
 Item[] movers=new Item[0],outgoing=new Item[0],incoming=new Item[0];
 List<Tuple<Rectangle,Action>> hot=new List<Tuple<Rectangle,Action>>();
 void SetupHome(){
  home=new Canvas12{Visible=false};Controls.Add(home);
  insight=new Panel{Visible=false};Controls.Add(insight);
  timeline=Place(home,new Plot{itemMode=true,zoomY=true},0,0,400,200);
  hover12=Caption(home,"",0,0,500,22,9,muted);
  timeline.readout=hover12;
  spans=new[]{"1W","1M","3M","1Y","All"}.Select((v,i)=>Act(home,v,0,0,44,29,()=>{window12=i;Timeline();})).ToArray();
  communityHome=Act(home,"Discord community",0,0,192,32,OpenDiscord);
  home.VisibleChanged+=(s,e)=>RefreshCommunity();
  summaryHome=Act(home,"Daily briefing",0,0,134,32,()=>Insights(0));
  accountsHome=Act(home,"Accounts",0,0,108,32,OpenCenter);
  moreHome=Act(home,"View all",0,0,94,30,()=>Switch(false));
  reviewHome=Act(home,"Review trade",0,0,185,42,()=>{
   if(incoming.Length==0){Switch(false);user.Focus();return;}
   if(halves.Any(h=>h.Filled.Length>0||h.Cash>0||h.usd.Value>0)&&MessageBox.Show(this,"Replace the current Assistant draft?","Review recommendation",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
   RecallOffer(new Draft12(outgoing,incoming,0,0,"Planner").ToOffer());OpenAssistant();
  });
  home.Resize+=(s,e)=>FitHome();home.Paint+=(s,e)=>PaintHome(e.Graphics);
  home.MouseMove+=(s,e)=>home.Cursor=hot.Any(a=>a.Item1.Contains(e.Location))?Cursors.Hand:Cursors.Default;
  home.MouseClick+=(s,e)=>{var t=hot.FirstOrDefault(a=>a.Item1.Contains(e.Location));if(t!=null)t.Item2();};
 }
 void FitHome(){
  int w=home.Width,h=home.Height,c=w*66/100;
  if(w<600||h<400)return;
  timeline.SetBounds(22,174,c-34,h-401);
  hover12.SetBounds(32,h-226,c-49,23);
  for(int i=0;i<5;i++)spans[i].SetBounds(c-264+i*48,128,46,30);
  communityHome.SetBounds(w-464,h-42,192,32);
  summaryHome.SetBounds(w-263,h-42,134,32);accountsHome.SetBounds(w-120,h-42,108,32);
  moreHome.SetBounds(w-120,h-178,92,29);reviewHome.SetBounds(w-226,h-115,198,45);
 }
 void Timeline(){
  if(profile==null||timeline==null)return;
  var p=themes[1];var history=profile.History12;
  int days=new[]{7,30,90,365,0}[window12];
  timeline.BackColor=p[17];timeline.axis=p[4];timeline.grid=p[11];timeline.lines=new[]{p[14],p[15],p[16]};
  timeline.Set(history.Where(t=>days==0||t.time>=Reading.Now-days*86400L).ToArray());
  hover12.BackColor=p[1];hover12.ForeColor=p[4];
  for(int i=0;i<5;i++){spans[i].BackColor=p[i==window12?5:2];spans[i].ForeColor=p[i==window12?13:3];}
  ColorRail();home.Invalidate();
 }
 void OpenHome(){
  PresenceTab("Home");assistant.Visible=planner.Visible=catalog.Visible=false;
  RefreshHome();
 }
 void RefreshHome(){
  if(home==null||IsDisposed||activeTab!="Home")return;
  if(frames.Count==0)LoadFrames();
  var p=themes[1];home.BackColor=p[0];FitHome();
  foreach(var b in new[]{communityHome,accountsHome,summaryHome,moreHome,reviewHome}){b.BackColor=p[b==reviewHome?5:2];b.ForeColor=p[b==reviewHome?13:5];}
  var latest=LatestLimiteds(sample?db.Values.AsEnumerable():db.Values.Concat(unpriced.Values),Reading.Now);
  if(!latest.SequenceEqual(recent))releasePage=0;
  recent=latest;
  movers=db.Values.Where(x=>Math.Abs(Movement(x)??0)>0).OrderByDescending(x=>Math.Abs(Movement(x).Value)).Take(4).ToArray();
  outgoing=give.Rows.Cast<DataGridViewRow>().Select(r=>r.Tag as Item).Where(x=>x!=null).ToArray();
  incoming=targets.Rows.Cast<DataGridViewRow>().Skip(1).TakeWhile(r=>r.Tag is Item).Select(r=>(Item)r.Tag).ToArray();
  reviewHome.Text=incoming.Length>0?"Review trade":Holdings.Count==0?"Load inventory":"Open Planner";
  Timeline();
 }
 void GoMarket(Item x){marketQuery.Clear();marketView.SelectedIndex=0;marketPick=x==null?null:x.id;OpenMarket();if(x!=null)marketRows.SelectedItem=x;}
 IEnumerable<string> HomeIds(){return recent.Skip(3*releasePage).Take(3).Concat(movers).Concat(outgoing).Concat(incoming).Select(x=>x.id);}
 static long Milestone(long total){long step=1000;while(step<=total&&step<1000000000000000L){if(total<step*2)return step*2;if(total<step*5)return step*5;step*=10;}return step;}
 void PaintHome(Graphics g){
  int w=home.Width,h=home.Height,c=w*66/100;
  if(w<600||h<400)return;
  var p=themes[1];hot.Clear();
  Action<Rectangle,Action> link=(rect,fn)=>hot.Add(Tuple.Create(rect,fn));
  Action<int,int,int,int,int> fill=(x,y,b,d,k)=>{using(var brush=new SolidBrush(p[k]))g.FillRectangle(brush,x,y,b,d);};
  Action<string,int,int,int,int,int,int> text=(str,x,y,b,d,pt,k)=>{
   using(var font=new Font("Segoe UI",pt,pt>=11?FontStyle.Bold:FontStyle.Regular))
   TextRenderer.DrawText(g,str,font,new Rectangle(x,y,b,d),p[k],TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix);
  };
  Action<Item,int,int,int> thumb=(item,x,y,s)=>{
   fill(x,y,s,s,2);var img=sample?Thumbs.Sample(item.id):Thumbs.Get(item.id);
   g.DrawImage(img,x+2,y+2,s-4,s-4);link(new Rectangle(x,y,s,s),()=>GoMarket(item));
  };
  long total=Holdings.Sum(x=>x.Price),rapTotal=Holdings.Sum(x=>Math.Max(0,x.rap));
  Item dream;db.TryGetValue(goalId??"",out dream);long goal=dream!=null?dream.Price:Milestone(total);
  int pct=(int)Math.Min(100,100d*total/Math.Max(goal,1)),cw=(w-12)/4;
  string[] labels={Holdings.Any(x=>x.value<=0)?"EST. VALUE":"TOTAL VALUE","TOTAL RAP","COLLECTIBLES",dream==null?"NEXT MILESTONE":dream.name};
  string[] nums={Num(total),Num(rapTotal)+(Holdings.Any(x=>x.rap<0)?"*":""),Num(Holdings.Count),Num(goal)};
  for(int i=0;i<4;i++){
   int x=12+cw*i;fill(x,4,cw-10,100,1);
   using(var f=new Font("Segoe MDL2 Assets",21))TextRenderer.DrawText(g,new[]{"\uE81E","\uE9D2","\uE7B8","\uE7C1"}[i],f,new Point(x+12,31),p[5]);
   text(labels[i],x+60,12,cw-(i==3?126:78),24,10,4);
   text(nums[i],x+58,35,cw-74,39,nums[i].Length>9?15:20,3);
   if(i==3){fill(x+60,81,cw-96,6,11);fill(x+60,81,(cw-96)*pct/100,6,5);text(pct+"%",x+cw-63,12,51,24,10,5);}
   else if(i==2)text(Unlocked().Count()+" unlocked",x+60,73,cw-77,23,9,4);
   else{
    double? change12=null;
    if(frames.Count>=2&&Holdings.Count>0){
     var prev=frames[frames.Count-2];
     var values=Holdings.Select(a=>i==0&&prev.Get(a.id,0)>0?prev.Get(a.id,0):prev.Get(a.id,1)).ToArray();
     if(frames.Last().time==marketStamp&&values.All(v=>v>0)&&(i==0||Holdings.All(a=>a.rap>0)))change12=PriceChange(values.Sum(),i==0?total:rapTotal);
    }
    text(change12.HasValue?Pct(change12)+" vs last snapshot":"Planner total",x+60,73,cw-75,23,9,change12.GetValueOrDefault()==0?4:change12<0?7:6);
   }
   int route=i;link(new Rectangle(x,4,cw-10,100),()=>{if(route==3)Insights(2);else if(route==2)Switch(false);else OpenTools(4);});
  }
  fill(12,116,c-12,h-314,1);
  text("Portfolio history",26,122,280,35,16,3);
  text("\u25A0  Value",28,154,91,20,10,14);text("\u25A0  RAP",121,154,90,20,10,15);
  int right=c+12,rw=w-c-24,area=h-314;
  int rh=recent.Length==0?73:Math.Min(233,Math.Max(154,area/2));
  fill(right,116,rw,rh,1);
  text("New limiteds",right+10,118,rw-118,33,13,3);
  if(recent.Length==0)text(busy?"Loading catalog...":"Dates unavailable. Refresh prices.",right+10,150,rw-18,30,9,4);
  else{
   int pages=(recent.Length+2)/3;
   if(pages>1){
    text((releasePage+1)+" / "+pages,w-91,119,48,30,9,4);
    for(int j=0;j<2;j++){
     int x=w-(j==0?121:42),next=releasePage+(j==0?-1:1);
     bool valid=next>=0&&next<pages;
     fill(x,121,25,26,2);text(j==0?"<":">",x+3,120,22,27,11,valid?5:4);
     if(valid)link(new Rectangle(x,121,25,26),()=>{releasePage=next;home.Invalidate();});
    }
   }
   int line=(rh-37)/3;
   for(int i=0;i<3&&releasePage*3+i<recent.Length;i++){
    var item=recent[releasePage*3+i];int y=151+line*i,size=Math.Min(57,line-3),left=right+17+size;
    var img=sample?Thumbs.Sample(item.id):Thumbs.Get(item.id);
    fill(right+9,y,size,size,2);g.DrawImage(img,right+10,y+1,size-2,size-2);
    string date=DateTimeOffset.FromUnixTimeSeconds(item.limitedSince).ToLocalTime().ToString("MMM d",System.Globalization.CultureInfo.InvariantCulture);
    int half=line/2;
    text(item.name,left,y,w-left-78,half,10,3);
    text(date,w-74,y,59,half,9,5);
    text("Value  "+Market.Number(item.value)+"    RAP  "+Market.Number(item.rap),left,y+half,w-left-15,half,9,4);
    link(new Rectangle(right,y,rw,line),()=>ShowRelease(item));
   }
  }
  int top=116+rh+8,space=h-198-top-36;
  fill(right,top,rw,space+36,1);
  text("Top movers",right+10,top,rw-105,34,13,3);
  text(metric.SelectedIndex==0?"RAP  \u21C4":"Value  \u21C4",w-103,top,84,34,11,5);
  link(new Rectangle(w-113,top,93,34),()=>{metric.SelectedIndex=1-metric.SelectedIndex;RefreshHome();});
  int countRows=Math.Max(1,Math.Min(4,space/34)),row=space/countRows;
  for(int i=0;i<Math.Min(countRows,movers.Length);i++){
   var a=movers[i];var move=Movement(a);int y=top+35+i*row,s=Math.Min(row-6,68);
   thumb(a,right+9,y+(row-s)/2,s);
   text(a.name,right+17+s,y,rw-113-s,row,10,3);text(Pct(move),w-104,y,89,row,10,move>0?6:7);
   link(new Rectangle(right,y,rw,row),()=>GoMarket(a));
   if(i!=countRows-1)fill(right+10,y+row-1,rw-20,1,11);
  }
  if(movers.Length==0)text("No price moves recorded yet.",right+10,top+36,rw-18,30,10,4);
  fill(12,h-186,w-24,134,1);
  text("Recommended trades",26,h-183,392,37,16,3);
  if(incoming.Length>0){
   int x=28;foreach(var a in outgoing){thumb(a,x,h-137,70);x+=79;}
   text("\u2192",x,h-137,54,70,23,4);x+=60;
   foreach(var a in incoming){thumb(a,x,h-137,70);x+=79;}
   long cost=outgoing.Sum(a=>a.Price),net=incoming.Sum(a=>a.Price);
   text(incoming.Length==1?incoming[0].name:incoming.Length+" items  /  "+Num(net),x+12,h-139,w-x-256,35,13,3);
   text(Evaluation.Signed(net-cost)+"   "+Pct(PriceChange(cost,net)),x+12,h-101,w-x-256,28,12,net>=cost?6:7);
  }else{
   text(Holdings.Count==0?"Start with your Roblox inventory":"No matching recommendation",27,h-139,w-284,35,14,3);
   text(Holdings.Count==0?"Load a public username in Planner or add individual items from Item Search.":"Check your outgoing items and price gap in Planner.",28,h-103,w-280,28,10,4);
  }
  text((sample?"Sample data":busy?"Updating...":db.Count==0?"Prices unavailable. Refresh or use Item Search.":info.Replace("\n"," "))+"    /    "+(currentUser==""?"Planner":currentUser)+"    /    Ctrl + K to search",12,h-44,w-490,35,9,4);
 }
}