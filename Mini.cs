using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections.Generic;

partial class Mini:Form {
 // Atlas coordinates are in the original 1280 x 853 concept sheet.
 const int W=472,H=500;
 Bitmap device,room,love,leap;
 Bitmap[] poses=new Bitmap[5];
 static bool Border(Color c){return c.G<119 && c.R<178 && c.B<138;}
 static Bitmap Sprite(Bitmap sheet,int left,int top,int width,int height,bool shell){
  Bitmap p=sheet.Clone(new Rectangle(left,top,width,height),System.Drawing.Imaging.PixelFormat.Format32bppArgb);
  bool[,] open=new bool[width,height];
  Queue<Point> q=new Queue<Point>();
  q.Enqueue(Point.Empty);
  if(shell&&left==60)foreach(Point hole in new Point[]{new Point(277,116),new Point(401,159),new Point(464,209),new Point(465,250),new Point(478,286)})
   q.Enqueue(new Point(hole.X-left,hole.Y-top));
  while(q.Count>0){
   Point a=q.Dequeue();int x=a.X,y=a.Y;
   if(x<0||y<0||x>=width||y>=height||open[x,y])continue;
   Color c=p.GetPixel(x,y);
   if((left==229&&c.R>c.G+28)||Border(c)||(!shell && (c.B>c.R+4 || c.G<170)))continue;
   open[x,y]=true;p.SetPixel(x,y,Color.Transparent);
   q.Enqueue(new Point(x+1,y));q.Enqueue(new Point(x-1,y));q.Enqueue(new Point(x,y+1));q.Enqueue(new Point(x,y-1));
  }
  return p;
 }
 void LoadArt(){
  using(Stream stream=typeof(Mini).Assembly.GetManifestResourceStream("reference.png"))
  using(Bitmap art=new Bitmap(stream)){
   leap=Sprite(art,822,332,128,158,true);
   // The jumping cel sits next to a heart and dust puffs on the source sheet.
   for(int y=0;y<leap.Height;y++)for(int x=0;x<leap.Width;x++)
    if((x>97&&y<45)||(x<14&&y>111)||(x<34&&y>150))leap.SetPixel(x,y,Color.Transparent);
   device=Sprite(art,60,82,W,H,true);
   for(int x=253;x<W;x++)for(int y=0;y<15;y++)device.SetPixel(x,y,Color.Transparent);
   love=Sprite(art,229,224,27,27,true);
   poses[0]=Sprite(art,302,605,177,214,false);
   poses[1]=Sprite(art,512,600,225,227,false);
   poses[2]=Sprite(art,1009,622,222,205,false);
   poses[3]=Sprite(art,61,602,191,216,false);
   poses[4]=Sprite(art,785,607,189,218,false);
   room=(Bitmap)device.Clone();
   // Reveal the wall and rug behind the seated pose for the other actions.
   for(int y=256;y<=421;y++){
    int lo=y<270?257:y<312?209:y<321?229:y<379?209:y<387?221:236;
    int hi=y<311?304:y<324?316:y<341?323:y<381?352:y<389?319:313;
    for(int x=lo;x<=hi;x++){
     int u=211+x%23,v=y;
     if(y<388){u=355+x%39;v=340+y%46;}
     else if(y>=396){u=260+x%28;v=422+Math.Abs(y-410)%2;}
     room.SetPixel(x-60,y-82,art.GetPixel(u,v));
    }
   }
  }
 }
 int ControlAt(int x,int y){
  if(y>=432&&y<=489&&x>=144&&x<=401)return x<234?0:x<316?1:2;
  for(int i=0;i<3;i++)if(Math.Abs(x-202-69*i)<=26&&Math.Abs(y-(i==1?534:524))<=26)return i;
  return -1;
 }
 int tick,choice,facing=1,act=-1,until,scale=2;
 bool outside,drag,held,testing;
 int[] stats={4,4,4};
 string[] labels={"밥 주기","목욕하기","재우기"};
 string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BoksilMini","rabbit.txt");
 Point start,origin,home;
 Timer timer=new Timer();
 ToolTip hint=new ToolTip();
 int ActionNow(){
  if(outside&&held&&drag)return tick-grip>=40?Struggle:Carry;if(outside&&falling)return Carry;
  if(tick<until)return act;
  if(outside||!autoPlay)return 3;
  int routine=tick%1200;
  if(routine>=340&&routine<432)return Doze;
  if(routine>=575&&routine<675)return Butterfly;
  if(routine>=1100&&routine<1146)return Stretch;
  if(routine>=245&&routine<321)return 6;
  if(routine>=487&&routine<552)return 7;
  if(routine>=735&&routine<805)return 5;
  if(routine>=980&&routine<1042)return 8;
  int phase=tick%240;
  if(tick<80&&until==0&&species==0)return 0;
  return !Hopping()&&phase>=185&&phase<225?4:3;
 }
 Bitmap Frame(){
  Bitmap b=new Bitmap(outside?184:W,outside?192:H);
  using(Graphics g=Graphics.FromImage(b)){
   g.Clear(Color.Magenta);
   int a=ActionNow();if(a==5&&species==0)a=0;
   if(!outside){
    if(food>=0&&a==0&&tick<until){g.DrawImageUnscaled(species==0?room:skin,0,0);DrawAction(g,species,0,Age()*.05,212,332,155,false);Dish(g,food,212,332);return b;}
    g.DrawImageUnscaled(species!=0?skin:a==0?device:room,0,0);
    if(a==0&&species==0){if(Age()%24!=0)g.DrawImageUnscaled(motion[5].At(Age(),false),144,170);return b;}
    if(a==2){
     var windowState=g.Save();if(species!=0){g.TranslateTransform(16,35);g.ScaleTransform(.91f,.87f);}
     using(Brush sky=new SolidBrush(Color.FromArgb(73,78,131))){
      g.FillRectangle(sky,294,175,45,69);
      g.FillRectangle(sky,285,196,12,48);
      g.FillEllipse(Brushes.LemonChiffon,303,182,24,24);
      g.FillEllipse(sky,311,179,20,21);
      g.FillRectangle(Brushes.Ivory,298,214,3,3);
      g.FillRectangle(Brushes.Ivory,327,222,3,3);
      g.Restore(windowState);
     }
    }
   }
   if(!outside&&a!=Bed&&a!=Sofa&&placed!="")g.DrawImage(IconArt(placed),97,265,68,68);
   if(species!=0&&a>=0&&a<3&&(a!=0||food<0||tick>=until)){
    if(outside&&facing<0){g.TranslateTransform(184,0);g.ScaleTransform(-1,1);}
    DrawCare(g,species,a,(Age()+fraction)*.05,outside?92:212,outside?183:332,outside?176:156,false);
    return b;
   }
   if(a!=1&&a!=2&&(a!=0||food>=0&&tick<until)){
    if(outside&&facing<0){g.TranslateTransform(184,0);g.ScaleTransform(-1,1);}
    if(!outside)g.SetClip(new Rectangle(91,species==0?168:189,242,species==0?179:147));
    int center=outside?92:212;
    // Recenter during the push-up, before the standing frame snaps to the room grid.
    if(a==Stumble&&!outside)center+=Round(18*Ease(Age()/21.0)-9*Ease((Age()-36)/15.0))-9;
    int current=a==3&&tick>=until?Idle:a;
    double timeS=(Age()+fraction)*.05;
    if(current==Idle&&Hopping()){current=Walk;timeS=(outside?Pace:HopPhase()+fraction)/16*1.1;}
    if(tick>=until){
     // Scheduled actions need a local clock, independent of the last click.
     int origin=a==Doze?340:a==Butterfly?575:a==Stretch?1100:a==5?735:a==7?487:a==8?980:a==6?245:-1;
     if(origin>=0)timeS=(tick%1200-origin+fraction)*.05;
    }
    DrawAction(g,species,current,timeS,center,outside?183:species==0?339:333,outside?176:156,false);
    if(a==3&&preferred&&tick<until)Star(g,center-52,outside?59:216);
    if(food>=0&&(a==Drink||a==0)&&tick<until)Dish(g,food,center,outside?183:332);
    return b;
   }
   Bitmap original=motion[a].At(Age(),false);
   int h=a==2?148:a==1?169:168;
   int w=Round(h*(double)original.Width/original.Height);
   int cx=outside?92:212,foot=outside?183:species==0?339:333;
   if(outside&&facing<0){g.TranslateTransform(184,0);g.ScaleTransform(-1,1);}
   if(!outside)g.SetClip(Rectangle.FromLTRB(96,species==0?168:species<=5?189:181,328,species==0?347:336));
   g.InterpolationMode=InterpolationMode.NearestNeighbor;
   g.PixelOffsetMode=PixelOffsetMode.Half;
   g.DrawImage(original,cx-w/2,foot-h,w,h);
  }
  return b;
 }
 Bitmap Render(int factor){
  using(Bitmap original=Frame())
  using(Bitmap b=InDots(original,outside?61:157,outside?64:167,true)){
   Bitmap z=new Bitmap(original.Width*factor/3,original.Height*factor/3);
   using(Graphics output=Graphics.FromImage(z)){
    output.Clear(Color.Magenta);
    output.InterpolationMode=InterpolationMode.NearestNeighbor;
    output.PixelOffsetMode=PixelOffsetMode.Half;
    output.DrawImage(b,0,0,z.Width,z.Height);
   }
   return z;
  }
 }
 // Only the device is 30% of the previous window size. Preserve the desktop
 // pet's native dot grid and the full-size reference renders used for review.
 Size DisplaySize(){
  return outside?new Size(184*scale/3,192*scale/3):new Size(Round(W*scale*.3/3),Round(H*scale*.3/3));
 }
 Bitmap DisplayFrame(){
  if(outside)return Render(scale);
  using(var source=Frame())return InDots(source,ClientSize.Width,ClientSize.Height,true);
 }
 Point ArtPoint(Point p){
  int w=outside?184:W,h=outside?192:H;
  return new Point((2*p.X+1)*w/(2*ClientSize.Width),(2*p.Y+1)*h/(2*ClientSize.Height));
 }
 protected override void OnPaint(PaintEventArgs e){
  using(Bitmap z=DisplayFrame())e.Graphics.DrawImageUnscaled(z,0,0);
 }
 protected override void WndProc(ref Message m){
  base.WndProc(ref m);
  // The borderless pet needs no space for a title bar or caption buttons.
  const int WM_GETMINMAXINFO=0x24;
  if(m.Msg==WM_GETMINMAXINFO&&m.LParam!=IntPtr.Zero){
   // MINMAXINFO.ptMinTrackSize follows three POINTs.
   Marshal.WriteInt32(m.LParam,24,1);
   Marshal.WriteInt32(m.LParam,28,1);
  }
 }
 void Place(Point p){
  Rectangle r=Screen.FromPoint(p).WorkingArea;
  Location=new Point(Math.Max(r.Left,Math.Min(p.X,r.Right-Width)),Math.Max(r.Top,Math.Min(p.Y,r.Bottom-Height)));
 }
 void ResizePet(Point p){
  ClientSize=DisplaySize();
  Place(p);Invalidate();
 }
 void Toggle(){
  FinishExcursion();held=drag=Capture=falling=false;preferred=false;lastRun=0;facing=1;if(!outside)home=Location;
  outside=!outside;
  var size=DisplaySize();
  ResizePet(outside?new Point(home.X+(Width-size.Width)/2,Screen.FromControl(this).WorkingArea.Bottom-size.Height):home);
  BeginGame(Game.Roam);hint.RemoveAll();
 }
 void Care(int n){
  FinishExcursion();food=-1;runningTrip=false;
  hop=-1;preferred=false;started=tick;act=n;until=tick+Duration(n);
  if(outside&&Tracking){
   trackX=Left;
   if(n==Roll){
    var area=Area();int distance=126*scale;
    int l=Left-area.Left,r=area.Right-Right;
    if((facing>0?r:l)<distance)facing=r>=l?1:-1;
    rollOrigin=Left;rollTravel=facing*Math.Max(0,Math.Min(distance,facing>0?r:l));
   }
   if(n==Run&&(facing>0?Area().Right-Right:Left-Area().Left)<150*scale)
    facing=Left-Area().Left>Area().Right-Right?-1:1;
  }
  if(outside&&(n==Peek||n==Fly||OnWall(n))){
   edgeBase=Left;edgeSide=Left+Width/2<Area().Left+Area().Width/2?-1:1;
   if(OnWall(n))PlanWall();
  }
  if(n<3){choice=n;stats[n]=Math.Min(5,stats[n]+2);}
  Invalidate();
 }
 bool StarZone(int x,int y){return y>=301&&y<=350&&(Math.Abs(x-109)<25||Math.Abs(x-433)<25);}
 void PetAt(int y){
  Perform(3);
  int part=y<84?0:y<127?1:y<157?2:3;
  preferred=part==likes[species];
  if(preferred&&!testing)hint.Show(parts[part]+" 쓰담이 제일 좋아!",this,Width/3,5,1300);
 }
 void Next(){choice=(choice+1)%3;Invalidate();}
 void Step(){
  if(outside&&MenuOpen&&edgeSide!=0)return;
  tick++;
  if(tick%36000==0)for(int i=0;i<3;i++) stats[i]=Math.Max(0,stats[i]-1);
  if(outside){if(edgeSide!=0&&tick>=until)FinishExcursion();OutsideTick(Cursor.Position);}
  Invalidate();
 }
 void RestoreChoice(){
  string file=Path.Combine(dataRoot,"selected.txt");
  int id;
  try{
   if(File.Exists(file)&&int.TryParse(File.ReadAllText(file),out id)&&id>0&&id<names.Length)Pick(id,false);
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void SavePet(){
  if(testing)return;
  try{Directory.CreateDirectory(dataRoot); File.WriteAllLines(path,Array.ConvertAll(stats,v=>v.ToString()));File.WriteAllText(Path.Combine(dataRoot,"selected.txt"),species.ToString());}
  catch(IOException){}catch(UnauthorizedAccessException){}
 }
 Mini(bool test){
  testing=test;LoadCompanion();LoadArt();InitMotion();LoadAtlas();
  ReadStats();
  Text="복슬복슬 미니";FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
  TopMost=true;BackColor=TransparencyKey=Color.Magenta;DoubleBuffered=true;
  AutoScaleMode=AutoScaleMode.None;Cursor=Cursors.Hand;
  Rectangle r=Screen.PrimaryScreen.WorkingArea;
  var size=DisplaySize();
  ResizePet(new Point(r.Right-size.Width-20,r.Bottom-size.Height-20));
  InstallMenu();
  if(!test)RestoreChoice();
  MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left){held=true;drag=false;grip=tick;vx=0;previousX=Cursor.Position.X;start=Cursor.Position;origin=Location;Capture=true;}};
  MouseMove+=(s,e)=>{
   if(held){
    int dx=Cursor.Position.X-start.X,dy=Cursor.Position.Y-start.Y;
    if(Math.Abs(dx)+Math.Abs(dy)>4)drag=true;
    if(drag){edgeSide=0;vx=Math.Max(-30,Math.Min(30,Cursor.Position.X-previousX));previousX=Cursor.Position.X;Place(new Point(origin.X+dx,origin.Y+dy));}
   }else{
    var p=ArtPoint(e.Location);
    int x=p.X+60,y=p.Y+82;
    int button=ControlAt(x,y);string msg=outside?"더블클릭으로 귀가 · 우클릭으로 놀이 선택":StarZone(x,y)?"바탕화면에 꺼내기":x>=144&&x<=204&&y>=353&&y<=398?"책 읽기":button>=0?labels[button]+"  "+stats[button]+"/5":"더블클릭으로 꺼내기 · 우클릭으로 단짝과 놀이 선택";
    if(hint.GetToolTip(this)!=msg)hint.SetToolTip(this,msg);
   }
  };
  MouseUp+=(s,e)=>{
   if(!held||e.Button!=MouseButtons.Left)return;
   held=false;Capture=false;if(drag){drag=false;ReleasePet();return;}
   var p=ArtPoint(e.Location);
   int x=p.X+60,y=p.Y+82;
   if(outside){PetAt(y-82);return;}
   int button=ControlAt(x,y);if(button>=0)Perform(button);else if(placed!=""&&x>=157&&x<=225&&y>=347&&y<=415)UseFurniture(placed);else if(StarZone(x,y))Toggle();else if(x>=144&&x<=204&&y>=353&&y<=398)Perform(6);else if(y>=250&&y<430&&x>=165&&x<=380)PetAt(y-240);
  };
  MouseDoubleClick+=(s,e)=>{
   var p=ArtPoint(e.Location);
   if(e.Button==MouseButtons.Left&&(outside||(p.X>=85&&p.X<=340&&p.Y>=158&&p.Y<=344))){held=false;Capture=false;Toggle();}
  };
  KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Space)Perform(3);if(e.KeyCode==Keys.Right)Next();if(e.KeyCode==Keys.Enter)Perform(choice);if(e.KeyCode==Keys.B)ShowHub(4);if(e.KeyCode==Keys.Escape)Close();};
  timer.Interval=16;timer.Tick+=(s,e)=>AdvanceTime();
  Shown+=(s,e)=>{clock.Start();timer.Start();};FormClosed+=(s,e)=>{timer.Stop();SavePet();SaveBond();if(toy!=null)toy.Dispose();};
 }
 [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [STAThread]static void Main(string[] args){
  SetProcessDPIAware();Application.EnableVisualStyles();
  bool test=args.Length>0&&args[0]=="--test";
  using(Mini f=new Mini(test)){
   if(test&&args.Length>1&&args[1]=="--actions"){f.ActionFilm();return;}
   if(test&&args.Length>1&&args[1]=="--original"){f.ReviewOriginal();return;}
   if(test&&args.Length>1&&args[1]=="--motion"){f.CheckMotions();return;}
   if(test&&args.Length>1&&args[1]=="--flow"){f.CheckFlow();return;}
   if(test&&args.Length>1&&args[1]=="--wall-film"){f.WallFilm();return;}
   if(test&&args.Length>1&&args[1]=="--ui"){f.TestUI();return;}
   if(test&&args.Length>1&&args[1]=="--care"){f.ReviewCare();return;}
   if(test&&args.Length>1&&args[1]=="--review"){f.MotionSample();return;}
   if(test&&args.Length>1&&args[1]=="--shells"){f.ShellPreview();return;}
   if(!test){Application.Run(f);return;}
   f.Show();Application.DoEvents();f.timer.Stop();f.Hide();f.fraction=0;
   bool ok=f.ClientSize==new Size(94,100);
   using(var screen=f.DisplayFrame())screen.Save("device-size.png");
   f.scale=3;f.ResizePet(f.Location);
   using(Bitmap sheet=new Bitmap(W*2,H*2))
   using(Graphics canvas=Graphics.FromImage(sheet)){
    canvas.Clear(Color.FromArgb(204,224,220));
    for(int i=0;i<4;i++){
     f.tick=65;f.until=0;
     if(i!=0){
      int x=202+69*(i-1)-60;
     f.ClickDevice(x,443);
      ok&=f.act==i-1&&f.ControlAt(x+60,460)==i-1;
     }
     using(Bitmap b=f.Render(3)){b.MakeTransparent(Color.Magenta);canvas.DrawImageUnscaled(b,i%2*W,i/2*H);}
    }
    sheet.Save("preview.png");
   }
   f.tick=0;f.started=0;f.until=0;
   using(Bitmap first=f.Frame())
   using(Stream input=typeof(Mini).Assembly.GetManifestResourceStream("reference.png"))
   using(Bitmap original=new Bitmap(input)){
    for(int y=255;y<425;y++)for(int x=209;x<353;x++)ok&=first.GetPixel(x-60,y-82)==original.GetPixel(x,y);
   }
   f.Toggle();ok&=f.Width==184;
   using(Bitmap strip=new Bitmap(920,192))
   using(Graphics c=Graphics.FromImage(strip)){
    c.Clear(Color.LightBlue);
    for(int i=0;i<5;i++){
     f.Care(i);
     using(Bitmap b=f.Frame()){b.MakeTransparent(Color.Magenta);c.DrawImageUnscaled(b,i*184,0);}
    }
    strip.Save("poses.png");
   }
   f.OnMouseDoubleClick(new MouseEventArgs(MouseButtons.Left,2,60,60,0));
   ok&=!f.outside;
   using(Bitmap contact=new Bitmap(6*184,5*184))
   using(Graphics c=Graphics.FromImage(contact)){
    for(int i=0;i<5;i++){
     f.tick=300;f.Care(i);
     int[] samples=i==0?new int[]{0,2,4,7,11,16}:i==3?new int[]{0,8,15,21,31,43}:new int[]{0,6,11,16,23,32};
     for(int j=0;j<6;j++){
      f.tick=300+samples[j];
      using(Bitmap b=f.Frame())c.DrawImage(b,new Rectangle(j*184,i*184,184,184),new Rectangle(120,163,184,184),GraphicsUnit.Pixel);
     }
    }
    contact.Save("motion-check.png");
   }
   if(args.Length>1){
    using(Bitmap atlas=new Bitmap(16*208,20*202))
    using(Graphics canvas=Graphics.FromImage(atlas)){
     f.tick=0;f.started=0;f.until=0;
     for(int n=0;n<320;n++){
      f.tick=n;
      if(n==60)f.Care(3);
      if(n==120)f.Care(1);
      if(n==190)f.Care(2);
      if(n==270)f.Care(4);
      using(Bitmap frame=f.Frame()){
       canvas.DrawImage(frame,new Rectangle(n%16*208,n/16*202,208,202),new Rectangle(108,147,208,202),GraphicsUnit.Pixel);
       ok&=frame.GetPixel(230,359)==f.device.GetPixel(230,359);
       if(n==0){frame.MakeTransparent(Color.Magenta);frame.Save("base.png");}
      }
     }
     atlas.Save("cycles.png");
    }
   }
   try{f.VerifyGames();f.CheckPlay();}catch(Exception e){File.WriteAllText("test-result.txt",e.ToString());Environment.ExitCode=1;return;}File.WriteAllText("test-result.txt",ok?"PASS":"FAIL");
   if(!ok)Environment.ExitCode=1;
  }
 }
}




















