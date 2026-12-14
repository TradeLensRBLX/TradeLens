using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
class BuildIcon {
 static PointF[] Points(string coords){return coords.Split(' ').Select(s=>s.Split(',')).Select(p=>new PointF(float.Parse(p[0]),float.Parse(p[1]))).ToArray();}
 static void Main(){
 int[] sizes={16,20,24,32,40,48,64,96,128,256};
 using(var file=new BinaryWriter(File.Create("TradeLens.ico"))){
 file.Write((short)0);file.Write((short)1);file.Write((short)sizes.Length);
 int offset=6+16*sizes.Length;
 foreach(int n in sizes){
 using(var src=new Bitmap(1680,1680))using(var g=Graphics.FromImage(src))using(var bmp=new Bitmap(n,n))using(var stream=new MemoryStream()){
 g.ScaleTransform(4,4);g.SmoothingMode=SmoothingMode.AntiAlias;
 var white=Color.FromArgb(230,230,229);
 using(var b=new SolidBrush(white))using(var pen=new Pen(white,Math.Max(4,310f/n))){
 pen.LineJoin=LineJoin.Miter;
 var outline=Points("47,303 71,258 69,79 148,66 159,68 160,109 229,112 231,118 231,239 255,239 319,248 320,75 341,74 375,92 374,274 386,296 372,319 329,341 230,353 123,346 61,326");
 g.FillPolygon(Brushes.Black,outline);g.DrawPolygon(pen,outline);
 g.DrawLines(pen,Points("160,109 135,108 120,114 121,298"));
 g.DrawLines(pen,Points("231,239 231,299"));
 g.DrawLines(pen,Points("87,277 93,281 121,289"));
 g.DrawLines(pen,Points("231,298 314,292 343,275"));
 g.DrawLines(pen,Points("231,289 246,289 284,294"));
 g.FillPolygon(b,Points("135,199 217,203 217,213 135,209"));
 int[] xs={205,177,150,146,178,208,146,178,208},ys={139,160,184,229,230,233,262,263,266};
 for(int i=0;i<xs.Length;i++){
 double radius=Math.Max(i<3?9.8:8.3,190.0/n);
 g.FillPolygon(b,Enumerable.Range(0,8).Select(k=>new PointF(xs[i]+(float)(radius*Math.Cos(k*Math.PI/4)),ys[i]+(float)(radius*Math.Sin(k*Math.PI/4)))).ToArray());
 }
 }
 using(var small=Graphics.FromImage(bmp)){small.InterpolationMode=InterpolationMode.HighQualityBicubic;small.PixelOffsetMode=PixelOffsetMode.HighQuality;small.DrawImage(src,0,0,n,n);}
 bmp.Save(stream,ImageFormat.Png);
 if(n==256)bmp.Save("icon-preview.png",ImageFormat.Png);
 file.Write((byte)n);file.Write((byte)n);file.Write((short)0);file.Write((short)1);file.Write((short)32);file.Write((int)stream.Length);file.Write(offset);
 long back=file.BaseStream.Position;file.BaseStream.Position=offset;file.Write(stream.ToArray());offset+=(int)stream.Length;file.BaseStream.Position=back;
 }
 }
 }
 }
}
