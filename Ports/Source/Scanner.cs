using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
#if WINDOWS_OCR
using Windows.Media.Ocr;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;
using Windows.Foundation;
#endif
class ScanWord {
 public string text;
 public int x,y,w,h;
 public ScanWord(string value,int left,int top,int width,int height){text=value;x=left;y=top;w=width;h=height;}
}
class TradeScan {
 public List<Item>[] sides={new List<Item>(),new List<Item>()};
 public int[] cash=new int[2];
 public bool stacked,reverse,overflow;
 public static string Key(string s){return Item.Simple(s);}
 public static TradeScan Parse(List<ScanWord> words,Item[] catalog,int width,int height,int layout){
  var result=new TradeScan();
  var give=words.FirstOrDefault(a=>Regex.IsMatch(Key(a.text),"^(give|giving|offer|offering|send|sending)$"));
  var get=words.FirstOrDefault(a=>Regex.IsMatch(Key(a.text),"^(receive|receiving|get|getting|request|requested|requesting)$"));
  bool both=give!=null&&get!=null;
  bool vertical=layout==2||layout==0&&(both?Math.Abs(give.y-get.y)>Math.Abs(give.x-get.x):height>width);
  result.stacked=vertical;
  result.reverse=layout==0&&both&&(vertical?give.y>get.y:give.x>get.x);
  int cut=vertical?(layout==0&&both?Math.Max(give.y,get.y)-4:height/2):width/2;
  var lookup=new Dictionary<string,Item>();
  var conflicts=new HashSet<string>();
  foreach(var x in catalog.Where(a=>a.Price>0)){
   string name=Key(x.name);
   string abbrev=x.key!=null&&x.key.Length>x.name.Length?x.key.Substring(x.name.Length).Trim().Split(' ').First():"";
   foreach(var key in new[]{name,x.id,Key(abbrev),name.Length>14?name.Substring(0,14):""}){
    if(key.Length<3||key.Length>128||key.All(Char.IsDigit)&&key!=x.id||key==x.id&&key.Length<6)continue;
    if(lookup.ContainsKey(key)&&lookup[key]!=x)conflicts.Add(key);else lookup[key]=x;
   }
  }
  foreach(string k in conflicts)lookup.Remove(k);
  for(int side=0;side<2;side++){
   int area=result.reverse?1-side:side;
   var part=words.Where(a=>(vertical?a.y+a.h/2:a.x+a.w/2)<cut?area==0:area==1).OrderBy(a=>a.y+a.h/2).ToArray();
   var lines=new List<List<ScanWord>>();
   foreach(var a in part){
    var line=lines.LastOrDefault();
    if(line==null||Math.Abs(a.y+a.h/2-line[0].y-line[0].h/2)>Math.Max(a.h,line[0].h)*.60)lines.Add(line=new List<ScanWord>());
    line.Add(a);
   }
   var groups=new List<List<ScanWord>>();
   foreach(var line in lines){
    ScanWord last=null;
    foreach(var a in line.OrderBy(z=>z.x)){
     if(last==null||a.x-last.x-last.w>Math.Max(30,a.h*2))groups.Add(new List<ScanWord>());
     groups.Last().Add(a);last=a;
    }
   }
   var consumed=new HashSet<ScanWord>();
   foreach(var line in groups){
    string raw=String.Join(" ",line.Select(a=>a.text));
    var m=Regex.Match(raw,@"(?:\bRobux\b|R\$)\s*[:+]?\s*([0-9][0-9,]*)\b|\b([0-9][0-9,]*)\s+Robux\b",RegexOptions.IgnoreCase);
    int val;
    if(m.Success&&int.TryParse((m.Groups[1].Value+m.Groups[2].Value).Replace(",",""),out val)&&val<=1000000000)result.cash[side]=val;
    for(int j=0;j<line.Count;j++){
     if(consumed.Contains(line[j]))continue;
     var seq=line.Skip(j).Take(16).ToList();var first=line[0];
     var below=groups.FirstOrDefault(z=>z[0].y>first.y+first.h*.7&&z[0].y<first.y+first.h*2.7&&Math.Abs(z[0].x-first.x)<Math.Max(48,first.w));
     if(below!=null)seq.AddRange(below.Take(10));
     string k="";Item hit=null;int length=0;
     for(int n=0;n<seq.Count;n++){
      if(consumed.Contains(seq[n]))break;
      var word=Key(seq[n].text);if(word=="")break;k+=word;
      Item match;
      if(lookup.TryGetValue(k,out match)&&!Regex.IsMatch(k,"^(value|rap|you|your|items|give|receive|robux|total|trade|add|the|and|net|usd|for|offer|send|get|win|loss|demand|price)$")){
       if(k==match.id&&(n>0||raw.Contains("Robux")||seq[n].text.Contains(",")))continue;
       hit=match;length=n+1;
      }
     }
     if(hit!=null){
      foreach(var token in seq.Take(length))consumed.Add(token);
      if(result.sides[side].Count<4)result.sides[side].Add(hit);else result.overflow=true;
     }
    }
   }
  }
  return result;
 }
#if WINDOWS_OCR
 static async Task<T> Wait<T>(IAsyncOperation<T> op){
  for(int i=0;op.Status==AsyncStatus.Started;i++){if(i>1500){op.Cancel();throw new TimeoutException();}await Task.Delay(12);}
  return op.GetResults();
 }
 static async Task<InMemoryRandomAccessStream> Stream(byte[] bytes){
  var s=new InMemoryRandomAccessStream();
  using(var w=new DataWriter(s)){w.WriteBytes(bytes);await Wait<uint>(w.StoreAsync());w.DetachStream();}
  s.Seek(0);return s;
 }
 public static async Task<Bitmap> Webp(byte[] bytes){
  using(var s=await Stream(bytes)){
   var d=await Wait(BitmapDecoder.CreateAsync(s));SizeLimit(d.PixelWidth,d.PixelHeight);
   var pixels=await Wait(d.GetPixelDataAsync(BitmapPixelFormat.Bgra8,BitmapAlphaMode.Ignore,new BitmapTransform(),ExifOrientationMode.IgnoreExifOrientation,ColorManagementMode.DoNotColorManage));
   var b=new Bitmap((int)d.PixelWidth,(int)d.PixelHeight,PixelFormat.Format32bppRgb);
   var data=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.WriteOnly,b.PixelFormat);
   try{System.Runtime.InteropServices.Marshal.Copy(pixels.DetachPixelData(),0,data.Scan0,b.Width*b.Height*4);}finally{b.UnlockBits(data);}return b;
  }
 }
 static async Task<List<ScanWord>> Native(Bitmap b){
  var engine=OcrEngine.TryCreateFromUserProfileLanguages();
  if(engine==null)throw new Exception("Enable an OCR language in Windows or enter the items below.");
  using(var buffer=new MemoryStream()){
   b.Save(buffer,ImageFormat.Png);
   using(var s=await Stream(buffer.ToArray())){
    var decoder=await Wait(BitmapDecoder.CreateAsync(s));
    using(var image=await Wait(decoder.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8,BitmapAlphaMode.Ignore))){
     var output=await Wait(engine.RecognizeAsync(image));var list=new List<ScanWord>();
     foreach(var line in output.Lines)foreach(var word in line.Words){var r=word.BoundingRect;list.Add(new ScanWord(word.Text,(int)r.X,(int)r.Y,(int)r.Width,(int)r.Height));}
     return list;
    }
   }
  }
 }
#else
 static async Task<List<ScanWord>> Native(Bitmap b){
  if(Environment.OSVersion.Platform!=PlatformID.Unix)throw new PlatformNotSupportedException();
  using(var p=new System.Diagnostics.Process()){
   p.StartInfo=new System.Diagnostics.ProcessStartInfo("/usr/bin/tesseract","stdin stdout -l eng --psm 11 tsv"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};
   p.Start();var output=p.StandardOutput.ReadToEndAsync();var errors=p.StandardError.ReadToEndAsync();
   using(var input=p.StandardInput.BaseStream){using(var m=new MemoryStream()){b.Save(m,ImageFormat.Png);m.WriteTo(input);}}
   if(!p.WaitForExit(25000)){p.Kill();throw new TimeoutException();}
   await errors;if(p.ExitCode!=0)throw new IOException();
   var list=new List<ScanWord>();
   foreach(string row in (await output).Split('\n')){var col=row.Trim().Split('\t');if(col.Length==12&&col[0]=="5")list.Add(new ScanWord(col[11],int.Parse(col[6]),int.Parse(col[7]),int.Parse(col[8]),int.Parse(col[9])));}
   return list;
  }
 }
#endif
 public static void SizeLimit(long w,long h){if(w<4||h<4||w>12000||h>12000||w*h>25000000)throw new InvalidDataException("Choose a smaller screenshot (up to 25 megapixels).");}
 public static Bitmap Prepare(Image source){
  SizeLimit(source.Width,source.Height);
  double scale=Math.Min(2,3200.0/Math.Max(source.Width,source.Height));
  var b=new Bitmap(Math.Max(1,(int)(source.Width*scale)),Math.Max(1,(int)(source.Height*scale)));
  using(var g=Graphics.FromImage(b)){g.Clear(Color.White);g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.DrawImage(source,0,0,b.Width,b.Height);}return b;
 }
 public static Task<List<ScanWord>> Read(Bitmap image){return Task.Run(async()=>{using(image)return await Native(image);});}
 public static int[] Shape(Image image,Color bg){
  using(var b=new Bitmap(24,24)){
   using(var g=Graphics.FromImage(b)){g.Clear(bg);g.DrawImage(image,0,0,24,24);}
   var v=new List<int>();
   for(int y=1;y<23;y++)for(int x=1;x<23;x++){var c=b.GetPixel(x,y);v.Add(c.R);v.Add(c.G);v.Add(c.B);}
   return v.ToArray();
  }
 }
 public static Item Match(Bitmap crop,IEnumerable<Item> catalog){
  var bg=crop.GetPixel(0,0);var target=Shape(crop,bg);double best=double.MaxValue;Item pick=null;
  foreach(var a in catalog){
   var img=Thumbs.Get(a.id);if(img==Thumbs.blank||a.Price<=0)continue;
   var v=Shape(img,bg);double sum=0;
   for(int j=0;j<v.Length;j++){int diff=v[j]-target[j];sum+=diff*diff;}
   if(sum<best){best=sum;pick=a;}
  }
  return best<target.Length*55*55?pick:null;
 }
}
