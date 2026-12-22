using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
partial class Mini {
 // Playback is built from the same walking poses used by the desktop window.
 void MotionSample(){
  string page=File.ReadAllText("review-template.html",Encoding.UTF8);
  var cards=new StringBuilder();
  outside=true;
  for(int i=0;i<16;i++){
   Pick(i);tick=until;cycle=periods[i];facing=1;
   using(Bitmap sheet=new Bitmap(8*122,4*128))
   using(Graphics g=Graphics.FromImage(sheet))
   using(MemoryStream encoded=new MemoryStream()){
    for(int n=0;n<32;n++){
     double pos=n*(double)cycle/32;
     hop=(int)pos;fraction=pos-hop;
     using(Bitmap cel=Render(2)){
      cel.MakeTransparent(Color.Magenta);
      g.DrawImageUnscaled(cel,(n%8)*122,(n/8)*128);
     }
    }
    sheet.Save(encoded,ImageFormat.Png);
    cards.AppendFormat("<figure><canvas width='228' height='134' data-ms='{0}' data-stride='{1}' data-kind='{2}'></canvas><figcaption>{3}</figcaption><img hidden src='data:image/png;base64,{4}'></figure>",cycle*50,strides[i],(int)gait[i],names[i],Convert.ToBase64String(encoded.ToArray()));
   }
  }
  File.WriteAllText("walks.html",page.Replace("<!--cards-->",cards.ToString()),Encoding.UTF8);
 }
}
