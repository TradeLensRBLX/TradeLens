using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dict=System.Collections.Generic.Dictionary<string,object>;

class Reading {
 public long time,value,rap,count;
 public static long Now {get{return DateTimeOffset.UtcNow.ToUnixTimeSeconds();}}
 public DateTime Date {get{return DateTimeOffset.FromUnixTimeSeconds(time).LocalDateTime;}}
 public static List<Reading> Parse(string html){
  var rows=new List<Reading>();
  foreach(Match m in Regex.Matches(html,@"\b(?:old_)?chart_data\s*=\s*(\{[^{}]*\})",RegexOptions.None,TimeSpan.FromSeconds(2))){
   try{
    var obj=Market.Json().Deserialize<Dict>(m.Groups[1].Value);
    var ts=(System.Collections.IList)obj["nominal_scan_time"];
    Func<string,int,long> get=(k,i)=>{
     if(!obj.ContainsKey(k))return -1;
     var a=obj[k] as System.Collections.IList;long n;
     return a!=null&&a.Count>i&&long.TryParse(Convert.ToString(a[i]),out n)?n:-1;
    };
    for(int i=0;i<ts.Count;i++){
     long t=get("nominal_scan_time",i);if(t>100000000000)t/=1000;
     var r=new Reading{time=t,value=get("value",i),rap=get("rap",i),count=get("num_limiteds",i)};
     if(t>1100000000&&t<=Now+3600&&(r.value>=0||r.rap>=0))rows.Add(r);
    }
   }catch{}
  }return rows;
 }
 public static List<Reading> Load(string file){
  try{return Market.Json().Deserialize<List<Reading>>(File.ReadAllText(file)).Where(r=>r.time>1100000000&&r.time<=Now+3600).ToList();}catch{return new List<Reading>();}
 }
 public static List<Reading> Merge(IEnumerable<Reading> all){
  return all.GroupBy(r=>r.time).Select(g=>g.Last()).OrderBy(r=>r.time).ToList();
 }
 public static void Store(string path,List<Reading> rows){
  Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,Market.Json().Serialize(rows));
 }
}
partial class TradeLens {
 Control destination;Panel planner,catalog;Button plannerTab,searchTab;ProfileView profile;
 string currentUser="";long currentUid=-1;
 void Switch(bool find){
  PresenceTab(find?"Item Search":"Planner");
  assistant.Visible=false;assistTab.BackColor=panel;assistTab.ForeColor=ink;
  planner.Visible=!find;catalog.Visible=find;
  plannerTab.BackColor=find?panel:mint;plannerTab.ForeColor=find?ink:bg;
  searchTab.BackColor=find?mint:panel;searchTab.ForeColor=find?bg:ink;
  HeaderColors(activeTab);if(find){FilterResults();search.Focus();}else if(bag.Rows.Count>0)bag.FirstDisplayedScrollingRowIndex=Math.Max(0,bag.FirstDisplayedScrollingRowIndex);
 }
 void ShowProfile(string name,long uid){
  var series=profile==null?null:profile.Series;int rangeIndex=profile==null?4:profile.RangeIndex;
  if(profile!=null){planner.Controls.Remove(profile);profile.Dispose();}
  profile=new ProfileView(name,uid,HistoryPath(uid));
  profile.refreshed=()=>{if(!IsDisposed&&home!=null)Timeline();};profile.RestoreGraph(rangeIndex,series);
  profile.SetBounds(22,3,planner.ClientSize.Width-44,190);profile.Anchor=wide;
  planner.Controls.Add(profile);profile.SetPalette(themes[1]);profile.Start();
 }
 string HistoryPath(long id){return Path.Combine(folder,"history-"+id+".json");}
 void SaveReading(Api a){
  if(a.all.Count==0||a.all.Any(id=>!db.ContainsKey(id))||info.StartsWith("Imported")||info.StartsWith("Offline"))return;
  try{
   var file=HistoryPath(a.uid);var list=Reading.Load(file);
   var items=a.all.Select(id=>db[id]).ToArray();
   list.Add(new Reading{time=Reading.Now,value=items.Sum(x=>x.Price),rap=items.All(x=>x.rap>=0)?items.Sum(x=>x.rap):-1,count=items.Length});
   Reading.Store(file,Reading.Merge(list));
  }catch{}
 }
}
partial class ProfileView:UserControl {
 long uid;string file;PictureBox avatar;Label stats,note,hover,dates;
 Plot graph;List<Reading> data=new List<Reading>();Button[] periods=new Button[5];int period=4;
 Color ink=Color.WhiteSmoke,sub=Color.LightSteelBlue,card=Color.FromArgb(30,32,36),mint=Color.FromArgb(119,185,255);
 Label LabelAt(string text,int x,int y,int w,int h,int size,Color color,bool bold=false){
  var c=new Label{Text=text,ForeColor=color,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false};
  c.SetBounds(x,y,w,h);Controls.Add(c);return c;
 }
 internal int RangeIndex{get{return period;}}
 internal bool[] Series{get{return graph.enabled.ToArray();}}
 internal void RestoreGraph(int rangeIndex,bool[] lines){
  period=Math.Max(0,Math.Min(rangeIndex,4));
  if(lines!=null&&lines.Length==3)foreach(var c in Controls.OfType<CheckBox>())c.Checked=lines[(int)c.Tag];
 }
 public ProfileView(string name,long id,string path){
  uid=id;file=path;BackColor=card;AutoScaleMode=AutoScaleMode.None;
  Size=new Size(1086,190);
  LabelAt(id<0?"Profile history":"@"+name,12,4,296,30,12,mint,true).AutoEllipsis=true;
  avatar=new PictureBox{BackColor=card,SizeMode=PictureBoxSizeMode.Zoom};avatar.SetBounds(6,36,103,112);Controls.Add(avatar);
  stats=LabelAt("",111,32,193,116,10,ink,true);
  note=LabelAt("",12,146,292,41,9,sub);
  dates=LabelAt("",856,4,217,28,9,sub);dates.TextAlign=ContentAlignment.MiddleRight;dates.Anchor=AnchorStyles.Top|AnchorStyles.Right;
  for(int j=0;j<5;j++){
   int i=j;var b=new Button{Text=new[]{"1w","1m","3m","6m","All"}[i],FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
   b.FlatAppearance.BorderSize=0;b.SetBounds(312+i*47,5,42,26);b.Click+=(s,e)=>{period=i;Render();};Controls.Add(b);periods[i]=b;
  }
  graph=new Plot{BackColor=card};graph.SetBounds(310,32,766,128);Controls.Add(graph);graph.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
  hover=LabelAt("",322,160,752,28,9,ink,true);graph.readout=hover;
  for(int j=0;j<3;j++){
   int i=j;var c=new CheckBox{Text=new[]{"Value","RAP","Collectibles"}[i],Checked=i!=2,ForeColor=Plot.colors[i],Font=new Font("Segoe UI",10,FontStyle.Bold)};
   c.Tag=i;c.SetBounds(554+83*i,4,i==2?124:82,28);Controls.Add(c);
   c.CheckedChanged+=(s,e)=>{graph.enabled[i]=c.Checked;graph.Invalidate();};
  }

 }
 async void GetAvatar(){
  try{var img=await Thumbs.Avatar(uid);if(IsDisposed)img.Dispose();else {avatar.Image=img;if(refreshed!=null)refreshed();}}
  catch{if(!IsDisposed)avatar.Image=Thumbs.blank;}
 }
 public async void Start(){
  if(uid<0){Render();stats.Text="Load an inventory to see Value, RAP and collectible history.";note.Text="Enter your Roblox username below.";return;}
  if(uid==0){
   for(int i=180;i>=0;i--){
    long v=(long)(7900-9*i+360*Math.Cos(i*.11)+110*Math.Sin(i*.83));
    data.Add(new Reading{time=Reading.Now-86400L*i,value=v,rap=v-230+(long)(130*Math.Sin(i*.19)),count=6+i/32});
   }
   avatar.Image=null;var label=new Label{Text="DEMO",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter,Font=new Font("Segoe UI",17,FontStyle.Bold),ForeColor=mint};avatar.Controls.Add(label);note.Text="Fictional history for demo mode.";Render();return;
  }
  GetAvatar();data=Reading.Load(file);Render();note.Text="Checking Rolimon’s history…";
  try{
   var raw=await Api.Request("https://www.rolimons.com/history/"+uid,null);
   var incoming=await Task.Run(()=>Reading.Parse(raw));if(IsDisposed)return;
   if(incoming.Count==0)throw new Exception();
   data=Reading.Merge(incoming.Concat(data));Render();if(refreshed!=null)refreshed();
   note.Text="Rolimon’s and saved snapshots. Counts use the right axis.";
   try{Reading.Store(file,data);}catch{note.Text+=" Unable to save locally.";}
  }catch{
   if(!IsDisposed)note.Text="History unavailable online. Showing saved readings only.";
  }
 }
 Color onAccent=Color.Black;
 public void SetPalette(Palette p){
  ink=p[3];sub=p[4];card=p[17];mint=p[5];onAccent=p[13];BackColor=card;
  graph.BackColor=card;graph.lines=new[]{p[14],p[15],p[16]};graph.axis=p[4];graph.grid=p[11];
  foreach(Control c in Controls){
   c.BackColor=card;c.ForeColor=ink;
   if(c is CheckBox)c.ForeColor=graph.lines[Array.IndexOf(new[]{"Value","RAP","Collectibles"},c.Text)];
   if(c==dates||c==note)c.ForeColor=sub;
   if(c is Label&&c.Top==4&&c.Left==12)c.ForeColor=mint;
  }
  Render();graph.Invalidate();
 }
 void Render(){
  var latest=data.LastOrDefault();
  if(latest!=null)stats.Text="    "+latest.Date.ToString("MMM d, yyyy")+"\n    Value     "+Plot.N(latest.value)+"\n    RAP       "+Plot.N(latest.rap)+"\n    Collectibles     "+Plot.N(latest.count);
  else stats.Text="    No saved readings";
  for(int i=0;i<5;i++){periods[i].BackColor=i==period?mint:card;periods[i].ForeColor=i==period?onAccent:ink;}
  var since=period==4?DateTime.MinValue:period==0?DateTime.Now.AddDays(-7):DateTime.Now.AddMonths(-new[]{0,1,3,6}[period]);
  var shown=data.Where(r=>r.Date>=since).ToArray();
  dates.Text=shown.Length==0?"":shown.First().Date.ToString("MMM d, yyyy")+"   —   "+shown.Last().Date.ToString("MMM d, yyyy");
  graph.Set(shown);
 }
}
class Plot:Control {
 public bool zoomY;public bool itemMode;public Label readout;public bool[] enabled={true,true,false};
 public static Color[] colors={Color.FromArgb(101,203,255),Color.FromArgb(149,222,92),Color.FromArgb(255,197,109)};
 Reading[] points=new Reading[0];int focus=-1;
 public Color[] lines=colors;public Color axis=Color.LightSteelBlue,grid=Color.Gray;
 public Plot(){DoubleBuffered=true;Font=new Font("Segoe UI",9);}
 public static string N(long v){return v<0?"—":v.ToString("N0");}
 public void Set(Reading[] rows){points=rows;focus=-1;ShowPoint();Invalidate();}
 float X(Reading r){return points.Length<2?Width/2:75+(Width-130)*(float)((r.time-points[0].time)/(double)(points.Last().time-points[0].time));}
 void ShowPoint(){
  if(points.Length==0){readout.Text="";return;}
  var p=focus<0?points.Last():points[focus];
  readout.Text=p.Date.ToString("MMM d, yyyy  HH:mm")+"      Value  "+N(p.value)+"      RAP  "+N(p.rap)+(itemMode?"":"      Collectibles  "+N(p.count));
 }
 protected override void OnMouseMove(MouseEventArgs e){
  if(points.Length==0)return;int lo=0,hi=points.Length-1;
  while(lo<hi){int m=(lo+hi)/2;if(X(points[m])<e.X)lo=m+1;else hi=m;}
  if(lo>0&&Math.Abs(X(points[lo-1])-e.X)<Math.Abs(X(points[lo])-e.X))lo--;
  if(lo!=focus){focus=lo;ShowPoint();Invalidate();}
 }
 protected override void OnMouseLeave(EventArgs e){focus=-1;ShowPoint();Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
  if(points.Length==0||!enabled.Any(x=>x)){TextRenderer.DrawText(g,points.Length==0?(zoomY&&itemMode&&readout!=null&&readout.Name=="MarketReadout"?"No local prices in this range":zoomY?"Load a public account or expand the date range":itemMode?"No local price history":"No readings in this range"):"Choose a series above",Font,ClientRectangle,axis,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);return;}
  double max=Math.Max(1,points.Max(p=>Math.Max(enabled[0]?p.value:0,enabled[1]?p.rap:0)))*1.09;
  double floor=0;
  if(zoomY){var vals=points.SelectMany(t=>new[]{t.value,t.rap}).Where(v=>v>=0).ToArray();if(vals.Length>0){double pad=Math.Max(1,Math.Max(vals.Max()*.015,(vals.Max()-vals.Min())*.12));floor=Math.Max(0,vals.Min()-pad);max=vals.Max()+pad;}}
  double count=Math.Max(4,Math.Ceiling(points.Max(p=>p.count)/4.0)*4);
  using(var axisBrush=new SolidBrush(axis))using(var countBrush=new SolidBrush(lines[2]))using(var line=new Pen(grid)){
   for(int i=0;i<=4;i++){
    float y=Height-24-(Height-34)*i/4f;
    g.DrawLine(line,75,y,Width-55,y);
    if(enabled[0]||enabled[1])g.DrawString((floor+(max-floor)*i/4).ToString("N0"),Font,axisBrush,5,y-9);
    if(enabled[2])g.DrawString((count*i/4).ToString("N0"),Font,countBrush,Width-50,y-9);
   }
   float last=-100;
   foreach(var p in points){float x=X(p);if(x-last<100)continue;last=x;g.DrawLine(line,x,10,x,Height-24);g.DrawString(p.Date.ToString(points.Last().time-points.First().time<86400?"HH:mm":points.Last().time-points.First().time>15552000?"MMM yy":"MMM d"),Font,axisBrush,x-22,Height-21);}
  }
  if(focus>=0)g.DrawLine(Pens.LightSlateGray,X(points[focus]),20,X(points[focus]),Height-24);
  for(int k=0;k<3;k++)if(enabled[k]){
   using(var pen=new Pen(lines[k],k==0?3:1.8f))using(var brush=new SolidBrush(lines[k])){
    if(k==1&&!zoomY)pen.DashStyle=DashStyle.Dash;
    PointF? prev=null;
    for(int i=0;i<points.Length;i++){
     var p=points[i];long v=k==0?p.value:k==1?p.rap:p.count;
     if(v<0){prev=null;continue;}
     var pt=new PointF(X(p),Height-24-(float)((k==2?v/count:(v-floor)/(max-floor))*(Height-34)));
     if(prev.HasValue)g.DrawLine(pen,prev.Value,pt);
     if(!prev.HasValue||i==focus||i==points.Length-1)g.FillEllipse(brush,pt.X-4,pt.Y-4,8,8);
     prev=pt;
    }
   }
  }
 }
}

