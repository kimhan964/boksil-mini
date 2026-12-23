using System;
using System.Drawing;

partial class Mini {
 enum Course { Main, Snack, Drink }
 sealed class Meal {
  public readonly string Name;
  public readonly Course Group;
  public readonly Bitmap Art;
  public Meal(string name,Course group,params string[] grid){
   Name=name;Group=group;
   // Cocoa outline, cream, caramel, berry, leaf and porcelain shades.
   const string ink="#wctbyoOpPrgldBCD";
   int[] rgb={0x572f2a,0xfffdf1,0xffebca,0xe0ad89,0x984c32,
    0xffdb66,0xffa644,0xe16b2c,0xffadb2,0xc95768,0xf0545f,
    0x528353,0xaad867,0x38434a,0x6399c0,0xbfe8ed,0x406596};
   Art=new Bitmap(grid[0].Length,grid.Length);
   for(int y=0;y<grid.Length;y++){
    if(grid[y].Length!=Art.Width)throw new ArgumentException(name);
    for(int x=0;x<Art.Width;x++){
     if(grid[y][x]=='.')continue;
     int color=rgb[ink.IndexOf(grid[y][x])];
     Art.SetPixel(x,y,Color.FromArgb(color|unchecked((int)0xff000000)));
    }
   }
  }
  public void Draw(Graphics g,int x,int bottom){
   int w=Art.Width*3,h=Art.Height*3;
   Stamp(g,Art,new Rectangle(x-w/2,bottom-h,w,h));
  }
 }
 static readonly Meal[] menuMeals={
  new Meal("당근 수프",Course.Main,
   "......tt....t.......",
   ".....t.....t........",
   "......t.....t.......",
   ".............gg.gg..",
   ".....#######glgglg..",
   "...##wwwwwwwgllgg##.",
   "..#wwbbboooobggbww#.",
   ".#wbooooyyyoooooobw#",
   "#wbOoyywwwyyooyyOob#",
   "#cwoyywwygglwwwyyow#",
   "#ccwoyyyyglgyyyoowc#",
   "#pccwwwooooooowwwcp#",
   ".#PpccwwwwwwwwccpP#.",
   ".#PrppccccccccppPr#.",
   "..#PrpppwppwpppPr#..",
   "...#PrpppwwpppPr#...",
   "....##PrrrrrrP##....",
   "......########......"),
  new Meal("참치 주먹밥",Course.Main,
   ".......######.......",
   "......#wwwwww#......",
   ".....#wwwwwwcw#.....",
   "....#wwwwcwwwww#....",
   "....#wcwwwwwwcw#....",
   "...#wwwwwppwwwww#...",
   "..#wwwcwprrpwwwcw#..",
   "..#wcwwwwwwwwwwww#..",
   ".#wwwwwwwwwwwcwwct#.",
   ".#wwwcwwwwwwwwwwwt#.",
   "#wwwwww######wwcwwt#",
   "#wwcww#ggddgd#wwwcc#",
   "#wwwww#dgddgd#cwcct#",
   "#wcwww#dgdgdd#wwctt#",
   "#cwwcc#dddgdd#ccttt#",
   ".#tttt#dddddd#tttt#.",
   "..################.."),
  new Meal("허브 오믈렛",Course.Main,
   ".............gg..gg..",
   "............glgggllg.",
   "......######gllgllg..",
   "....##yyyyyyoglggo#..",
   "...#yywwwyyyyoggyyo#.",
   "..#ywwyyrryyrryyyyoo#",
   "..#yyyyrrrrrrrpyyyoo#",
   ".#yyyyrpyyrryyrryooo#",
   ".#yyyyyyyyyyyyyoooOb#",
   "##yoyyyyyyyoooooObbw#",
   "#w#oooooooOOOOObb#cw#",
   "#ww#############cwwC#",
   ".BCwwwwccccccwwwwCCB.",
   "..BBCCwwwwwwwwwCCBB..",
   "....BBBBBBBBBBBBB...."),
  new Meal("산딸기 타르트",Course.Snack,
   ".........gg.gg......",
   "........gllglg......",
   ".......ggllgggg.....",
   ".......#rrgrrr#.....",
   "......#rpwrrypr#....",
   "...###prrryrrrr###..",
   "..#prr#ryrrryr#rrp#.",
   ".#pwryr#rrrrr#rpwrr#",
   ".#rrryrr#####rrryrr#",
   "#crrrrrrcwwwcrrrrrc#",
   "#y#####wwcccww####y#",
   "#oycyywwwwwwwwyycyo#",
   ".#OoyyycyyycyyyyoO#.",
   ".#bOooOooOooOooOob#.",
   "..#bOyoOyoOyoOyoO#..",
   "..#bbbbbbbbbbbbbb#..",
   "...##############..."),
  new Meal("도토리 쿠키",Course.Snack,
   "............###.....",
   "...........#yo#.....",
   "...........#ob#.....",
   ".......####Oob###...",
   ".....##ooyyoOooOb#..",
   "....#oyyoOOoooObb#..",
   "...#oOoooOooObbOb#..",
   "...#bOOoOOObbObb#...",
   "...#bbOObbbObb##....",
   "..#cyy##Obbb##oo#...",
   ".#cyyyyy####yoOo#...",
   ".#cyybboyyyyoOo#....",
   ".#yyybbyybboyoO#....",
   ".#oyyyyyybboyO#.....",
   "#yyyobboyooOO#......",
   "#oooooyooOO##.......",
   ".##OOOOOb##.........",
   "...######..........."),
  new Meal("귀리 팬케이크",Course.Snack,
   ".......######.......",
   "....###oooooo###....",
   "...#yyyoowwwwOooy#..",
   "..#yyyyowwwwyOOoyy#.",
   ".#yywwwOoOyyOObooyo#",
   ".#yyyyyyoOOOOOOoyoo#",
   "#OoyyyyoOoooooOOooO#",
   "#boooooOooooooOboOb#",
   ".#bbbbOObbbbbbObbb#.",
   "#yyyyyObyyyyyyOyyyo#",
   "#OooooObooooooooooO#",
   ".#bbbbbbbbbbbbbbbb#.",
   "#yyyyyyyyyyyyyyyyyo#",
   ".#bbbbbbbbbbbbbbb#C#",
   "#ww##############ww#",
   ".BCwwwwwwwwwwwwwwCB.",
   "..BBCCCCCCCCCCCCBB..",
   "....BBBBBBBBBBBB...."),
  new Meal("포근한 우유",Course.Drink,
   ".....########.....",
   "....#BBBBBBBB#....",
   "....#CwCCwCCB#....",
   ".....#wwwwwc#.....",
   "....#wwwwwwtc#....",
   "...#wwwwwwwctc#...",
   "..#wwwwwwwwwctc#..",
   "..#wCCCCCCCCCCB#..",
   "..#CBBBBBBBBBBB#..",
   "..#CBwwBBwwBBDB#..",
   "..#CBwwwwwwBBDB#..",
   "..#CBBwwwwBBBDB#..",
   "..#CBBBwwBBBBDB#..",
   "..#CBBBBBBBBBBB#..",
   "..#wCCCCCCCCCCB#..",
   "..#wwwwwwwwwctc#..",
   "...#tttttttttt#...",
   "....##########...."),
  new Meal("수박 주스",Course.Drink,
   "............####....",
   "...........#ppp#....",
   ".##......#pr#.......",
   ".gl##...#pr#........",
   ".glyr##.###.........",
   ".glwrrr##p########..",
   "..glwrdr#p#wwwwww#..",
   "..glwrrr###pprppB#..",
   "...glwwrr#prwwprB#..",
   "...#gllg#rrppprrB#..",
   "....#gg#pprrrrdr#...",
   "....#Crrdrrdrrrr#...",
   "....#Crrrdrrrrrr#...",
   ".....#prrrrrrrr#....",
   ".....#ccccccccc#....",
   ".....#llgglllgg#....",
   ".....#ggggggggg#....",
   "......#########....."),
  new Meal("말차 라테",Course.Drink,
   ".....t.....t.........",
   "......t.....t........",
   ".....t.....t.........",
   "....#########........",
   "..##wwwwwwwww##......",
   ".#wggglllllgggw#.....",
   "#wgllywwlwwyllgw#....",
   "#wglllwwwwwlllgw####.",
   "#CwggllwwwllggwC#ccw#",
   "#CCwwggglgggwwCC#..c#",
   "#CwCCwwwwwwwCCCB#..c#",
   "#CwCCCCCCCCCCCBB#..c#",
   "#CwCCCCgllgCCCBB#ccw#",
   ".#CwCgllggCCCBDB####.",
   ".#CCCgggCCCCCBDB#....",
   "..#CCCCCCCCCBBB#.....",
   "...#BBBBBBBBBB#......",
   "....##########.......")
 };
 Meal serving;
 void Feed(Meal meal){
  Care(meal.Group==Course.Drink?Drink:0);
  serving=meal;Earn("hand_feed");
 }
 // Muzzle positions in the 61x64 desktop grid, relative to the standing anchor.
 static readonly int[] biteX={6,7,6,8,7,6,13,12,9,8,10,6,4,6,5,5};
 static readonly int[] biteHeight={19,25,25,25,24,25,23,22,20,22,22,24,22,23,23,23};
 void DrawMeal(Graphics g,int cx,int foot){
  // Both modes use the same three-pixel grid before the final device scaling.
  double age=Age()+fraction;
  DrawAction(g,species,Idle,age*.05,cx,foot,outside?176:156,false);
  double beat=age%35;
  double take=Pulse((beat-3)/26);
  double scale=outside||species==0?1:.91;
  int height=Math.Max(serving.Art.Height,Round(biteHeight[species]*scale));
  int lift=3*Round((height-serving.Art.Height+1)*take);
  int x=cx+3*Round(biteX[species]*scale*(.72+.28*take));
  serving.Draw(g,x,foot+3-lift);
  if(beat>=18&&beat<28)Star(g,Math.Min(cx+69,x+33),foot-height*3-3*Round((beat-18)/2));
 }
}
