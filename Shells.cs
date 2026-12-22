using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;

partial class Mini {
 // Outer edges and LCD bounds in the approved five-column concept sheets.
 // left, right (including charm), LCD left, LCD right, top of icon row
 static readonly int[,] devices={
  {9,323,65,254,288},{314,623,370,555,288},{618,925,673,859,288},
  {924,1224,977,1162,288},{1227,1535,1279,1467,288},
  {17,327,74,255,288},{318,622,375,556,288},{617,922,675,855,288},
  {915,1210,974,1156,288},{1214,1519,1274,1455,288},
  {24,329,80,258,289},{319,623,378,556,289},{619,921,677,855,289},
  {916,1214,974,1154,289},{1214,1526,1270,1452,289}
 };
 Bitmap skin,showcase;
 void SetShell(Bitmap atlas,int k){
  int l=devices[k,0],r=devices[k,1],cx=(devices[k,2]+devices[k,3])/2;
  int y0=23,y1=k<5?410:404;
  using(Bitmap tile=atlas.Clone(new Rectangle(l,y0,r-l,y1-y0),System.Drawing.Imaging.PixelFormat.Format32bppArgb)){
   int w=tile.Width,h=tile.Height;
   // Remove exterior grid paper, including the hole inside the hanger.
   var queue=new Queue<Point>();
   for(int x=0;x<w;x++){queue.Enqueue(new Point(x,0));queue.Enqueue(new Point(x,h-1));}
   for(int y=0;y<h;y++){queue.Enqueue(new Point(0,y));queue.Enqueue(new Point(w-1,y));}
   while(queue.Count>0){
    var p=queue.Dequeue();int x=p.X,y=p.Y;
    if(x<0||x>=w||y<0||y>=h)continue;
    Color c=tile.GetPixel(x,y);
    if(c.A==0||c.R<209||c.G<195||c.B<165)continue;
    tile.SetPixel(x,y,Color.Transparent);
    queue.Enqueue(new Point(x-1,y));queue.Enqueue(new Point(x+1,y));
    queue.Enqueue(new Point(x,y-1));queue.Enqueue(new Point(x,y+1));
   }
   // Retain the contiguous casing, including the beaded chain.
   bool[,] seen=new bool[w,h];queue.Enqueue(new Point(cx-l,200));
   while(queue.Count>0){
    var z=queue.Dequeue();int x=z.X,y=z.Y;
    if(x<0||x>=w||y<0||y>=h||seen[x,y]||tile.GetPixel(x,y).A==0)continue;
    seen[x,y]=true;
    for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)queue.Enqueue(new Point(x+i,y+j));
   }
   for(int x=0;x<w;x++)for(int y=0;y<h;y++)if(!seen[x,y])tile.SetPixel(x,y,Color.Transparent);
   int dh=k<5?493:500,dw=(int)Math.Round(w*(double)dh/h);
   int xx=212-(int)Math.Round((cx-l)*(double)dw/w);
   showcase=new Bitmap(W,H);
   using(Graphics g=Graphics.FromImage(showcase)){
    g.InterpolationMode=InterpolationMode.NearestNeighbor;
    g.PixelOffsetMode=PixelOffsetMode.Half;
    g.DrawImage(tile,xx,0,dw,dh);
   }
   skin=(Bitmap)showcase.Clone();
   // Preserve the original bezel, hearts and icons. Replace only the occupied
   // play area with the cleaned room while another pose is active.
   int x1=xx+(int)Math.Round((devices[k,2]-l)*(double)dw/w);
   int x2=xx+(int)Math.Round((devices[k,3]-l)*(double)dw/w);
   int top=(int)Math.Round(((k<5?172:161)-y0)*(double)dh/h);
   int bottom=(int)Math.Round((devices[k,4]-y0)*(double)dh/h);
   using(Graphics g=Graphics.FromImage(skin)){
    g.InterpolationMode=InterpolationMode.NearestNeighbor;
    g.PixelOffsetMode=PixelOffsetMode.Half;
    g.DrawImage(room,Rectangle.FromLTRB(x1,top,x2,bottom),Rectangle.FromLTRB(85,173,339,347),GraphicsUnit.Pixel);
   }
  }
 }
 void ShellPreview(){
  using(Bitmap grid=new Bitmap(4*314,4*333))
  using(Graphics g=Graphics.FromImage(grid)){
   g.Clear(Color.FromArgb(180,211,210));
   for(int id=0;id<16;id++){
    Pick(id);Care(5);
    using(Bitmap shot=Render(2)){shot.MakeTransparent(Color.Magenta);g.DrawImageUnscaled(shot,(id%4)*314,id/4*333);}
   }
   grid.Save("shells.png");
  }
 }
}

