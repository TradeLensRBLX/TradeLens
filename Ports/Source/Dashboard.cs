using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

class PriceFrame {
 public long time;
 public Dictionary<string,long[]> prices=new Dictionary<string,long[]>();
 public long Get(string id,int k){long[] a;return prices.TryGetValue(id,out a)&&a!=null&&k<a.Length?a[k]:-1;}
 public static PriceFrame From(Dictionary<string,Item> items,long stamp){
  return new PriceFrame{time=stamp,prices=items.ToDictionary(x=>x.Key,x=>new[]{x.Value.value,x.Value.rap,(long)x.Value.d})};
 }
}
partial class TradeLens {
 Panel marketPage;ListBox marketRows;TextBox marketQuery;ComboBox marketView,metric;
 Label metricCaption,marketNote,portfolioLabel,goalLabel,selectionLabel,scoreLabel,chartText,whatText,marketCount,marketEmpty;
 Button star,goalButton,inspect,searchStar;
 NumericUpDown change;Plot itemPlot;
 HashSet<string> stars=new HashSet<string>();
 string goalId,marketPick;
 List<PriceFrame> frames=new List<PriceFrame>();
 bool updatingMarket,historyError;
 long marketStamp;
 const int MarketTheme=7;
 Item Picked{get{return marketRows.SelectedItem as Item;}}

 static double? PriceChange(long previous,long now){return previous<=0||now<=0?(double?)null:100.0*(now-previous)/previous;}
 static string Pct(double? v){return v.HasValue?v.Value.ToString("+0.00;-0.00;0.00")+"%":"—";}
 string frameDir{get{return Path.Combine(folder,"prices-v1");}}
 void RecordPrices(Dictionary<string,Item> prices,long stamp){
  if(prices.Count==0||stamp<=0)return;
  try{
   Directory.CreateDirectory(frameDir);
   string path=Path.Combine(frameDir,stamp+".json");
   if(File.Exists(path))return;
   File.WriteAllText(path+".tmp",Market.Json().Serialize(PriceFrame.From(prices,stamp)));
   File.Move(path+".tmp",path);
   var files=Directory.GetFiles(frameDir,"*.json").OrderByDescending(x=>x).ToList();
   var hours=new HashSet<long>();
   int kept=0;
   for(int i=0;i<files.Count;i++){
    long t;if(!long.TryParse(Path.GetFileNameWithoutExtension(files[i]),out t))continue;
    long age=stamp-t;long bucket=age<172800?t/3600:age<2678400?-1-t/86400:age<31536000?-1000000-t/604800:-2000000-t/2592000;
    if(i<2||(kept<150&&hours.Add(bucket)))kept++;else File.Delete(files[i]);
   }
  }catch{historyError=true;}
 }
 long loaded17=-1;
 int historyVersion17;
 static PriceFrame Frame17(string path){
  try{
   long t;if(!long.TryParse(Path.GetFileNameWithoutExtension(path),out t))return null;
   var f=Market.Json().Deserialize<PriceFrame>(File.ReadAllText(path));
   return f!=null&&f.time==t&&f.prices!=null?f:null;
  }catch{return null;}
 }
 async void LoadFrames(){
  if(sample||marketStamp<=0)return;
  if(loaded17==marketStamp&&frames.Count>0)return;
  int version=++historyVersion17;loaded17=marketStamp;
  var cached=frames.GroupBy(x=>x.time).ToDictionary(g=>g.Key,g=>g.Last());frames.Clear();
  if(!Directory.Exists(frameDir))return;
  try{
   var files=Directory.GetFiles(frameDir,"*.json").Where(path=>{long t;return long.TryParse(Path.GetFileNameWithoutExtension(path),out t)&&t<=marketStamp;}).OrderByDescending(x=>x).Take(150).ToArray();
   Func<string,PriceFrame> read=path=>{PriceFrame f;return cached.TryGetValue(long.Parse(Path.GetFileNameWithoutExtension(path)),out f)?f:Frame17(path);};
   int i=0;
   while(i<files.Length&&frames.Count<2){var f=read(files[i++]);if(f!=null)frames.Insert(0,f);else historyError=true;}
   if(i==files.Length)return;
   var older=await System.Threading.Tasks.Task.Run(()=>files.Skip(i).Reverse().Select(read).ToArray());
   if(IsDisposed||sample||version!=historyVersion17)return;
   if(older.Any(f=>f==null))historyError=true;
   frames.InsertRange(0,older.Where(f=>f!=null));
   if(marketPage.Visible)RefreshMarket();
   if(toolsPage.Visible&&toolIndex==11)SelectTool(toolIndex);
   if(home.Visible)RefreshHome();
  }catch{historyError=true;}
 }
 void CatalogStamp(long t){
  marketStamp=t;historyVersion17++;loaded17=-1;
  if(t>0){RecordPrices(real,t);LoadFrames();}else frames.Clear();
 }
 void OpenMarket(){
  PresenceTab("Market");planner.Visible=catalog.Visible=assistant.Visible=false;marketPage.Visible=true;
  if(frames.Count==0)LoadFrames();
  RefreshMarket();
 }
 void ToggleStar(Item x){
  if(x==null)return;
  if(!stars.Remove(x.id))stars.Add(x.id);
  UpdateStar();if(marketPage.Visible)RefreshMarket();SaveInputs();
 }
 void UpdateStar(){
  if(searchStar==null)return;
  searchStar.Enabled=chosen!=null&&chosen.Price>0;
  searchStar.Text=chosen!=null&&stars.Contains(chosen.id)?"Unwatch":"Watch";
 }
 ComboBox MarketDrop(string[] names,int x,int w){
  var c=Place(marketPage,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",11)},x,142,w,32);
  c.Items.AddRange(names);c.SelectedIndex=0;c.SelectedIndexChanged+=(s,e)=>RefreshMarket();return c;
 }
 Canvas12 summary14,hero14,lower14;
 Button[] quick14,ranges14,actions14,tabs14;
 Button add14,compare14,guide14,refresh14;
 Panel chart14;
 Label chartTitle14,v14,r14;
 int range14=2,tab14,serial14;
 string pinned14="",status14="",listingKey14="";
 OwnersPage sellers14;
 long listingTime14;
 PriceFrame base14;
 double?[] stats14=new double?[4];
 List<double[]> sparks14=new List<double[]>();
 void SetupMarket(){
  marketPage=new Canvas12{Bounds=planner.Bounds,BackColor=bg,Visible=false};
  Controls.Add(marketPage);marketPage.SendToBack();
  summary14=Place(marketPage,new Canvas12(),0,0,10,10);
  summary14.Paint+=(s,e)=>SummaryPaint14(e.Graphics);
  marketNote=Caption(marketPage,"",0,0,1,1,9,muted);
  marketView=MarketDrop(new[]{"All items","Watchlist","Gainers","Losers","Top scores","Projected","Hyped","My portfolio","New limiteds"},0,140);
  metric=MarketDrop(new[]{"RAP","Value"},0,85);
  marketQuery=Place(marketPage,new TextBox{BackColor=tile,ForeColor=ink,Font=new Font("Segoe UI",11),BorderStyle=BorderStyle.FixedSingle},0,0,100,30);
  quick14=new[]{"All items","Watchlist"}.Select((name,i)=>Act(marketPage,name,0,0,1,1,()=>{marketQuery.Clear();marketView.SelectedIndex=i;})).ToArray();
  marketQuery.AccessibleName="Filter market by name, acronym or ID";
  marketQuery.TextChanged+=(s,e)=>RefreshMarket();
  marketCount=Caption(marketPage,"",0,0,1,1,9,muted,true);
  metricCaption=Caption(marketPage,"",0,0,1,1,9,muted,true);metricCaption.TextAlign=ContentAlignment.MiddleRight;
  marketRows=Place(marketPage,new ListBox{BorderStyle=BorderStyle.None,BackColor=panel,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=60,IntegralHeight=false},0,0,10,10);
  marketRows.DrawItem+=DrawMarket;
  marketRows.SelectedIndexChanged+=(s,e)=>{if(!updatingMarket)MarketDetails();};
  marketRows.DoubleClick+=(s,e)=>InspectMarket();
  marketEmpty=Caption(marketPage,"",0,0,10,10,10,muted);marketEmpty.BringToFront();
  hero14=Place(marketPage,new Canvas12{BackColor=panel},0,0,660,160);
  hero14.Paint+=(s,e)=>HeroPaint14(e.Graphics);
  selectionLabel=Caption(hero14,"",0,0,1,1,15,ink,true);
  scoreLabel=Caption(hero14,"",0,0,1,1,9,muted,true);
  star=Act(hero14,"Watch",0,0,1,1,()=>ToggleStar(Picked));
  goalButton=Act(hero14,"Set as goal",0,0,1,1,()=>{if(Picked!=null){goalId=goalId==Picked.id?null:Picked.id;MarketDetails();SaveInputs();}});
  inspect=Act(hero14,"View item",0,0,1,1,InspectMarket);
  marketRolimons=Act(hero14,"Rolimon's",0,0,1,1,()=>OpenListing(Picked,false));
  marketRoblox=Act(hero14,"Roblox",0,0,1,1,()=>OpenListing(Picked,true));
  SetListingButtons(marketRolimons,marketRoblox,null);
  add14=Act(hero14,"Add to inventory",0,0,1,1,()=>{var x=Picked;if(x==null||busy||x.Price<=0){marketCount.Text="Select a priced item after refresh.";return;}AddPlannerCopy(x);marketCount.Text="Added to Planner   /   "+Holdings.Count(i=>i.id==x.id)+" copies of "+x.name;});
  compare14=Act(hero14,"Compare",0,0,1,1,()=>{pinned14=Picked.id;Select14(2);});
  actions14=new[]{add14,compare14,goalButton,inspect,marketRolimons,marketRoblox};
  chart14=Place(marketPage,new Canvas12{BackColor=panel},0,0,660,200);
  chartTitle14=Caption(chart14,"Price history",10,3,148,32,13,ink,true);
  v14=Caption(chart14,"■ Value",161,4,70,30,9,mint,true);
  r14=Caption(chart14,"■ RAP",234,4,65,30,9,mint,true);
  chartText=Caption(chart14,"",10,35,500,20,9,muted);
  chartText.Name="MarketReadout";
  itemPlot=Place(chart14,new Plot{readout=chartText,itemMode=true,zoomY=true},7,56,500,120);
  ranges14=new[]{"1D","1W","1M","3M","1Y","All"}.Select((s,i)=>Act(chart14,s,0,0,44,27,()=>{range14=i;Chart14();})).ToArray();
  lower14=Place(marketPage,new Canvas12{BackColor=panel},0,0,660,152);
  lower14.Paint+=(s,e)=>LowerPaint14(e.Graphics);
  tabs14=new[]{"Top listings","What if (%)","Comparison"}.Select((s,i)=>Act(lower14,s,9+116*i,6,111,29,()=>Select14(i))).ToArray();
  refresh14=Act(lower14,"Refresh",0,0,92,29,()=>{listingKey14="";Queue14();});
  guide14=Act(marketPage,"Score guide",0,0,115,27,()=>{scoreFocus=Picked==null?"":Picked.id;Insights(6);});
  change=Place(lower14,new NumericUpDown{Minimum=-100,Maximum=1000,Value=10,Font=new Font("Segoe UI",11)},12,50,76,30);
  change.AccessibleName="Price change in percent";change.ValueChanged+=(s,e)=>Scenario();
  whatText=Caption(lower14,"",102,39,480,70,9,muted);
  portfolioLabel=Caption(lower14,"",12,106,480,21,9,ink,true);
  goalLabel=Caption(lower14,"",12,127,480,21,9,mint);
  lower14.MouseMove+=(s,e)=>lower14.Cursor=tab14==0&&sellers14!=null&&e.X>=lower14.Width-105&&e.Y>=63&&(e.Y-63)/Row14()<Math.Min(RowCount14(),sellers14.offers.Count)?Cursors.Hand:Cursors.Default;
  lower14.MouseClick+=(s,e)=>{
   if(tab14!=0||sellers14==null||e.Y<63)return;
   int i=(e.Y-63)/Row14();
   if(i<RowCount14()&&i<sellers14.offers.Count&&e.X>=lower14.Width-105)Browse(OwnersPage.Link(sellers14.offers[i].Item1,false));
  };
  var grip=Place(marketPage,new Panel{Cursor=Cursors.VSplit,BackColor=tile},0,0,6,400);
  grip.AccessibleName="Resize Market columns";
  Action arrange=()=>{
   int w=Math.Max(1130,marketPage.Width),h=Math.Max(610,marketPage.Height);
   int left=Math.Max(348,Math.Min(w-682,w/3+extra.split)),x=left+24,d=w-x-12;
   int top=h<700?84:100,hero=h<700?146:Math.Min(205,h/5+20),low=Math.Min(245,Math.Max(153,h/4));
   int bottom=h-36;
   summary14.SetBounds(12,6,w-24,top-14);
   marketView.SetBounds(12,top,128,30);metric.SetBounds(146,top,80,30);marketQuery.SetBounds(232,top,left-220,30);
   quick14[0].SetBounds(12,top+36,94,28);quick14[1].SetBounds(110,top+36,94,28);
   marketCount.SetBounds(12,top+66,left-110,24);metricCaption.SetBounds(left-100,top+66,108,24);
   marketRows.SetBounds(12,top+92,left,bottom-top-92);
   marketEmpty.SetBounds(28,top+98,left-32,86);grip.SetBounds(left+15,top,6,bottom-top);
   hero14.SetBounds(x,top,d,hero);
   selectionLabel.SetBounds(hero,5,d-hero-111,34);star.SetBounds(d-101,7,90,30);
   scoreLabel.SetBounds(hero,39,d-hero-10,22);
   int pos=10;
   for(int i=0;i<6;i++){int width=(d-45)/6+(i==0?40:-8);actions14[i].SetBounds(pos,hero-40,width,32);pos+=width+5;}
   chart14.SetBounds(x,top+hero+8,d,bottom-low-top-hero-16);
   chartText.Width=d-20;itemPlot.SetBounds(7,56,d-14,chart14.Height-60);
   for(int i=0;i<6;i++)ranges14[i].SetBounds(d-298+i*48,6,44,27);
   lower14.SetBounds(x,bottom-low,d,low);refresh14.SetBounds(d-104,6,92,29);
   whatText.Width=d-113;portfolioLabel.Width=goalLabel.Width=d-24;
   marketNote.SetBounds(12,h-34,w-155,31);guide14.SetBounds(w-126,h-32,114,27);
  };
  marketPage.Resize+=(s,e)=>arrange();marketPage.VisibleChanged+=(s,e)=>{if(marketPage.Visible)arrange();else{serial14++;listingKey14="";}};
  grip.MouseMove+=(s,e)=>{if(e.Button==MouseButtons.Left){int w=marketPage.Width;extra.split=Math.Max(348,Math.Min(w-682,marketPage.PointToClient(Cursor.Position).X-18))-w/3;arrange();}};
  grip.DoubleClick+=(s,e)=>{extra.split=0;arrange();};arrange();Select14(0);
 }
 void Ink14(Graphics g,string text,int x,int y,int w,int h,float size,int color,bool bold=false){
  using(var f=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular))
   TextRenderer.DrawText(g,text,f,new Rectangle(x,y,w,h),themes[MarketTheme][color],TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.VerticalCenter);
 }
 void HeroPaint14(Graphics g){
  var a=Picked;if(a==null)return;
  int h=hero14.Height,s=h-54;
  g.DrawImage(sample?Thumbs.Sample(a.id):Thumbs.Get(a.id),13,6,s,s);
  int w=(hero14.Width-h-8)/3;
  var vals=new[]{Market.Number(a.value),Market.Number(a.rap),a.Demand};
  for(int j=0;j<3;j++){
   Ink14(g,new[]{"VALUE","RAP","DEMAND"}[j],h+j*w,60,w,18,9,4,true);
   Ink14(g,vals[j],h+j*w,77,w,h-118,vals[j].Length>10?11:h<160?13:16,3,true);
  }
 }
 void Highlight14(Button[] buttons,int active){
  var p=themes[MarketTheme];
  for(int i=0;i<buttons.Length;i++){buttons[i].BackColor=p[i==active?5:2];buttons[i].ForeColor=p[i==active?13:3];}
 }
 void Chart14(){
  Highlight14(ranges14,range14);
  var a=Picked;long days=new[]{1,7,30,90,365,0}[range14];
  itemPlot.Set(a==null?new Reading[0]:frames.Where(f=>(days==0||f.time>=marketStamp-days*86400L)&&f.prices.ContainsKey(a.id)).Select(f=>new Reading{time=f.time,value=f.Get(a.id,0),rap=f.Get(a.id,1)}).ToArray());
 }
 void Select14(int i){
  tab14=i;Highlight14(tabs14,i);
  foreach(Control c in new Control[]{change,whatText,goalLabel,portfolioLabel})c.Visible=i==1;
  refresh14.Visible=i==0;
  if(i==2&&Picked!=null&&!db.ContainsKey(pinned14))pinned14=Picked.id;
  if(i==0&&marketPage.Visible)Queue14();
  lower14.Invalidate();
 }
 int Row14(){return (lower14.Height-64)/RowCount14();}
 int RowCount14(){return Math.Max(3,(lower14.Height-64)/30);}
 async void Queue14(){
  var item=Picked;string key=item==null?"":item.id;
  if(key!=""&&key==listingKey14&&Reading.Now-listingTime14<60)return;
  int token=++serial14;listingKey14=key;listingTime14=Reading.Now;
  sellers14=null;lower14.Invalidate();
  if(item==null||sample||item.bundle!=""){
   status14=item==null?"Select an item.":sample?"Sample data • Listings require a live item.":"Open Roblox to see bundle listings.";return;
  }
  status14="Checking public listings...";
  await System.Threading.Tasks.Task.Delay(450);
  if(IsDisposed||token!=serial14)return;
  try{
   var result=await OwnersPage.Load(key,"",true,"",Api.Request,()=>token==serial14&&!IsDisposed);
   if(IsDisposed||token!=serial14)return;
   sellers14=result;status14="No public seller prices returned.";
  }catch{if(token!=serial14||IsDisposed)return;status14="Listings unavailable. Retry or open Roblox.";}
  lower14.Invalidate();
 }
 void LowerPaint14(Graphics g){
  if(tab14==1)return;
  int w=lower14.Width;
  if(tab14==2){
   Item pin;
   if(!db.TryGetValue(pinned14,out pin)||Picked==null){Ink14(g,"Select an item to compare.",12,50,w-24,40,10,4);return;}
   if(pin.id==Picked.id){Ink14(g,pin.name+" pinned",12,44,w-24,36,12,5,true);Ink14(g,"Choose another item from the list to compare. Use Compare beside Add to inventory to change the pin.",12,81,w-24,30,9,4);return;}
   int col=w/6;
   for(int j=0;j<5;j++)Ink14(g,new[]{"ITEM","VALUE","RAP","DEMAND","SCORE"}[j],12+(j==0?0:j+1)*col,37,col,25,9,4,true);
   int y=62;
   foreach(var a in new[]{pin,Picked}){
    var values=new[]{a.name,Market.Number(a.value),Market.Number(a.rap),a.Demand,Score(a)+"/100"};
    for(int j=0;j<5;j++)Ink14(g,values[j],12+(j==0?0:j+1)*col,y,j==0?2*col-10:col-10,28,10,a==pin?5:3,true);
    y+=28;
   }
   Ink14(g,"Selected vs pinned     Est. "+Evaluation.Signed(Picked.Price-pin.Price)+"     "+Pct(PriceChange(pin.Price,Picked.Price)),12,y,w-24,29,10,4);return;
  }
  if(Picked==null||sellers14==null||sellers14.offers.Count==0){Ink14(g,status14,14,55,w-28,37,10,4);return;}
  int[] pos={12,w*40/100,w*62/100,w-96};
  for(int j=0;j<4;j++)Ink14(g,new[]{"SELLER","PRICE","VS VALUE","PROFILE"}[j],pos[j],37,100,25,9,4,true);
  int row=Row14(),i=0;
  foreach(var offer in sellers14.offers.Take(RowCount14())){
   int y=63+i++*row;string name;double? gap=PriceChange(Picked.value,offer.Item2);
   Ink14(g,sellers14.names.TryGetValue(offer.Item1,out name)?"@"+name:"ID "+offer.Item1,12,y,pos[1]-24,row,10,3,true);
   Ink14(g,Market.Number(offer.Item2),pos[1],y,pos[2]-pos[1]-6,row,10,3,true);
   Ink14(g,Pct(gap),pos[2],y,pos[3]-pos[2]-4,row,10,gap<0?6:gap>0?7:4,true);
   Ink14(g,"View",pos[3],y,90,row,10,5,true);
  }
 }
 void Overview14(){
  long now=marketStamp>0?marketStamp:Reading.Now;
  base14=frames.Count<2||frames.Last().time!=marketStamp?null:frames.Take(frames.Count-1).OrderBy(f=>Math.Abs(now-86400-f.time)).First();
  int k=metric.SelectedIndex==0?1:0;
  sparks14.Clear();stats14=new double?[4];
  var dates=db.Values.Concat(sample?Enumerable.Empty<Item>():unpriced.Values.AsEnumerable()).Where(a=>a.limitedSince>0).Select(a=>a.limitedSince).ToArray();
  if(dates.Length>0)stats14[3]=dates.Count(t=>t>now-604800&&t<=now);
  if(base14!=null){
   foreach(var f in frames.Where(f=>f.time>=base14.time)){
    double start=0,end=0,up=0,down=0;
    foreach(var pair in f.prices){
     long a=base14.Get(pair.Key,k),b=pair.Value[k];if(a<=0||b<=0)continue;
     start+=a;end+=b;if(a<b)up++;if(a>b)down++;
    }
    if(start>0)sparks14.Add(new[]{100*(end/start-1),up,down,(double)dates.Count(t=>t>f.time-604800&&t<=f.time)});
   }
   if(sparks14.Count>1)for(int j=0;j<3;j++)stats14[j]=sparks14.Last()[j];
  }
  summary14.Invalidate();
 }
 void SummaryPaint14(Graphics g){
  var p=themes[MarketTheme];int w=(summary14.Width+9)/4,h=summary14.Height;
  g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
  for(int i=0;i<4;i++){
   int x=i*w,color=i==3?5:i==2||i==0&&stats14[0]<0?7:6;
   using(var brush=new SolidBrush(p[1]))g.FillRectangle(brush,x,0,w-9,h);
   Ink14(g,new[]{"MARKET CHANGE","RISING","FALLING","NEW LIMITEDS  /  7D"}[i],x+11,4,w-20,24,9,4,true);
   Ink14(g,!stats14[i].HasValue?"—":i==0?Pct(stats14[i]):stats14[i].Value.ToString("N0"),x+10,25,w/2+10,h-27,17,stats14[i].HasValue?color:4,true);
   if(!stats14[i].HasValue||sparks14.Count<2)continue;
   double lo=sparks14.Min(a=>a[i]),hi=sparks14.Max(a=>a[i]);
   using(var pen=new Pen(p[color],2))g.DrawLines(pen,sparks14.Select((a,j)=>new PointF(x+w*.56f+j*(w*.44f-24)/(sparks14.Count-1),hi==lo?h*.62f:h-13-(float)((a[i]-lo)/(hi-lo))*(h-43))).ToArray());
  }
 }
 void InspectMarket(){
  if(Picked==null)return;string id=Picked.id;Switch(true);search.Text=id;FilterResults();
 }
 void StyleMarket(){
  var p=themes[MarketTheme];Highlight14(quick14,marketView.SelectedIndex);v14.ForeColor=p[14];r14.ForeColor=p[15];add14.BackColor=p[5];add14.ForeColor=p[13];Highlight14(tabs14,tab14);Highlight14(ranges14,range14);itemPlot.lines=new[]{p[14],p[15],p[16]};itemPlot.axis=p[4];itemPlot.grid=p[11];itemPlot.BackColor=p[17];itemPlot.Invalidate();marketRows.Invalidate();
 }
 double? Movement(Item x){
  if(frames.Count<2||frames.Last().time!=marketStamp)return null;
  int k=metric.SelectedIndex==0?1:0;
  return PriceChange((activeTab=="Market"&&base14!=null?base14:frames[frames.Count-2]).Get(x.id,k),k==0?x.value:x.rap);
 }
 void RefreshMarket(){
  if(marketRows==null||!marketPage.Visible)return;ColorRail();Overview14();
  string q=marketQuery.Text.Trim().ToLowerInvariant();
  var items=db.Values.Where(Item.Matcher(q));
  int mode=marketView.SelectedIndex;Highlight14(quick14,mode);
  if(mode==1)items=items.Where(x=>stars.Contains(x.id));
  if(mode==2)items=items.Where(x=>Movement(x)>0).OrderByDescending(Movement);
  else if(mode==3)items=items.Where(x=>Movement(x)<0).OrderBy(Movement);
  else if(mode==4)items=items.OrderByDescending(Score).ThenBy(x=>x.name);
  else if(mode==8)items=items.Where(x=>x.limitedSince>0&&x.limitedSince<=Reading.Now).OrderByDescending(x=>x.limitedSince);
  else if(mode==7)items=Holdings.GroupBy(x=>x.id).OrderByDescending(g=>g.Sum(x=>x.Price)).Select(g=>g.First()).Where(Item.Matcher(q));
  else items=items.Where(x=>mode==5?x.projected:mode==6?x.hyped:true).OrderBy(x=>x.name);
  var list=items.ToArray();
  updatingMarket=true;marketRows.BeginUpdate();marketRows.Items.Clear();marketRows.Items.AddRange(list);
  if(list.Length>0)marketRows.SelectedIndex=Math.Max(0,Array.FindIndex(list,x=>x.id==(q.Length>0&&db.ContainsKey(q)?q:marketPick)));
  if(marketRows.SelectedIndex>=0)marketRows.TopIndex=marketRows.SelectedIndex;marketRows.EndUpdate();updatingMarket=false;
  marketCount.Text=list.Length.ToString("N0")+" items    /    "+stars.Count+" watched";metricCaption.Text=metric.Text+" change";
  marketEmpty.Visible=list.Length==0;
  marketEmpty.Text=q!=""?"No matches. Try another name or clear the search.":mode==1?"Select an item in All items or Item Search and click Watch.":mode==7?"Load your inventory in Planner to see your holdings.":frames.Count<2&&(mode==2||mode==3)?"Waiting for a second price snapshot. Refresh after 90 seconds.":"No items match this view.";
  marketNote.Text=historyError?"Local history could not be fully saved or read.":frames.Count<2?(marketStamp==0?"Local history is unavailable for imported or sample prices.":"First snapshot saved. Refresh after 90 seconds to compare prices."):"Comparing "+DateTimeOffset.FromUnixTimeSeconds(frames[frames.Count-2].time).LocalDateTime.ToString("g")+" with "+DateTimeOffset.FromUnixTimeSeconds(marketStamp).LocalDateTime.ToString("g");
  if(base14!=null){
   var duration=TimeSpan.FromSeconds(marketStamp-base14.time);
   metricCaption.Text=metric.Text+"   "+(duration.TotalHours>=1?duration.TotalHours.ToString("0.#")+"h":duration.TotalMinutes.ToString("0")+"m");
   if(!historyError)marketNote.Text="Combined "+metric.Text+" of matched items   /   "+DateTimeOffset.FromUnixTimeSeconds(base14.time).LocalDateTime.ToString("g")+" to "+DateTimeOffset.FromUnixTimeSeconds(marketStamp).LocalDateTime.ToString("g")+"   /   Local snapshots";
  }
  MarketDetails();
 }
 void DrawMarket(object sender,DrawItemEventArgs e){
  if(e.Index<0||e.Index>=marketRows.Items.Count)return;
  var x=(Item)marketRows.Items[e.Index];var p=themes[MarketTheme];var r=e.Bounds;var m=Movement(x);
  using(var b=new SolidBrush((e.State&DrawItemState.Selected)!=0?p[9]:p[1]))e.Graphics.FillRectangle(b,r);
  e.Graphics.DrawImage(sample?Thumbs.Sample(x.id):Thumbs.Get(x.id),5,r.Y+5,44,44);
  var flags=TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
  TextRenderer.DrawText(e.Graphics,Badge13(x.id)+(stars.Contains(x.id)?"★  ":"")+x.name+(marketView.SelectedIndex==7?HoldLabel(x.id):""),Font,new Rectangle(56,r.Y+5,r.Width-159,22),p[3],flags);
  TextRenderer.DrawText(e.Graphics,"Value "+Market.Number(x.value)+"     RAP "+Market.Number(x.rap),Font,new Rectangle(56,r.Y+27,r.Width-130,22),p[4],flags);
  TextRenderer.DrawText(e.Graphics,Pct(m),Font,new Rectangle(r.Width-107,r.Y+6,99,24),p[m>0?6:m<0?7:4],flags|TextFormatFlags.Right);
 }
 void MarketDetails(){
  var x=Picked;long total=Holdings.Sum(a=>a.Price);
  portfolioLabel.Text=Holdings.Count+" copies    •    Est. "+total.ToString("N0")+"    •    RAP "+Holdings.Sum(a=>Math.Max(0,a.rap)).ToString("N0");
  Item target;
  if(total>0&&frames.Count>1){
   var prev=frames[frames.Count-2];
   var was=Holdings.Select(a=>prev.Get(a.id,0)>0?prev.Get(a.id,0):prev.Get(a.id,1)).ToArray();
   if(was.All(n=>n>0))portfolioLabel.Text="Est. "+Num(total)+"   ("+Evaluation.Signed(total-was.Sum())+")   /   RAP "+Num(Holdings.Sum(a=>Math.Max(0,a.rap)));
  }
  goalLabel.Text=goalId!=null&&db.TryGetValue(goalId,out target)?Math.Min(100,100.0*total/target.Price).ToString("0.#")+"%   •   "+Math.Max(0,target.Price-total).ToString("N0")+" to go   •   "+target.name:"Select an item and click Set as goal.";
  SetListingButtons(marketRolimons,marketRoblox,x);
  star.Enabled=goalButton.Enabled=inspect.Enabled=change.Enabled=x!=null;
  selectionLabel.Text=x==null?"Select a limited":Badge13(x.id)+x.name+HoldLabel(x.id);
  scoreLabel.Text=whatText.Text="";itemPlot.Set(new Reading[0]);
  star.Text="Watch";goalButton.Text="Set as goal";
  add14.Enabled=compare14.Enabled=x!=null;hero14.Invalidate();lower14.Invalidate();if(tab14==0)Queue14();else{serial14++;listingKey14="";sellers14=null;}
  if(x==null)return;
  marketPick=x.id;star.Text=stars.Contains(x.id)?"Unwatch":"Watch";goalButton.Text=x.id==goalId?"Clear goal":"Set as goal";
  scoreLabel.Text="LIMITED    /    Score "+Score(x)+"/100    /    "+x.Trend+(x.projected?"    PROJECTED":"")+(x.hyped?"    HYPED":"");
  Chart14();Scenario();
 }
 void Scenario(){
  var x=Picked;if(x==null)return;
  long total=Holdings.Sum(a=>a.Price),copies=Holdings.Count(a=>a.id==x.id);
  long next=(long)Math.Round(x.Price*(1+change.Value/100m),MidpointRounding.AwayFromZero);
  long diff=(next-x.Price)*copies;
  whatText.Text="Estimated price   "+x.Price.ToString("N0")+" → "+next.ToString("N0")+"    ("+Evaluation.Signed(next-x.Price)+")\n"+copies+(copies==1?" copy   •   ":" copies   •   ")+(total==0?0:100.0*x.Price*copies/total).ToString("0.0")+"% of Planner inventory\nNew inventory estimate   "+(total+diff).ToString("N0")+"    ("+Evaluation.Signed(diff)+")";
 }
}

