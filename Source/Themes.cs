using System;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Globalization;

class Palette {
 public static readonly string[] Names={"Graphite","Midnight","Amethyst","Evergreen","Ember","Cherry","Lagoon","Gold","Glacier","Paper"};
 static readonly string[] swatches={
 "17181C 1E2024 25282D ECF1F9 A0A7B2 77B9FF 6FDD75 FF6064 FFC77E 2F4156",
 "090F21 101B34 1D2B47 EEF5FF A0B4D6 79A4FF 58DFB1 FF7793 FFD080 294577",
 "170F24 241833 332342 F9F2FF C2ACD8 CBA1FF 62E4C3 FF8195 F1C477 553676",
 "0A1915 102720 19372E E5FFF4 9AC5B4 64E8AD 93EE73 FF8277 F3CE74 245744",
 "201410 30201B 402C24 FFF2E8 D7B3A4 FF995E A8DF80 FF7878 FFD572 643D29",
 "1B1018 2D1924 402332 FFF1F5 DAB0C2 FF8DB4 84E5C2 FF707A F7CA85 68304C",
 "061B23 0D2A34 153E48 E4FCFF 9CC8CF 55E4EF 86F3A0 FF8A91 FBD784 1B5566",
 "181710 26231A 373224 FFF8DF C8BFA2 F6CB63 9DE683 FF8273 FFA769 564829",
 "EAF0F8 FFFFFF E0EAF7 112944 475F7B 125DB0 087646 B72747 986000 C8DDF5",
 "F5F1E9 FFFDF7 EDE7D9 322A23 6C5F51 8B391C 247145 B22530 925300 EBD6C2"};
 public static readonly string[] Labels={"Background","Cards","Buttons","Text","Secondary text","Accent","Gains","Losses","Warnings","Selection","Input fields","Borders","Table headers","Accent text","Value line","RAP line","Copies line","Chart background"};
 public Color[] c;
 public Color this[int i]{get{return c[i];}set{c[i]=value;}}
 public static Color Parse(string hex){return Color.FromArgb(255,int.Parse(hex.Substring(0,2),NumberStyles.HexNumber),int.Parse(hex.Substring(2,2),NumberStyles.HexNumber),int.Parse(hex.Substring(4,2),NumberStyles.HexNumber));}
 public static string Hex(Color v){return (v.ToArgb()&0xffffff).ToString("X6");}
 public static Color Contrast(Color v){return v.R*299+v.G*587+v.B*114>144000?Color.FromArgb(16,18,22):Color.White;}
 public Palette(int n){
  var a=swatches[n].Split(' ').Select(Parse).ToList();
  a.Add(a[2]);a.Add(Color.FromArgb((a[1].R*4+a[4].R)/5,(a[1].G*4+a[4].G)/5,(a[1].B*4+a[4].B)/5));
  a.Add(a[2]);a.Add(Contrast(a[5]));a.Add(a[5]);a.Add(a[6]);a.Add(a[8]);a.Add(a[1]);c=a.ToArray();
 }
 public Palette Copy(){return new Palette(0){c=(Color[])c.Clone()};}
 public string Encode(){return String.Join(" ",c.Select(Hex));}
 public static Palette Decode(string line){
  var t=line.Split(' ');if(t.Length!=Labels.Length||t.Any(v=>v.Length!=6))throw new FormatException();
  return new Palette(0){c=t.Select(Parse).ToArray()};
 }
}
partial class TradeLens {
 static readonly string[] areas={"Header","Planner","Item Search","Trade Assistant","Discord","Webhooks","Themes","Market"};
 Palette[] themes=areas.Select(n=>new Palette(0)).ToArray();
 Palette[] custom=areas.Select(n=>new Palette(0)).ToArray();
 Palette[] before;
 Panel themePage;Button themeTab;ComboBox themeScope;Label themeMessage;
 Button[] chips=new Button[Palette.Labels.Length],presets=new Button[10];
 TextBox[] codes=new TextBox[Palette.Labels.Length];
 Panel[] samples=new Panel[10];
 bool styling;string themePath{get{return Path.Combine(folder,"themes-v1.txt");}}
 int Target{get{return themeScope.SelectedIndex-1;}}
 IEnumerable<int> Scope(){return Target<0?Enumerable.Range(0,areas.Length):new[]{Target};}
 class StyleRecord{public int fg,bg;}
 ConditionalWeakTable<Control,StyleRecord> originals=new ConditionalWeakTable<Control,StyleRecord>();
 int Role(Color color){
  Color[] sourceColors={bg,panel,tile,ink,muted,mint,green,red,amber};
  for(int i=0;i<sourceColors.Length;i++)if(color.ToArgb()==sourceColors[i].ToArgb())return i;
  if(color==Color.LightSteelBlue)return 4;return 3;
 }
 void PaintTree(Control root,Palette p){
  var chart=root as ProfileView;
  if(chart!=null){chart.SetPalette(p);return;}
  if(root is DataGridView){
   var g=(DataGridView)root;g.BackgroundColor=p[1];g.GridColor=p[11];
   var d=g.DefaultCellStyle;d.BackColor=p[1];d.ForeColor=p[3];d.SelectionBackColor=p[9];d.SelectionForeColor=Palette.Contrast(p[9]);
   d=g.ColumnHeadersDefaultCellStyle;d.BackColor=d.SelectionBackColor=p[12];d.ForeColor=d.SelectionForeColor=p[4];
   foreach(DataGridViewLinkColumn col in g.Columns.OfType<DataGridViewLinkColumn>()){col.LinkColor=p[5];col.ActiveLinkColor=p[3];}
   foreach(DataGridViewRow row in g.Rows){
    if(row.Tag is Item&&((Item)row.Tag).projected)row.DefaultCellStyle.ForeColor=p[8];
    if(g==targets&&row.Tag==null){row.DefaultCellStyle.BackColor=p[12];var s=Convert.ToString(row.Cells[0].Value);row.DefaultCellStyle.ForeColor=s.Contains("+")?p[6]:s.Contains("-")?p[7]:p[3];}
   }
   return;
  }
  var r=originals.GetValue(root,c=>new StyleRecord{fg=Role(c.ForeColor),bg=Role(c.BackColor)});
  if(root is Button){
   Button b=(Button)root;bool primary=r.bg==5;
   b.BackColor=p[b.Name=="CommunityInvite"?1:primary?5:2];b.ForeColor=p[primary?13:r.fg];b.FlatAppearance.BorderColor=p[11];
  }else if(root is TextBoxBase||root is NumericUpDown||root is ComboBox||root is ListBox){
   root.BackColor=p[root==reasons?1:10];root.ForeColor=p[3];return;
  }else if(root is Panel||root is Form||root is PictureBox){
   root.BackColor=p[root is Form?0:r.bg];root.ForeColor=p[3];
  }else if(root is Label||root is CheckBox){
   root.ForeColor=p[r.fg];root.BackColor=Color.Transparent;
  }
  foreach(Control child in root.Controls)PaintTree(child,p);
 }
 void HeaderColors(string tab){
  if(themePage==null)return;
  if(home!=null){home.Visible=tab=="Home";insight.Visible=tab=="Insights";}
  studio.Visible=tab=="Trade Builder";reports12.Visible=tab=="Reports";
  themePage.Visible=tab=="Themes";marketPage.Visible=tab=="Market";toolsPage.Visible=tab=="Tools";
  var p=themes[0];BackColor=p[0];ForeColor=p[3];
  foreach(Control c in Controls){
   if(c is Panel)continue;
   if(c is Button){
    bool active=c.Text==tab;c.BackColor=p[active?5:2];c.ForeColor=p[active?13:3];
   }else{c.BackColor=p[0];c.ForeColor=p[4];}
  }
  ColorRail();
 }
 void StyleAll(){
  if(themePage==null||styling)return;
  styling=true;
  try{
   Panel[] pages={planner,catalog,assistant,discordView,hooks,themePage,marketPage};
   for(int i=0;i<pages.Length;i++)PaintTree(pages[i],themes[i+1]);
   PaintTree(studio,themes[3]);PaintTree(reports12,themes[1]);StyleMarket();StyleTools();HeaderColors(activeTab);EvaluateTrade();UpdatePreview();RefreshEditor();Invalidate(true);
  }finally{styling=false;}
 }
 void SaveTheme(){
  try{
   Directory.CreateDirectory(folder);
   File.WriteAllLines(themePath,themes.Concat(custom).Select(x=>x.Encode()));
   themeMessage.Text="Saved on this PC";
  }catch{themeMessage.Text="Changes apply for this session only.";}
 }
 void LoadTheme(){
  if(File.Exists(themePath))try{
   var lines=File.ReadAllLines(themePath).Select(Palette.Decode).ToArray();
   if(lines.Length==14)lines=lines.Take(7).Concat(new[]{lines[1].Copy()}).Concat(lines.Skip(7)).Concat(new[]{lines[8].Copy()}).ToArray();
   if(lines.Length!=themes.Length*2)throw new FormatException();
   themes=lines.Take(areas.Length).ToArray();custom=lines.Skip(areas.Length).ToArray();
  }catch{themeMessage.Text="Could not read saved colors. Using defaults.";}
  StyleAll();
 }
 protected override bool ProcessCmdKey(ref Message msg, Keys keyData){
  if(keyData==(Keys.Control|Keys.Shift|Keys.R)&&themeScope!=null){
   themeScope.SelectedIndex=0;
   ChangeTheme(0);
   return true;
  }
  return base.ProcessCmdKey(ref msg,keyData);
 }
 void ChangeTheme(int n){
  before=themes.Select(p=>p.Copy()).ToArray();
  foreach(int i in Scope())themes[i]=n<0?custom[i].Copy():new Palette(n);
  SaveTheme();StyleAll();
 }
 void ColorChange(int k,Color value){
  before=themes.Select(p=>p.Copy()).ToArray();
  foreach(int i in Scope()){
   themes[i][k]=value;
   if(k==5)themes[i][13]=Palette.Contrast(value);
   custom[i]=themes[i].Copy();
  }
  SaveTheme();StyleAll();
 }
 void UndoTheme(){
  if(before==null)return;
  var previous=themes;themes=before;before=previous;
  SaveTheme();StyleAll();
 }
 void OpenThemes(){
  PresenceTab("Themes");
  planner.Visible=catalog.Visible=assistant.Visible=discordView.Visible=hooks.Visible=false;
  HeaderColors("Themes");RefreshEditor();
 }
 void PickColor(int k){
  using(var d=new ColorDialog{FullOpen=true,Color=themes[Math.Max(Target,0)][k]})if(d.ShowDialog(this)==DialogResult.OK)ColorChange(k,d.Color);
 }
 void SetHex(int k){
  string s=codes[k].Text.Trim().TrimStart('#');
  if(s.Length==6){try{ColorChange(k,Palette.Parse(s));return;}catch(FormatException){}}
  themeMessage.Text="Use six hex digits, for example 77B9FF.";
 }
 void RefreshEditor(){
  var p=themes[6];var selected=themes[Math.Max(Target,0)];
  for(int j=0;j<10;j++){
   var palette=new Palette(j);var btn=presets[j];
   btn.BackColor=palette[1];btn.ForeColor=palette[3];btn.FlatAppearance.BorderSize=2;
   btn.FlatAppearance.BorderColor=Scope().All(i=>themes[i].Encode()==palette.Encode())?p[5]:p[11];
   int[] bars={0,2,5,6,7};
   for(int m=0;m<5;m++)samples[j].Controls[m].BackColor=palette[bars[m]];
  }
  for(int j=0;j<chips.Length;j++){
   var v=selected[j];bool mixed=Scope().Any(i=>themes[i][j]!=v);
   chips[j].BackColor=v;chips[j].ForeColor=Palette.Contrast(v);chips[j].Text=mixed?"±":"";
   chips[j].FlatAppearance.BorderColor=Palette.Contrast(v);
   codes[j].Text=mixed?"Mixed":"#"+Palette.Hex(v);
   bool enabled=j<14||Target==1||Target<0;
   codes[j].Enabled=chips[j].Enabled=enabled;
  }
 }
 void SetupThemes(){
  themePage=new Panel{Bounds=planner.Bounds,BackColor=bg,Anchor=wide|AnchorStyles.Bottom,Visible=false};
  Controls.Add(themePage);themePage.SendToBack();
  Caption(themePage,"Themes",22,6,234,46,19,ink,true);
  Caption(themePage,"Apply to",285,12,84,34,10,muted,true);
  themeScope=Place(themePage,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",11)},365,15,217,31);
  themeScope.Items.Add("Entire app");themeScope.Items.AddRange(areas);themeScope.SelectedIndex=0;
  Act(themePage,"My custom theme",606,10,179,36,()=>ChangeTheme(-1));
  Act(themePage,"Undo",795,10,104,36,UndoTheme);
  Act(themePage,"Reset to Graphite",909,10,199,36,()=>ChangeTheme(0));
  for(int i=0;i<10;i++){
   int n=i,x=22+i%5*219,y=62+i/5*72;
   var b=Act(themePage,Palette.Names[i],x,y,209,63,()=>ChangeTheme(n));
   b.TextAlign=ContentAlignment.TopCenter;b.Padding=new Padding(0,4,0,0);presets[i]=b;
   var strip=Place(b,new Panel{Enabled=false},14,36,180,13);samples[i]=strip;
   for(int j=0;j<5;j++)Place(strip,new Panel(),j*36,0,36,13);
  }
  var customCard=Place(themePage,new Panel{BackColor=panel},22,218,1086,328);
  Caption(customCard,"Custom colors",17,9,245,35,14,ink,true);
  Caption(customCard,"Click a swatch or enter a hex code and press Enter. Changes save automatically.",269,9,800,35,10,muted);
  for(int j=0;j<chips.Length;j++){
   int k=j,x=17+(j/6)*354,y=54+(j%6)*44;
   Caption(customCard,Palette.Labels[j],x,y,161,32,10,ink);
   chips[j]=Act(customCard,"",x+164,y,49,30,()=>PickColor(k));
   chips[j].AccessibleName=Palette.Labels[j];
   codes[j]=Place(customCard,new TextBox{MaxLength=7,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Consolas",11),TextAlign=HorizontalAlignment.Center},x+224,y+3,104,27);
   codes[j].AccessibleName=Palette.Labels[j]+" hex";
   codes[j].KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;SetHex(k);}};
  }
  Act(themePage,"Import theme",22,556,144,36,()=>ExchangeTheme(false));
  Act(themePage,"Export theme",176,556,144,36,()=>ExchangeTheme(true));
  Caption(themePage,"Theme files include colors for all tabs.",340,552,385,44,10,muted);
  themeMessage=Caption(themePage,"",734,552,375,44,10,mint,true);
  themeMessage.TextAlign=ContentAlignment.MiddleRight;
  themeScope.SelectedIndexChanged+=(s,e)=>RefreshEditor();
  LoadTheme();
 }
}
