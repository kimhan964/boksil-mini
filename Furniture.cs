using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

partial class Mini {
 string wallItem="",rugItem="";
 bool Decorated {get{return placed!=""||wallItem!=""||rugItem!="";}}
 static int Slot(string id){
  if(id=="wall_clock"||id=="wall_shelf")return 1;
  if(id=="play_rug")return 2;
  return 0;
 }
 string AtSlot(int slot){return slot==1?wallItem:slot==2?rugItem:placed;}
 void SetSlot(int slot,string id){
  if(slot==1)wallItem=id;else if(slot==2)rugItem=id;else placed=id;
 }
 void RestoreItem(string id){
  if(id!="toy_ball"&&id!="toy_mouse"&&homeItems.Any(r=>r[1]==id&&Points>=int.Parse(r[3])))
   SetSlot(Slot(id),id);
 }
 Bitmap PropFrame(string id,double time){
  int count=id=="toy_mouse"?64:32;
  double length=id=="sofa"?3.2:id=="daybed"?4.8:id=="bathtub"?2.4:id=="toy_mouse"?.68:0;
  int index=length==0?0:(int)(time/length%1*count);
  return index==0?IconArt(id):icons[id+"-"+index];
 }
 static Rectangle FitProp(Bitmap art,int cx,int bottom,int w,int h){
  double factor=Math.Min((double)w/art.Width,(double)h/art.Height);
  int dw=Round(art.Width*factor),dh=Round(art.Height*factor);
  return new Rectangle(cx-dw/2,bottom-dh,dw,dh);
 }
 static void Stamp(Graphics g,Bitmap art,Rectangle dest){
  var state=g.Save();
  g.InterpolationMode=InterpolationMode.NearestNeighbor;
  g.PixelOffsetMode=PixelOffsetMode.Half;
  g.DrawImage(art,dest);g.Restore(state);
 }
 Rectangle ItemBounds(string id){
  if(id=="")return Rectangle.Empty;
  var art=IconArt(id);
  if(Slot(id)==1)return FitProp(art,139,246,82,52);
  if(Slot(id)==2)return FitProp(art,placed==""?212:232,343,184,45);
  int max=id=="toy_plush"||id=="alarm_clock"?57:92;
  return FitProp(art,143,331,max,82);
 }
 bool FloorVisible(int a){return placed!=""&&!UsingSeat(a)&&!(placed=="toy_plush"&&a==Plush);}
 bool OverItem(string id,Point point){
  var rect=ItemBounds(id);
  if(!rect.Contains(point))return false;
  var image=IconArt(id);
  int u=(point.X-rect.X)*image.Width/rect.Width,v=(point.Y-rect.Y)*image.Height/rect.Height;
  return image.GetPixel(u,v).A>=128;
 }
 string ItemAt(Point point){
  if(!Decorated||outside)return "";
  int a=ActionNow();
  if(FloorVisible(a)&&OverItem(placed,point))return placed;
  if(OverItem(wallItem,point))return wallItem;
  if(Math.Abs(point.X-RoomCenter(a))>48&&OverItem(rugItem,point))return rugItem;
  return "";
 }
 bool OriginalBooks(int x,int y){return placed==""&&wallItem==""&&x>=144&&x<=204&&y>=353&&y<=398;}
 void RemoveItem(int slot){
  if(slot==0&&!FloorVisible(ActionNow())&&!outside)Care(Idle);
  SetSlot(slot,"");SaveBond();Invalidate();
 }
 bool UsingSeat(int a){return a==Bed||a==Sofa||a==1&&placed=="bathtub";}
 int RoomCenter(int action){return placed==""||UsingSeat(action)?212:242;}
 void DrawRoomItems(Graphics g,int a){
  if(!Decorated)return;
  var state=g.Save();g.SetClip(new Rectangle(94,189,237,156));
  // Sample clean wallpaper in the same device to cover painted-in books.
  if(wallItem!=""||placed!=""){
   var background=species==0?room:skin;
   g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
   int top=wallItem==""?225:195;
   g.DrawImage(background,Rectangle.FromLTRB(94,top,174,303),new Rectangle(236,260,10,26),GraphicsUnit.Pixel);
  }
  if(rugItem!="")Stamp(g,IconArt(rugItem),ItemBounds(rugItem));
  if(wallItem!="")Stamp(g,IconArt(wallItem),ItemBounds(wallItem));
  if(FloorVisible(a))
   Stamp(g,IconArt(placed),ItemBounds(placed));
  g.Restore(state);
 }
 void DrawSeat(Graphics g,int a,double seconds,bool preview){
  string id=a==Bed?"daybed":!preview&&!outside&&placed=="window_seat"?"window_seat":"sofa";
  var seat=PropFrame(id,seconds);
  Stamp(g,seat,FitProp(seat,0,4,214,138));
 }
 void DrawTub(Graphics g,double time){
  var tub=PropFrame("bathtub",time);
  var dest=FitProp(tub,212,335,188,124);
  Stamp(g,tub,dest);
  var state=g.Save();
  // The original care art contains its own blue tub. Only draw the bather
  // and foam above the rim of the companion's freestanding bath.
  int rim=dest.Bottom-Round(dest.Height*.45);
  g.SetClip(Rectangle.FromLTRB(95, species==0?168:189,330,rim));
  DrawCare(g,species,1,time,212,rim+(species==0?53:51),species==0?174:156,false);
  g.Restore(state);
 }
 void CheckFurniture(){
  Check(testing&&homeItems.Count==23,"isolated furniture check");
  if(outside)Toggle();
  bond[0]=120;
  using(var sheet=new Bitmap(6*164,4*173))
  using(var view=Graphics.FromImage(sheet)){
   view.Clear(Color.FromArgb(207,231,224));
   int index=0;
   foreach(var row in homeItems){
    string id=row[1];var art=IconArt(id);
    Check(art.Width<=40&&art.Height<=40&&Pixels(art).All(p=>p==0||(uint)p>>24==255),"hard edges "+id);
    UseFurniture(id);
    if(id=="toy_ball"||id=="toy_mouse"){
     Check(outside&&toy!=null,"desktop toy");Toggle();continue;
    }
    Check(AtSlot(Slot(id))==id,"item slot "+id);
    var box=ItemBounds(id);
    tick=started+18;
    using(var b=DisplayFrame())view.DrawImageUnscaled(b,index%6*164+11,index/6*173+10);
    tick=until;
    bool hit=false;
    for(int y=box.Top;y<box.Bottom&&!hit;y+=3)
     for(int x=box.Left;x<box.Right&&!hit;x+=3)hit=ItemAt(new Point(x,y))==id;
    Check(hit,"item click "+id);
    index++;
   }
   foreach(string id in new[]{"sofa","bathtub","daybed"}){
    UseFurniture(id);tick=until+1;
    using(var b=DisplayFrame())view.DrawImageUnscaled(b,index%6*164+11,index/6*173+10);
    index++;
   }
   sheet.Save("furniture-room.png");
  }
  using(var sheet=new Bitmap(4*282,4*300))
  using(var view=Graphics.FromImage(sheet)){
   view.Clear(Color.FromArgb(207,231,224));
   for(int i=0;i<16;i++){
    Pick(i,false);UseFurniture(new[]{"sofa","bathtub","daybed","window_seat","aquarium","shelf","lamp","tv"}[i%8]);
    tick=started+13;
    using(var b=DisplayFrame())Stamp(view,b,new Rectangle(i%4*282,i/4*300,282,300));
   }
   sheet.Save("furniture-pets.png");
  }
  for(int slot=0;slot<3;slot++)RemoveItem(slot);
  Check(!Decorated,"remove items");
 }
}
