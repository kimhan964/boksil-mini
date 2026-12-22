using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

partial class Mini {
 const string wallFilmPath="벽놀이/애니메이션/";
 const int filmWidth=244,filmHeight=332,trim=12;
 // A small monitor with a pixel-art sky outside the play area.
 static Bitmap WallStage(){
  var b=new Bitmap(filmWidth+2*trim,filmHeight+2*trim);
  using(var g=Graphics.FromImage(b)){
   g.ScaleTransform(2,2);
   Action<int,int,int,int,int> box=(x,y,w,h,c)=>{
    using(var pen=new SolidBrush(Color.FromArgb(c|unchecked((int)0xff000000))))g.FillRectangle(pen,x,y,w,h);
   };
   box(0,0,134,178,0x653933);box(1,1,132,176,0xd97368);box(1,1,131,175,0xffac9c);
   box(2,2,130,1,0xffebcd);box(2,3,1,172,0xffebcd);box(5,5,124,168,0x763e38);
   box(6,6,122,166,0xa9dafa);box(6,50,122,65,0xb9e1fb);box(6,98,122,65,0xd1eefb);
   foreach(var p in new[]{new Point(12,33),new Point(84,18),new Point(53,82),new Point(13,108)}){
    int x=p.X,y=p.Y;
    box(x+2,y+8,30,3,0xe4f5fa);box(x,y+7,34,2,0xfffdf2);
    box(x+3,y+5,26,3,0xfffdf2);box(x+7,y+2,13,4,0xfffdf2);
    box(x+10,y,7,3,0xfffdf2);box(x+21,y+3,6,4,0xfffdf2);
   }
   box(32,58,13,19,0xffdf78);box(29,61,19,13,0xffdf78);box(32,61,13,13,0xffed9c);
   for(int x=6;x<128;x+=2){
    int y=Round(135+7*Math.Sin(x*.081)+3*Math.Cos(x*.17));
    box(x,y,2,24,0x93ccaa);box(x,y,2,3,0xb1dfa0);
    y=Round(147-4*Math.Cos(x*.18)+Math.Sin(x*.39));
    box(x,y,2,16,0x7db88d);box(x,y,2,2,0x9cd080);
   }
   box(6,155,122,17,0xc7e592);box(6,164,122,8,0xadcf74);
   for(int k=0;k<21;k++){
    int x=9+(k*37)%116,y=156+k*7%14;
    box(x-1,y,3,1,0x93c678);
    if(k%3==0){box(x-1,y,3,1,0xfffaf0);box(x,y-1,1,3,0xfffaf0);box(x,y,1,1,0xffbd5d);}
   }
   for(int j=14;j<168;j+=20)foreach(int x in new[]{3,130}){
    box(x-1,j,3,1,0xfff7d5);box(x,j-1,1,3,0xfff7d5);
   }
  }
  return b;
 }
 void WallFilm(){
  try{
   Directory.CreateDirectory(wallFilmPath);
   if(!outside)Toggle();
   fraction=0;
   var movies=new List<string>();
   var library=new List<string>();
   var ids=new Dictionary<string,int>();
   int count=0;
   using(var sky=WallStage())
   using(var plate=new Bitmap(122*6,128*15))
   using(var g=Graphics.FromImage(plate)){
    g.Clear(Color.FromArgb(205,230,225));
    var area=new Rectangle(Area().Left+8,Area().Top+8,filmWidth,filmHeight);
    for(int id=1;id<16;id++){
     Pick(id,false);
     var clips=new List<string>();
     foreach(int action in new[]{Climb,Slide,KickOff,Overhead}){
      BeginGame(Game.Roam);
      edgeSide=1;edgeBase=area.Left+6;
      act=action;started=tick;PlanWall(area);
      Check(approach==16,"preview approach");
      int duration=until-started;
      var path=new Point[duration];
      var steps=new List<string>();
      using(var atlas=new Bitmap(122*10,128*((duration+9)/10)))
      using(var raw=Graphics.FromImage(atlas)){
       for(int t=0;t<duration;t++){
        tick=started+t;WallAt(t);
        Check(area.Contains(Bounds),"wall bounds "+id+"/"+action+"/"+t);
        path[t]=new Point(Left-area.Left+trim,Top-area.Top+trim);
        using(var frame=Render(2)){
         frame.MakeTransparent(Color.Magenta);count++;
         if(segment==Part.Approach||segment==Part.Land)
          for(int y=0;y<frame.Height;y++)
           Check(frame.GetPixel(0,y).A==0&&frame.GetPixel(121,y).A==0,"clipped transition "+id+"/"+action+"/"+t);
         string code=WebFrame(frame);int key;
         if(!ids.TryGetValue(code,out key)){key=library.Count;ids.Add(code,key);library.Add(code);}
         steps.Add("["+key+","+path[t].X+","+path[t].Y+","+(int)segment+"]");
         if(segment==Part.Up||segment==Part.Hang||segment==Part.Down){
          int contact=0;
          for(int y=0;y<frame.Height;y++)if(frame.GetPixel(facing>0?121:0,y).A>0)contact++;
          Check(contact>0,"wall contact "+id+"/"+action+"/"+t);
         }
         if(action==Climb){
          raw.DrawImageUnscaled(frame,t%10*122,t/10*128);
          int pull=Round(up*.75/WallSteps(up));
          int col=t==approach?0:t==approach+pull?1:t==approach+up+hold/2?2:t==approach+up+hold-1?3:t==duration-1?5:-1;
          if(col>=0)g.DrawImageUnscaled(frame,col*122,(id-1)*128);
         }else if(action==Slide&&t==duration-14)g.DrawImageUnscaled(frame,4*122,(id-1)*128);
        }
       }
       Check(Bottom==area.Bottom&&Left==landing,"landing");
       if(action==Climb){
        string gif=wallFilmPath+names[id]+".gif";
        WritePathGif(sky,atlas,path,gif,false);
        using(var film=Image.FromFile(gif))Check(film.GetFrameCount(FrameDimension.Time)==duration,"GIF frames");
       }
      }
      clips.Add("["+string.Join(",",steps)+"]");
      tick=until;edgeSide=0;
     }
     movies.Add("[\""+names[id]+"\",["+string.Join(",",clips)+"]]");
    }
    plate.Save(wallFilmPath+"벽동작-검수.png",ImageFormat.Png);
    File.WriteAllText(wallFilmPath+"모두보기.html",File.ReadAllText("wall-template.html")
     .Replace("/*SKY*/",WebFrame(sky)).Replace("/*SPRITES*/",string.Join(",\n",library))
     .Replace("/*MOVIES*/",string.Join(",\n",movies)));
   }
   File.WriteAllText("wall-film-test.txt","PASS 15 pets x 4 routes, "+count+" frames, wall contact, bounds, landing and GIF length.");
  }catch(Exception ex){File.WriteAllText("wall-film-test.txt",ex.ToString());Environment.ExitCode=1;}
 }
}
