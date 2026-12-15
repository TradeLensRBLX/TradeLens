using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
partial class TradeLens {
 void SetupScan(){
  var b=Act(halves[0].title.Parent,"Scan screenshot",260,10,157,31,()=>OpenScan(null,null));
  halves[0].title.Width=238;b.Name="ScanTrade";b.BackColor=mint;b.ForeColor=bg;
  assistant.AllowDrop=true;
  assistant.DragEnter+=ScanDrag;
  assistant.DragDrop+=(s,e)=>DropScan(e,(a,f)=>OpenScan(a,f));
  KeyDown+=(s,e)=>{
   if(!assistant.Visible||e.KeyCode!=Keys.V||!e.Control)return;
   try{if(Clipboard.ContainsImage()){e.SuppressKeyPress=true;using(var image=Clipboard.GetImage())OpenScan(image,null);}}catch{MessageBox.Show("Could not read the clipboard. Try Scan screenshot.");}
  };
 }
 static void ScanDrag(object s,DragEventArgs e){if(e.Data.GetDataPresent(DataFormats.FileDrop)||e.Data.GetDataPresent(DataFormats.Bitmap))e.Effect=DragDropEffects.Copy;}
 static void DropScan(DragEventArgs e,Action<Image,string> open){
  var paths=e.Data.GetData(DataFormats.FileDrop) as string[];
  if(paths!=null&&paths.Length>0)open(null,paths[0]);else if(e.Data.GetDataPresent(DataFormats.Bitmap))open(e.Data.GetData(DataFormats.Bitmap) as Image,null);
 }
 void OpenScan(Image start,string file){
  if(db.Count==0){MessageBox.Show(this,"Refresh prices or import a catalog before scanning.","TradeLens");return;}
  using(var d=new Form{Text="TradeLens   /   Scan screenshot",Name="ScanReview",Icon=Icon,ClientSize=new Size(1060,622),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ShowInTaskbar=false,KeyPreview=true,AllowDrop=true,BackColor=bg,AutoScaleMode=AutoScaleMode.None}){
   var catalog=db.Values.Where(x=>x.Price>0).ToArray();
   Caption(d,"Scan screenshot",18,9,290,41,18,ink,true);
   Caption(d,"Local processing    /    Check each side and Robux before replacing your draft.",319,9,723,41,11,muted);
   var picture=Place(d,new PictureBox{BackColor=panel,SizeMode=PictureBoxSizeMode.Zoom,Cursor=Cursors.Cross},18,108,534,365);
   var empty=Caption(picture,"Drop a screenshot here or paste with Ctrl + V\n\nInclude trade labels and readable item names.",15,87,504,175,12,muted,true);empty.TextAlign=ContentAlignment.MiddleCenter;
   var statusScan=Caption(d,"No image leaves your device. USD is excluded.",18,525,535,80,10,muted);
   var layout=Place(d,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},329,65,223,29);
   layout.Items.AddRange(new[]{"Auto layout","Give left / get right","Give top / get below"});layout.SelectedIndex=0;
   var slots=new TextBox[8];var cash=new NumericUpDown[2];var matches=new Item[8];
   var suggestionsScan=Place(d,new ListBox{IntegralHeight=false,BorderStyle=BorderStyle.FixedSingle},570,360,470,117);
   int active=0;bool writing=false;int version=0;Bitmap photo=null;List<ScanWord> words=null;
   var apply=Act(d,"Analyze trade",831,552,211,44,()=>{});apply.Name="ApplyScan";apply.Enabled=false;apply.BackColor=mint;apply.ForeColor=bg;
   Action validate=()=>{apply.Enabled=matches.Take(4).Any(x=>x!=null)&&matches.Skip(4).Any(x=>x!=null)&&Enumerable.Range(0,8).All(i=>matches[i]!=null||String.IsNullOrWhiteSpace(slots[i].Text));};
   Action<int,Item> set=(i,x)=>{writing=true;slots[i].Text=x==null?"":x.name;matches[i]=x;slots[i].ForeColor=themes[3][3];writing=false;};
   Action<int> select=i=>{
    active=i;for(int j=0;j<8;j++)slots[j].BackColor=themes[3][i==j?9:10];
    suggestionsScan.Items.Clear();if(slots[i].Text.Trim().Length>0)suggestionsScan.Items.AddRange(Item.Find(catalog,slots[i].Text).Take(40).ToArray());
   };
   Action choose=()=>{var x=suggestionsScan.SelectedItem as Item;if(x!=null){set(active,x);validate();}};
   suggestionsScan.MouseClick+=(s,e)=>choose();
   suggestionsScan.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter)choose();};
   for(int side=0;side<2;side++){
    int x=570+side*240;
    Caption(d,side==0?"You give":"You receive",x,55,228,41,14,ink,true);
    for(int j=0;j<4;j++){
     int i=side*4+j;
     var input=slots[i]=Place(d,new TextBox{BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",11),MaxLength=200,AccessibleName=(side==0?"Give ":"Receive ")+(j+1)},x,110+j*39,226,30);
     input.GotFocus+=(s,e)=>select(i);
     input.TextChanged+=(s,e)=>{if(writing)return;select(i);matches[i]=catalog.FirstOrDefault(a=>a.id==input.Text.Trim()||String.Equals(input.Text.Trim(),a.name,StringComparison.OrdinalIgnoreCase));input.ForeColor=themes[3][matches[i]==null?8:3];validate();};
     input.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter&&suggestionsScan.Items.Count>0){e.SuppressKeyPress=true;suggestionsScan.SelectedIndex=0;choose();}};
    }
    Caption(d,"Robux",x,263,66,31,10,muted,true);cash[side]=Place(d,new NumericUpDown{Maximum=1000000000,ThousandsSeparator=true},x+70,266,156,28);
   }
   Caption(d,"Edit a slot and pick a match below. Clear extra slots.",570,313,472,39,10,muted);
   Caption(d,"Drag a box around one item picture to match it to loaded thumbnails.",18,475,536,45,10,muted);
   Caption(d,"Confirm quantities, side order and gross Robux amounts.\nAnalyze replaces the current draft and resets USD.",570,479,474,64,10,muted);
   var swapScan=Act(d,"Swap sides",570,553,129,42,()=>{for(int j=0;j<4;j++){var x=matches[j];set(j,matches[4+j]);set(4+j,x);}var v=cash[0].Value;cash[0].Value=cash[1].Value;cash[1].Value=v;validate();});
   Act(d,"Cancel",708,553,112,42,()=>d.Close());
   apply.Click+=(s,e)=>{
    if(!apply.Enabled)return;
    var draft=new SavedOffer{give=matches.Take(4).Where(x=>x!=null).Select(x=>x.id).ToArray(),take=matches.Skip(4).Where(x=>x!=null).Select(x=>x.id).ToArray(),money=new[]{cash[0].Value,0m,cash[1].Value,0m}};
    if(draft.Reprice(db)==null){statusScan.Text="Prices changed. Reopen the scanner to refresh.";return;}
    RecallOffer(draft);d.DialogResult=DialogResult.OK;
   };
   Action parse=()=>{
    if(words==null||photo==null)return;
    var result=TradeScan.Parse(words,catalog,photo.Width,photo.Height,layout.SelectedIndex);
    for(int j=0;j<8;j++)set(j,result.sides[j/4].ElementAtOrDefault(j%4));
    cash[0].Value=result.cash[0];cash[1].Value=result.cash[1];select(0);validate();
    int n=matches.Count(a=>a!=null);
    statusScan.Text=(result.stacked?"Stacked":"Side by side")+(result.reverse?" (reversed)":"")+"    /    "+n+" suggested items\n"+(result.overflow?"Extra matches found. Check the first four on each side.":n==0?"No names matched. Try a clearer crop or select items manually.":"Check all matches. Changing layout resets edits.");
   };
   layout.SelectedIndexChanged+=(s,e)=>parse();
   Func<Image,string,Task> load=async(image,path)=>{
    int token=++version;
    try{
     statusScan.Text="Reading screenshot locally...";swapScan.Enabled=false;layout.Enabled=false;words=null;picture.Image=null;if(photo!=null){photo.Dispose();photo=null;}empty.Show();
     for(int j=0;j<8;j++){set(j,null);slots[j].Enabled=false;}cash[0].Value=cash[1].Value=0;validate();suggestionsScan.Items.Clear();
     Bitmap next;
     if(image!=null)next=TradeScan.Prepare(image);else{
      if(path==null||new FileInfo(path).Length>25000000)throw new InvalidDataException("Choose a screenshot under 25 MB.");
#if WINDOWS_OCR
      if(Path.GetExtension(path).ToLowerInvariant()==".webp"){using(var web=await TradeScan.Webp(File.ReadAllBytes(path)))next=TradeScan.Prepare(web);}
      else
#endif
      using(var src=Image.FromFile(path))next=TradeScan.Prepare(src);
     }
     if(d.IsDisposed||token!=version){next.Dispose();return;}
     picture.Image=next;photo=next;empty.Hide();
     var found=await TradeScan.Read(new Bitmap(photo));
     if(d.IsDisposed||token!=version)return;
     words=found;parse();
    }catch(Exception ex){
     if(d.IsDisposed||token!=version)return;
     statusScan.Text=ex is InvalidDataException?ex.Message:
#if WINDOWS_OCR
      "Could not read this image. Try PNG or JPEG and check your Windows OCR language. You can fill the slots manually.";
#else
      Environment.OSVersion.Platform==PlatformID.Unix?"Use PNG or JPEG. Install Tesseract with English data for automatic OCR.":"Text detection is unavailable on Mac. Select items manually or drag over pictures to match loaded thumbnails.";
#endif
    }finally{if(!d.IsDisposed&&token==version){layout.Enabled=true;swapScan.Enabled=true;foreach(var field in slots)field.Enabled=true;}}
   };
   Action paste=async()=>{try{using(var img=Clipboard.GetImage()){if(img!=null)await load(img,null);else statusScan.Text="Copy an image to the clipboard first.";}}catch{statusScan.Text="Clipboard unavailable. Try opening a file.";}}; 
   Act(d,"Open image",18,58,142,37,async()=>{using(var pick=new OpenFileDialog{Filter="Screenshots|*.png;*.jpg;*.jpeg;*.bmp"})if(pick.ShowDialog(d)==DialogResult.OK)await load(null,pick.FileName);});
   Act(d,"Paste   Ctrl + V",169,58,151,37,paste);
   d.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)d.Close();else if(e.Control&&e.KeyCode==Keys.V&&Clipboard.ContainsImage()){e.SuppressKeyPress=true;paste();}};
   d.DragEnter+=ScanDrag;d.DragDrop+=(s,e)=>DropScan(e,async(a,f)=>await load(a,f));
   Point origin=Point.Empty;Rectangle rect=Rectangle.Empty;bool drag=false;
   picture.MouseDown+=(s,e)=>{if(photo==null||!layout.Enabled)return;origin=e.Location;drag=true;};
   picture.MouseMove+=(s,e)=>{if(!drag)return;rect=Rectangle.FromLTRB(Math.Min(origin.X,e.X),Math.Min(origin.Y,e.Y),Math.Max(origin.X,e.X),Math.Max(origin.Y,e.Y));picture.Invalidate();};
   picture.Paint+=(s,e)=>{if(drag)e.Graphics.DrawRectangle(Pens.DeepSkyBlue,rect);};
   picture.MouseUp+=(s,e)=>{
    if(!drag||photo==null)return;drag=false;picture.Invalidate();
    double scale=Math.Min(picture.Width/(double)photo.Width,picture.Height/(double)photo.Height);
    var crop=new Rectangle((int)((rect.X-(picture.Width-photo.Width*scale)/2)/scale),(int)((rect.Y-(picture.Height-photo.Height*scale)/2)/scale),(int)(rect.Width/scale),(int)(rect.Height/scale));rect=Rectangle.Empty;
    crop.Intersect(new Rectangle(Point.Empty,photo.Size));if(crop.Width<15||crop.Height<15)return;
    using(var part=photo.Clone(crop,System.Drawing.Imaging.PixelFormat.Format32bppArgb)){
     var x=TradeScan.Match(part,catalog);if(x!=null){set(active,x);select(active);validate();}
     statusScan.Text=x==null?"No close match in loaded thumbnails. Enter the name manually.":"Possible image match for "+(active<4?"give":"receive")+" slot "+(active%4+1)+"   /   "+x.name+". Verify before analyzing.";
    }
   };
   PaintTree(d,themes[3]);select(0);
   d.Shown+=async(s,e)=>{if(file!=null||start!=null)await load(start,file);};
   d.FormClosed+=(s,e)=>{version++;picture.Image=null;if(photo!=null)photo.Dispose();};
   d.ShowDialog(this);
  }
 }
}

