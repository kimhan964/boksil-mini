using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

partial class Mini {
 static readonly string[] names={"토끼","수달","고양이","곰","햄스터","강아지","다람쥐","고슴도치","여우","라쿤","레서판다","판다","코알라","양","부엉이","펭귄"};
 static readonly string[] tricks={"당근 냠냠","조개 자랑","털실 굴리기","꿀단지 탐색","해바라기씨 냠냠","공을 향해 폴짝","도토리 안기","쿠션에서 낮잠","낙엽 잡기","사과 씻기","나뭇잎 잡기","대나무 냠냠","나무에 매달리기","꽃잎 낮잠","동화책 읽기","얼음 위 미끄럼"};
 // Order remapped from the companion's touch preferences.
 static readonly int[] likes={0,2,1,2,1,2,1,0,1,3,0,3,1,2,0,3};
 static readonly string[] parts={"머리","볼","배","발"};
 int species;
 Bitmap friend,signature;
 ToolStripMenuItem choose,trick,mode,walk,ballMenu;
 string dataRoot=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BoksilMini");
 // Trim to the actual silhouette, excluding the sheet's printed ground shadow.
 static Bitmap Cut(Bitmap sheet,int left,int right,int top,int bottom,out Point offset){
  using(Bitmap cut=sheet.Clone(Rectangle.FromLTRB(left,top,right,bottom),System.Drawing.Imaging.PixelFormat.Format32bppArgb)){
   // Flood only the cream paper; do not flood across light orange fur.
   var q=new System.Collections.Generic.Queue<Point>();
   q.Enqueue(Point.Empty);
   int width=cut.Width,height=cut.Height;
   while(q.Count>0){
    Point z=q.Dequeue();
    if(z.X<0||z.Y<0||z.X>=width||z.Y>=height)continue;
    Color c=cut.GetPixel(z.X,z.Y);
    
    if(c.A==0||c.R<206||c.G<179||c.B<151||c.B>c.R+3)continue;
    cut.SetPixel(z.X,z.Y,Color.Transparent);
    q.Enqueue(new Point(z.X+1,z.Y));q.Enqueue(new Point(z.X-1,z.Y));
    q.Enqueue(new Point(z.X,z.Y+1));q.Enqueue(new Point(z.X,z.Y-1));
   }
   if(left==602){for(int j=757;j<807;j++)for(int i=642;i<702;i++){Color z=sheet.GetPixel(i,j);if(i>=658&&i<685&&j>=764&&j<782||z.G<222||z.B<165)cut.SetPixel(i-left,j-top,z);}}
   if(top<500){
    // Retain only the connected body, not the greeting marks in the margins.
    bool[,] body=new bool[width,height];q.Enqueue(new Point(width/2,height/2));
    while(q.Count>0){
     Point z=q.Dequeue();int x=z.X,y=z.Y;
     if(x<0||y<0||x>=width||y>=height||body[x,y]||cut.GetPixel(x,y).A==0)continue;
     body[x,y]=true;
     for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)q.Enqueue(new Point(x+i,y+j));
    }
    for(int y=0;y<height;y++)for(int x=0;x<width;x++)if(!body[x,y])cut.SetPixel(x,y,Color.Transparent);
   }
   int x0=cut.Width,y0=cut.Height,x1=0,y1=0;
   for(int y=0;y<cut.Height;y++)for(int x=0;x<cut.Width;x++){
    if(cut.GetPixel(x,y).A==0)continue;
    x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);
   }
   if(top>500){for(int y=height-68;y<height;y++)for(int x=0;x<width;x++){Color p=cut.GetPixel(x,y);if(p.R>228&&p.G>=154&&p.B>=130&&p.G<195&&p.B<166&&p.A>0&&y>y1-14)cut.SetPixel(x,y,Color.Transparent);}}
   offset=new Point(left+x0,top+y0);return cut.Clone(Rectangle.FromLTRB(x0,y0,x1+1,y1+1),cut.PixelFormat);
  }
 }
 // Per-column crop bounds exclude adjacent tail and motion marks.
 static readonly int[,] standing={
  {46,279},{365,570},{657,864},{935,1153},{1240,1470},
  {38,277},{345,578},{630,852},{926,1154},{1232,1445},
  {66,263},{327,577},{620,881},{928,1173},{1240,1448}};
 static readonly int[,] special={
  {36,292},{340,605},{641,868},{930,1160},{1190,1525},
  {25,292},{330,590},{602,911},{927,1188},{1222,1524},
  {42,284},{320,619},{625,890},{910,1179},{1198,1511}};
 static readonly int[,] eyes={
  {158,543,216,535},{455,541,515,546},{759,542,816,535},{1043,545,1102,540},{1328,547,1389,542},
  {179,530,232,525},{483,540,535,531},{756,529,809,531},{1041,544,1100,538},{1337,529,1393,519},
  {151,536,212,527},{444,541,507,534},{717,533,778,524},{1018,539,1084,539},{1328,534,1397,534}};
 static Bitmap EyesClosed(Bitmap art,Bitmap src,int k,int left,int top){
  Bitmap b=(Bitmap)src.Clone();
  if(k==1||k==14)return b;
  int x0=left,y0=top;

  for(int i=0;i<2;i++){
   int x=eyes[k,i*2],y=eyes[k,i*2+1];
   int best=int.MinValue,bx=x,by=y;
   for(int v=y-19;v<=y+19;v++)for(int u=x-25;u<=x+25;u++){
    int score=0;
    for(int j=-12;j<=12;j+=2)for(int l=-12;l<=12;l+=2){
     int d=j*j+l*l;
     if(art.GetPixel(u+l,v+j).G<65)score+=d<=104?3:-2;
    }
    score-=Math.Abs(u-x)+Math.Abs(v-y);
    if(score>best){best=score;bx=u;by=v;}
   }
   Color fur=art.GetPixel(bx,by-14);
   if(k==8)fur=Color.FromArgb(88,80,81);
   if(k==10)fur=Color.FromArgb(102,70,68);
   for(int v=-13;v<=13;v++)for(int u=-13;u<=13;u++){
    if(u*u+v*v>176)continue;
    int px=bx+u-x0,py=by+v-y0;
    if(px>=0&&py>=0&&px<b.Width&&py<b.Height)b.SetPixel(px,py,Math.Abs(u)<11&&Math.Abs(v-(Math.Abs(u)>6?0:3))<=2?Color.FromArgb(40,21,22):fur);
   }
  }
  return b;
 }
 void Pick(int id,bool savePrevious=true){
  if(id!=species){
   if(savePrevious)SavePet();
   friend=signature=null;
   if(skin!=null){skin.Dispose();showcase.Dispose();skin=showcase=null;}
   species=id;
   if(id!=0){
    int k=id-1,row=k/5;
    using(Stream s=typeof(Mini).Assembly.GetManifestResourceStream("pets"+row+".png"))
    using(Bitmap art=new Bitmap(s)){
     SetShell(art,k);
     var drawings=Design(id,art);
     friend=drawings.stand;signature=drawings.special;
    }
   }
   path=Path.Combine(dataRoot,id==0?"rabbit.txt":"friend-"+id+".txt");
   ReadStats();
  }
  Text="복슬복슬 미니 · "+names[id];
  for(int k=0;k<16;k++)((ToolStripMenuItem)choose.DropDownItems[k]).Checked=k==id;
  choose.Text="단짝 선택   ·   "+names[id];
  trick.Text=tricks[id];
  if(savePrevious)SavePet();
  Care(5);
 }
 void ReadStats(){
  stats=new int[]{4,4,4};
  if(testing||!File.Exists(path))return;
  try{string[] data=File.ReadAllLines(path);for(int i=0;i<3&&i<data.Length;i++){int n;if(int.TryParse(data[i],out n)&&n>=0&&n<=5)stats[i]=n;}}
  catch(IOException){}catch(UnauthorizedAccessException){}
 }
 static readonly Color brown=Color.FromArgb(80,43,43);
 static void Tile(Graphics g,int x,int y,int size,string art,params Color[] palette){
  int col=0;
  foreach(char c in art){
   if(c=='/'){col=0;y+=size;continue;}
   if(c!='.')using(Brush b=new SolidBrush(palette[c-'0']))g.FillRectangle(b,x+col*size,y,size,size);
   col++;
  }
 }
 static void Note(Graphics g,int x,int y,Color color){
  Tile(g,x,y,3,"....000/..00110/..01100/..000../..0..../000..../010..../000....",brown,color);
 }
 static void Star(Graphics g,int x,int y){
  Tile(g,x,y,2,"...0.../...0.../..010../0011100/..010../...0.../...0...",Color.DarkOrange,Color.LemonChiffon);
 }
 static void Yarn(Graphics g,int x,int y,int k){
  Tile(g,x,y,3,"...00000.../..0111110../.012221310./01221333110/01113331110/01133311310/01333113310/01331133110/.011333110./..0111110../...00000...",brown,Color.LightCoral,Color.LemonChiffon,Color.Crimson);
  if(k%2==0)g.FillRectangle(Brushes.MistyRose,x+16,y+6,6,3);
  else g.FillRectangle(Brushes.MistyRose,x+6,y+17,3,6);
 }
 void Props(Graphics g,int a,int cx,int foot,int phase){
  int y=foot-39;
  if(a==6){
   Tile(g,cx-38,y-9,4,"0000000.....0000000/0111111000001111110/0122222111112222210/0122222220222222210/0123333220223333210/0122222220222222210/0123332220223332210/0122222220222222210/0111111110111111110/0000000111110000000/.......00000.......",brown,Color.LightCoral,Color.LemonChiffon,Color.Peru);
   if(phase%30<10)Star(g,cx+35,y-18);
  }
  if(a==7||a==8){
   Note(g,cx+44,foot-121-phase%30,Color.LightPink);
   Note(g,cx-70,foot-101-(phase+14)%35,Color.SkyBlue);
  }
  if(a==9)for(int k=0;k<3;k++)Star(g,cx+((k*43+phase*4)%111)-60,foot-156+(int)(6*Math.Sin(phase*.3+k)));
  if(a==10)Star(g,cx+36,foot-108);
 }
}








