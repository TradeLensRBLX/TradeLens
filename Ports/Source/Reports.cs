using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;

partial class ProfileView {
 internal Image ReportAvatar{get{return avatar.Image;}}
}
partial class TradeLens {
 Panel reports12;PictureBox card12;ComboBox reportRange,reportKind;
 CheckBox anonymous12;Label reportNote;TextBox coach12;int cardVersion;
 void SetupReports(){
  reports12=new Panel{Bounds=planner.Bounds,BackColor=bg,Visible=false,Anchor=wide|AnchorStyles.Bottom};Controls.Add(reports12);reports12.SendToBack();
  Caption(reports12,"Trader reports",22,7,424,48,20,ink,true);
  reportKind=Place(reports12,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},22,72,208,32);
  reportKind.Items.AddRange(new[]{"Inventory showcase","Trader Wrapped","Trade ad"});reportKind.SelectedIndex=0;
  reportRange=Place(reports12,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},241,72,183,32);
  reportRange.Items.AddRange(new[]{"This month","Last month","This year","All time"});reportRange.SelectedIndex=0;
  anonymous12=Place(reports12,new CheckBox{Text="Hide name and avatar",Checked=true,ForeColor=ink},447,69,265,32);
  Act(reports12,"Refresh preview",709,62,176,41,DisplayReport);
  var save=Act(reports12,"Export PNG",899,62,208,41,SaveCard);save.BackColor=mint;
  card12=Place(reports12,new PictureBox{SizeMode=PictureBoxSizeMode.Zoom,BackColor=panel},22,126,704,396);
  var box=Place(reports12,new Panel{BackColor=panel},742,126,366,396);
  Caption(box,"Trading coach",16,9,332,40,15,ink,true);
  coach12=Place(box,new TextBox{ReadOnly=true,BorderStyle=BorderStyle.None,Multiline=true,BackColor=panel,ForeColor=ink,ScrollBars=ScrollBars.Vertical,Font=new Font("Segoe UI",11)},16,60,334,273);
  Act(box,"Open offer journal",16,344,334,37,()=>{JournalDialog();DisplayReport();});
  reportNote=Caption(reports12,"",22,525,1086,70,10,muted);
  reportKind.SelectedIndexChanged+=(s,e)=>DisplayReport();reportRange.SelectedIndexChanged+=(s,e)=>DisplayReport();anonymous12.CheckedChanged+=(s,e)=>DisplayReport();
  card12.Disposed+=(s,e)=>{if(card12.Image!=null)card12.Image.Dispose();};
 }
 void OpenReports(){PresenceTab("Reports");planner.Visible=assistant.Visible=catalog.Visible=false;DisplayReport();}
 List<SavedOffer> PeriodOffers(){
  var now=DateTime.Now;var start=new DateTime(now.Year,now.Month,1);DateTime end=now.AddMinutes(1);
  if(reportRange.SelectedIndex==1){end=start;start=start.AddMonths(-1);}
  if(reportRange.SelectedIndex==2)start=new DateTime(now.Year,1,1);
  if(reportRange.SelectedIndex==3)start=DateTime.MinValue;
  return journal.Where(o=>o.completed).Where(o=>{var t=DateTimeOffset.FromUnixTimeSeconds(o.stamp).LocalDateTime;return t>=start&&t<end;}).OrderBy(o=>o.stamp).ToList();
 }
 string CoachText(List<SavedOffer> rows){
  var notes=new List<string>();
  if(rows.Count==0)notes.Add("Save an offer in Trade Assistant, then mark it completed in Compare. Your review uses only completed entries in this period.");
  else{
   int losses=rows.Count(o=>o.received<o.cost);
   notes.Add(rows.Count+" completed    /    "+losses+" below cost\r\nSaved net difference   "+Evaluation.Signed(rows.Sum(o=>o.received-o.cost)));
   var downgrades=rows.Where(o=>o.take.Length>o.give.Length).ToArray();
   if(downgrades.Length>0)notes.Add(downgrades.Count(o=>o.received*100<o.cost*102)+" of "+downgrades.Length+" downgrades gained less than 2%. Check the target gain before splitting another item.");
   var received=rows.SelectMany(o=>o.take).Where(db.ContainsKey).Select(id=>db[id]).ToArray();
   int lowDemand=received.Count(x=>x.d==0||x.d==1);
   if(lowDemand>0)notes.Add(lowDemand+" received copies currently have low demand. Try High demand in Trade Builder.");
   long fees=rows.Sum(x=>(long)x.money[2]-Evaluation.Net((long)x.money[2]));
   if(fees>0)notes.Add("Estimated incoming Robux fees   "+Num(fees)+". Compare the net amount in your next counter.");
   if(losses>0)notes.Add("Review your largest shortfall of "+Num(rows.Max(o=>o.cost-o.received))+" in Compare. Check whether demand justified that premium.");
  }
  if(Holdings.Count>0){
   var group=Holdings.GroupBy(x=>x.id).OrderByDescending(g=>g.Sum(x=>x.Price)).First();
   double pct=100d*group.Sum(x=>x.Price)/Holdings.Sum(x=>x.Price);
   if(pct>40)notes.Add(group.First().name+" accounts for "+pct.ToString("0.#")+"% of your Planner. Use Market to model a drop.");
  }
  return String.Join("\r\n\r\n",notes);
 }
 async void DisplayReport(){
  if(reports12==null||!reports12.Visible)return;
  int serial=++cardVersion;
  var rows=PeriodOffers();coach12.Text=CoachText(rows);
  bool wrap=reportKind.SelectedIndex==1;
  reportNote.Text=wrap?"Based on your local journal across all accounts, grouped by save date. Saved estimates exclude USD.":"This card shows your current Planner list, including manual edits. The period selector applies to the coach and Wrapped.";
  if(reportKind.SelectedIndex==2){
   reportNote.Text="Uses your current Trade Assistant draft. Robux shown before fees. USD excluded. Exporting creates a local PNG only.";
   coach12.Text="Edit both sides in Trade Assistant, then come back here. Check the amounts and your privacy setting before sharing.";
   var pending=halves.SelectMany(h=>h.Filled).Select(x=>x.id).Distinct().Where(Thumbs.Needs).ToArray();
   DrawAd15();
   if(!sample&&pending.Length>0)await Thumbs.Batch(pending);
   if(!IsDisposed&&serial==cardVersion&&reports12.Visible)DrawAd15();
   return;
  }
  DrawReport(rows,wrap);
  if(!wrap&&!sample){
   var ids=Holdings.OrderByDescending(x=>x.Price).Select(x=>x.id).Distinct().Take(6).Where(Thumbs.Needs).ToArray();
   if(ids.Length>0)await Thumbs.Batch(ids);
   if(!IsDisposed&&serial==cardVersion&&reports12.Visible)DrawReport(rows,wrap);
  }
 }
 void DrawAd15(){
  var bmp=new Bitmap(1600,900);
  using(var g=Graphics.FromImage(bmp)){
   g.Clear(Color.FromArgb(20,23,30));g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
   Action<string,int,int,int,int,Color> line=(text,x,y,w,size,c)=>{
    using(var font=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))
    using(var brush=new SolidBrush(c))
    using(var fmt=new StringFormat{FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter})
     g.DrawString(text,font,brush,new RectangleF(x,y,w,size*1.6f),fmt);
   };
   g.DrawIcon(Icon,new Rectangle(56,41,64,64));
   line("TradeLens    /    Trade ad",143,44,800,42,Color.White);
   if(!anonymous12.Checked&&!String.IsNullOrWhiteSpace(currentUser))line("@"+currentUser,1000,52,530,35,Color.LightSteelBlue);
   for(int j=0;j<2;j++){
    var side=halves[j];int left=57+755*j;
    Color accent=j==0?Color.FromArgb(121,183,255):Color.FromArgb(103,226,185);
    line(j==0?"OFFERING":"LOOKING FOR",left,148,690,32,accent);
    int y=212;
    foreach(var x in side.Filled){
     using(var bg=new SolidBrush(Color.FromArgb(35,40,50)))g.FillRectangle(bg,left,y,721,115);
     var image=sample?Thumbs.Sample(x.id):Thumbs.Get(x.id);
     if(image!=null&&image!=Thumbs.blank)g.DrawImage(image,left+14,y+6,103,103);
     line(x.name,left+135,y+13,570,30,Color.White);
     line("Value  "+Market.Number(x.value)+"      RAP  "+Market.Number(x.rap),left+135,y+60,568,24,Color.LightSteelBlue);
     y+=125;
    }
    if(side.Filled.Length==0)line("No items selected",left,240,701,30,Color.LightSteelBlue);
    line("Est. items   "+Num(side.Filled.Sum(x=>x.Price))+"     +     "+Num((long)side.Cash)+" Robux",left,735,725,30,accent);
   }
   line(DateTime.Today.ToString("MMM d, yyyy")+"     /     RAP fills missing values. Robux shown before fees.",57,833,1485,25,Color.LightSteelBlue);
  }
  var old=card12.Image;card12.Image=bmp;if(old!=null)old.Dispose();
 }
 void DrawReport(List<SavedOffer> rows,bool wrap){
  var bmp=new Bitmap(1600,900);
  using(var g=Graphics.FromImage(bmp)){
   g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   Color white=Color.FromArgb(244,247,255),blue=Color.FromArgb(132,194,255),sub=Color.FromArgb(179,192,213),good=Color.FromArgb(100,224,174);
   using(var back=new LinearGradientBrush(new Rectangle(0,0,1600,900),Color.FromArgb(13,21,37),Color.FromArgb(29,42,75),28f))g.FillRectangle(back,0,0,1600,900);
   Action<string,int,int,int,int,Color> write=(s,x,y,w,size,color)=>{
    using(var f=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))using(var b=new SolidBrush(color))using(var fmt=new StringFormat{Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})g.DrawString(s,f,b,new RectangleF(x,y,w,size*1.7f),fmt);
   };
   Action<int,int,int,int> tile12=(x,y,w,h)=>{using(var fill=new SolidBrush(Color.FromArgb(115,49,68,100)))g.FillRectangle(fill,x,y,w,h);};
   g.DrawImage(PortableLogo,new Rectangle(68,49,76,76));write("TradeLens",160,56,540,42,white);
   write(wrap?"TRADER WRAPPED   /   "+reportRange.Text.ToUpperInvariant():"INVENTORY   /   "+DateTime.Today.ToString("MMM dd, yyyy").ToUpperInvariant(),797,70,750,29,blue);
   string player=anonymous12.Checked||String.IsNullOrWhiteSpace(currentUser)?"":("@"+currentUser);
   write(player!=""?player:wrap?"Trading recap":"Planner inventory",65,148,1170,70,white);
   if(player!=""&&profile.ReportAvatar!=null&&profile.ReportAvatar!=Thumbs.blank)g.DrawImage(profile.ReportAvatar,1310,122,186,186);
   string[] labels=wrap?new[]{"COMPLETED","NET DIFFERENCE","ABOVE COST"}:new[]{"EST. VALUE","ITEM RAP","COPIES"};
   long delta=rows.Sum(o=>o.received-o.cost);
   string[] values=wrap?new[]{Num(rows.Count),Evaluation.Signed(delta),Num(rows.Count(o=>o.received>o.cost))}:new[]{Num(Holdings.Sum(x=>x.Price)),Num(Holdings.Sum(x=>Math.Max(0,x.rap)))+(Holdings.Any(x=>x.rap<=0)?"*":""),Num(Holdings.Count)};
   for(int i=0;i<3;i++){int x=72+i*418;write(labels[i],x,265,397,27,sub);write(values[i],x,305,403,48,wrap&&i==1?(delta<0?Color.Salmon:good):blue);}
   if(wrap){
    var sorted=rows.OrderByDescending(o=>o.received-o.cost).ToList();
    int streak=0,longest=0;foreach(var o in rows){streak=o.received>o.cost?streak+1:0;longest=Math.Max(streak,longest);}
    var frequent=rows.SelectMany(o=>o.take.Concat(o.give)).GroupBy(x=>x).OrderByDescending(a=>a.Count()).FirstOrDefault();
    var names=new[]{"Highest difference","Lowest difference","Most traded","Longest positive streak"};
    var metrics=new[]{rows.Count>0?Evaluation.Signed(sorted.First().received-sorted.First().cost):"—",rows.Count>0?Evaluation.Signed(sorted.Last().received-sorted.Last().cost):"—",frequent==null?"—":(db.ContainsKey(frequent.Key)?db[frequent.Key].name:"ID "+frequent.Key),Num(longest)+" trades"};
    for(int i=0;i<4;i++){int x=72+i%2*735,y=423+i/2*177;tile12(x,y,714,155);write(names[i],x+27,y+22,641,28,sub);write(metrics[i],x+27,y+66,650,40,white);}
   }else{
    int i=0;foreach(var group in Holdings.GroupBy(t=>t.id).OrderByDescending(a=>a.First().Price).Take(6)){
     int x=72+i%3*491,y=423+i/3*177;i++;
     var item=group.First();tile12(x,y,467,155);
     var image=sample?Thumbs.Sample(item.id):Thumbs.Get(item.id);if(image!=Thumbs.blank)g.DrawImage(image,x+13,y+18,119,119);
     write(item.name,x+139,y+26,312,27,white);write(Num(item.Price)+"   × "+group.Count(),x+139,y+79,310,28,blue);
    }
    if(i==0)write("Load a Planner inventory to add items.",72,510,1390,40,sub);
   }
   write(wrap?"Local journal   •   Saved estimates after Robux fees":"Top items by unit price   •   RAP fills missing values   •   * Partial RAP",72,808,1440,25,sub);
  }
  var old=card12.Image;card12.Image=bmp;if(old!=null)old.Dispose();
 }
 void SaveCard(){
  using(var dialog=new SaveFileDialog{Filter="PNG image|*.png",FileName=reportKind.SelectedIndex==2?"Trade-Ad.png":reportKind.SelectedIndex==1?"Trader-Wrapped.png":"Inventory-Showcase.png"}){
   if(dialog.ShowDialog(this)!=DialogResult.OK)return;
   try{card12.Image.Save(dialog.FileName,ImageFormat.Png);reportNote.Text="Saved a 1600 × 900 PNG to "+dialog.FileName;}
   catch{reportNote.Text="Could not save the image. Choose a writable folder.";}
  }
 }
}
