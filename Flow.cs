using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;

partial class Mini {
 const int FlowLength=RunToTrip+61;
 const string FlowPath="넘어지기/애니메이션/";
 void CheckFlow(){
  try{
   Directory.CreateDirectory(FlowPath);
   if(!outside)Toggle();
   Check(scale==2&&Width==122,"preview scale");
   fraction=0;
   var report=new StringBuilder("pet,tick,action,age,windowX,deltaX,top,bottom,width,height\n");
   var clips=new List<string>();
   using(var meadow=Meadow()){
   using(var overview=new Bitmap(432*4,176*4))
   using(var boardView=Graphics.FromImage(overview)){
   boardView.InterpolationMode=InterpolationMode.NearestNeighbor;
   boardView.PixelOffsetMode=PixelOffsetMode.Half;
   meadow.Save(FlowPath+"들판.png",ImageFormat.Png);
   for(int i=0;i<16;i++){
    Pick(i,false);BeginGame(Game.Roam);
    Place(new Point(Area().Left+16,Floor()));
    facing=1;Care(Run);runningTrip=true;
    int origin=Left,last=Left;
    int[] offsets=new int[FlowLength];
    using(var atlas=new Bitmap(122*10,128*10))
    using(var g=Graphics.FromImage(atlas)){
     for(int f=0;f<FlowLength;f++){
      if(f!=0)Step();
      Check(ActionNow()==(f<RunToTrip?Run:Stumble),"sequence "+i+"/"+f);
      Check(Bottom==Area().Bottom&&facing==1,"direction or floor");
      offsets[f]=Left-origin;
      int dx=Left-last;last=Left;
      Check(dx>=0&&dx<=14&&offsets[f]<=292,"speed or distance "+i+"/"+f);
      if(f>=RunToTrip-2&&f<=RunToTrip+3)Check(dx>0,"paused between actions");
      if(f>=RunToTrip+18)Check(dx==0,"sliding after landing");
      using(var frame=Render(2)){
       frame.MakeTransparent(Color.Magenta);
       g.DrawImageUnscaled(frame,f%10*122,f/10*128);
       int l=122,r=0,t=128,b=0;
       var px=Pixels(frame);
       for(int n=0;n<px.Length;n++)if((uint)px[n]>>24!=0){
        int x=n%122,y=n/122;
        l=Math.Min(l,x);r=Math.Max(r,x);t=Math.Min(t,y);b=Math.Max(b,y);
       }
       Check(r>l&&b>t,"missing pet");
       report.AppendLine(string.Join(",",names[i],f,act,Age(),offsets[f],dx,t,b,r-l+1,b-t+1));
      }
     }
     Step();Check(ActionNow()!=Stumble,"end of trip");
     // Test the opposite heading independently before mirroring the exported art.
     BeginGame(Game.Roam);Place(new Point(Area().Right-Width-16,Floor()));
     facing=-1;Care(Run);runningTrip=true;
     int right=Left;
     for(int f=0;f<FlowLength;f++){
      if(f!=0)Step();
      Check(right-Left==offsets[f]&&facing==-1&&Bottom==Area().Bottom,"reverse path "+i+"/"+f);
     }
     using(var board=new Bitmap(122*8,128*3))
     using(var q=Graphics.FromImage(board)){
      q.Clear(Color.FromArgb(203,225,220));
      int[] points={0,5,7,11,26,32,36,37,38,40,42,44,46,48,50,54,63,69,76,82,87,92,95,96};
      for(int k=0;k<points.Length;k++){
       int f=points[k];
       q.DrawImage(atlas,k%8*122,k/8*128,new Rectangle(f%10*122,f/10*128,122,128),GraphicsUnit.Pixel);
      }
      board.Save(FlowPath+names[i]+"-연결.png",ImageFormat.Png);
     }
     // Export the same frames and window positions used for verification.
     var labels=new List<string>();
     int[] starts=i==0?landmarks:recoveryTimes[rhythms[i]];
     foreach(int start in starts)labels.Add((start+RunToTrip).ToString());
     clips.Add("[\""+names[i]+"\","+WebFrame(atlas)+",["+string.Join(",",offsets)+"],["+string.Join(",",labels)+"]]");
     string gif=FlowPath+names[i]+".gif";
     WriteRunGif(meadow,atlas,offsets,gif);
     using(var decoded=Image.FromFile(gif)){
      Check(decoded.GetFrameCount(FrameDimension.Time)==FlowLength*2,"GIF frames");
      var delays=decoded.GetPropertyItem(0x5100).Value;
      for(int j=0;j<2*FlowLength;j++)
       Check(BitConverter.ToInt32(delays,j*4)==(j%FlowLength==FlowLength-1?55:5),"GIF timing");
      int[] sample={6,23,37,38,41,45,49,52,55,60,67,74,79,86,93,96};
      decoded.SelectActiveFrame(FrameDimension.Time,sample[i]+(i%2)*FlowLength);
      boardView.DrawImage(decoded,432*(i%4),176*(i/4),432,176);
      if(i==0){
       decoded.SelectActiveFrame(FrameDimension.Time,52);
       decoded.Save(FlowPath+"토끼-대표.png",ImageFormat.Png);
      }
     }
    }
   }
   overview.Save(FlowPath+"재생검수.png",ImageFormat.Png);
   }
   File.WriteAllText(FlowPath+"모두보기.html",File.ReadAllText("flow-template.html")
    .Replace("/*SCENE*/",WebFrame(meadow)).Replace("/*CLIPS*/",string.Join(",\n",clips)));
   }
   File.WriteAllText(FlowPath+"동선.csv",report.ToString(),Encoding.UTF8);
   File.WriteAllText("flow-test.txt","PASS 16 pets x 99 ticks in both directions, continuous run to fall, floor contact, 16 GIFs x 198 frames and delays.");
  }catch(Exception ex){File.WriteAllText("flow-test.txt",ex.ToString());Environment.ExitCode=1;}
 }
}
