using System;
using System.Drawing;

partial class Mini {
 // Reference ink heights on the desktop's 61 x 64 grid, measured without
 // transparent margins. These are vertical anchors, never a stretch to fit.
 static readonly int[] standRows={53,49,49,49,49,49,49,48,49,49,49,49,48,49,48,49};
 const int DotWidth=61, DotHeight=64, DesktopWidth=183;
 static int StandingHeight(int id){return standRows[id]*6;}
 // At small window sizes, adjacent drawing scales can round to different screen rows.
 // Match the reference outline in the actual room, keeping both axes equal.
 static int RoomWidth(int id){
  if(id==0)return 188;
  if(id==9)return 167;
  if(id==12||id==14)return 172;
  return 168;
 }
 int ActionWidth(int id,int size,bool preview){
  return preview?size:outside?DesktopWidth:RoomWidth(id);
 }
 static Bitmap Upright(Bitmap src,int id){
  return Ground(src,StandingHeight(id)/(double)src.Height);
 }
 // The primary and marking colors come from the standing art as displayed
 // by the game. Classify in RGB before the shared palette's nearest-color
 // step. A few RGB levels between sheets can otherwise change palette bins.
 const int Ivory=0xffefd8, WhiteFur=0xfff8ed, Honey=0xf6d49f,
   Peach=0xeec29c, Taupe=0xd9b39e, Gray=0xd2c1bb, Cocoa=0xa5674b;
 static int Coat(int id,int r,int g,int b){
  int warm=r-g,red=r-b;
  bool pale=r>=235&&g>=214&&b>=190&&b<=g+5&&warm<=39;
  bool neutral=r>=168&&r<=232&&g>=155&&Math.Abs(warm)<=28&&Math.Abs(g-b)<=26;
  bool gold=r>=223&&g>=167&&g<=218&&b>=122&&b<186&&g-b>=20;
  bool brown=r>=129&&r<=193&&g>=73&&g<=132&&warm>=38&&b>=50&&b<=110;
  // Do not absorb pink cheek marks or the interiors of ears into the coat.
  if(r>223&&g<193&&warm>48&&b>=g-16)return 0;
  switch(id){
   case 0:return pale?Ivory:0;
   case 1:return pale?Ivory:r>=192&&r<243&&g>=148&&g<205&&b>=126&&warm>=21&&red>=39?Taupe:0;
   case 2:return neutral&&b>=g-5?0xd4d7e0:pale?WhiteFur:0;
   case 3:return gold?Honey:pale?Ivory:0;
   case 4:case 5:return pale?Ivory:gold?Peach:0;
   case 6:return gold?Honey:pale?Ivory:brown?Cocoa:0;
   case 7:return pale?Ivory:brown?Cocoa:0;
   case 8:return r>=237&&g>=141&&g<209&&b>=65&&b<=136&&g-b>44?0xffc56f:pale?Ivory:0;
   case 9:return neutral?Gray:pale?WhiteFur:r>=97&&r<=153&&g>=78&&g<=133&&Math.Abs(g-b)<23&&warm<36?0x74605c:0;
   case 10:return r>=220&&g>=114&&g<=178&&b>=69&&b<=137&&g-b>22?0xed8776:brown?Cocoa:pale?Ivory:0;
   case 11:return pale?WhiteFur:r>=94&&r<156&&warm<37&&g>72&&Math.Abs(g-b)<24?0x74605c:0;
   case 12:return neutral?Gray:pale?Ivory:0;
   case 13:return pale?Ivory:0;
   case 14:return pale?Ivory:r>=188&&r<=240&&g>=142&&g<=202&&warm>=20&&b>=119&&red>=37?Taupe:0;
   case 15:return b>=147&&b<=218&&b-r>=40&&b-g>=34&&g>=76&&g<163&&Math.Abs(r-g)<40?0x9485bc:pale?WhiteFur:0;
   default:return 0;
  }
 }
 // Raccoon's cap is lighter than its flanks. Follow the contiguous patch
 // above the eye mask instead of lightening the tail and belly as well.
 static void RaccoonCap(int[] grid,int w){
  int gray=Gray|unchecked((int)0xff000000);
  int light=Tint(233,218,208);
  int first=Array.FindIndex(grid,p=>p!=0);
  int last=Array.FindLastIndex(grid,p=>p!=0);
  if(first<0)return;
  int start=first/w, span=last/w-start+1;
  var queue=new System.Collections.Generic.Queue<int>();
  for(int y=start;y<start+span/4;y++)
   for(int x=w/4;x<w;x++)if(grid[y*w+x]==gray){
    grid[y*w+x]=light;queue.Enqueue(y*w+x);
   }
  int[] offsets={-1,1,-w,w};
  while(queue.Count!=0){
   int i=queue.Dequeue();
   foreach(int offset in offsets){
    int j=i+offset;
    if(j<0||j>=grid.Length||grid[j]!=gray||Math.Abs(i%w-j%w)>1)continue;
    grid[j]=light;queue.Enqueue(j);
   }
  }
 }
 static Bitmap PetDots(Bitmap art,int id){
  return Quantize(art,DotWidth,DotHeight,false,id);
 }
}
