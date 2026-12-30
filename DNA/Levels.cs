using Windows.Foundation;
namespace Night;
sealed partial class App {
 int decade=-1;
 string Family(int i)=>T("Нуклеотид|Связь|Цепочка|Спираль|Хромосома|Орбита|Ядро|Созвездие|Двойная спираль|Геном","Nucleotide|Bond|Chain|Helix|Chromosome|Orbit|Nucleus|Constellation|Double helix|Genome").Split('|')[i];
 FrameworkElement Badge(int level,double size){
  int group=Math.Max(0,level-1)/10,n=level==0?0:1+(level-1)%10;
  var c=new Canvas{Width=120,Height=120,IsHitTestVisible=false};
  Color ink=C(new uint[]{0x79dcec,0x68e4b7,0x9ee06c,0x68b4ff,0xa69bff,0xf09bdf,0xffac86,0xf3cf73,0x89faff,0xffd791}[group]);
  var edge=new SolidColorBrush(ink);var bright=B(0xfafaff);var shadow=B(0x0b1021);
  Point Polar(int i,int total,double radius,double spin=0){
   var a=2*Math.PI*i/total-Math.PI/2+spin;return new(60+radius*Math.Cos(a),60+radius*Math.Sin(a));
  }
  void Ell(double x,double y,double w,double h,Brush? fill,Brush? outline,double line=2,double rot=0){
   var e=new Ellipse{Width=w,Height=h,Fill=fill,Stroke=outline,StrokeThickness=line,RenderTransformOrigin=new(.5,.5),RenderTransform=new RotateTransform{Angle=rot}};
   Canvas.SetLeft(e,x-w/2);Canvas.SetTop(e,y-h/2);c.Children.Add(e);
  }
  void Bead(Point p,double r,Brush color)=>Ell(p.X,p.Y,2*r,2*r,color,null);
  void Link(Point a,Point b,Brush color,double width=3)=>c.Children.Add(new Line{X1=a.X,Y1=a.Y,X2=b.X,Y2=b.Y,Stroke=color,StrokeThickness=width,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round});
  void Ring(int sides,double radius,double spin,Brush brush,double thickness){
   var poly=new Polygon{Points=new(),Stroke=brush,StrokeThickness=thickness,StrokeLineJoin=PenLineJoin.Round};
   for(int i=0;i<sides;i++)poly.Points.Add(Polar(i,sides,radius,spin));c.Children.Add(poly);
  }
  Ell(60,60,106,106,shadow,edge,2);
  Ell(60,60,91,91,null,new SolidColorBrush(Color.FromArgb(110,ink.R,ink.G,ink.B)));
  if(group>=3)Ring(6+group%3,43,.08*n,edge,1.3);
  if(group>=6)Ring(6+group%3,47,-.08*n,edge,1);
  if(group>=8)for(int j=0;j<4;j++)Link(Polar(j,4,43),Polar(j,4,58),bright,3);
  for(int j=0;j<n;j++){
   var p=Polar(j,n,52);Bead(p,5,shadow);Bead(p,3.8,j==0?bright:edge);
  }
  double tilt=(n-5)*.084;
  void Strand(double turn,double amp,int loops){
   Point P(int i,int side){
    double y=i*1.6-32,x=side*amp*Math.Cos(i*Math.PI*loops/40);
    return new(60+x*Math.Cos(turn)-y*Math.Sin(turn),60+x*Math.Sin(turn)+y*Math.Cos(turn));
   }
   for(int j=2;j<40;j+=4)Link(P(j,1),P(j,-1),edge,1.6);
   foreach(int side in new[]{-1,1}){
    var line=new Polyline{Points=new(),Stroke=side==1?bright:edge,StrokeThickness=4,StrokeLineJoin=PenLineJoin.Round};
    for(int j=0;j<=40;j++)line.Points.Add(P(j,side));
    c.Children.Add(line);Bead(P(0,side),3.4,bright);Bead(P(40,side),3.4,edge);
   }
  }
  switch(group){
   case 0:
    Ring(5,24,tilt,bright,4);Bead(new(60,60),6+n*.55,edge);
    for(int j=0;j<5;j++)Bead(Polar(j,5,24,tilt),4,edge);break;
   case 1:
    for(int j=0;j<3;j++){var p=Polar(j,3,26,tilt);Link(new(60,60),p,bright,5);Bead(p,8,edge);}Bead(new(60,60),10,bright);break;
   case 2:
    for(int j=0;j<6;j++){var p=Polar(j,6,26,tilt);Link(p,Polar(j+1,6,26,tilt),edge,4);Bead(p,5,j%2==0?bright:edge);}
    Ring(6,13,tilt,bright,2);break;
   case 3: Strand(tilt+.5,13,2);break;
   case 4:
    for(int j=0;j<4;j++){var p=Polar(j,4,29,.65+tilt);Link(p,new(60,60),j%2==0?edge:bright,11);Bead(p,6,j%2==0?edge:bright);}Bead(new(60,60),5,shadow);break;
   case 5:
    for(int j=0;j<3;j++)Ell(60,60,70,23,null,j==0?bright:edge,2.4,j*60+tilt*60);
    Bead(new(60,60),7,bright);Bead(Polar(1,4,35,tilt),4,edge);break;
   case 6:
    for(int j=0;j<6;j++)Bead(Polar(j,6,18,tilt),8,j%2==0?edge:bright);
    Bead(new(60,60),9,edge);Ring(6,31,tilt,bright,2);break;
   case 7:
    for(int j=0;j<7;j++){var p=Polar(j,7,30,tilt);Link(p,Polar(j+3,7,30,tilt),edge,2);Bead(p,4,bright);}
    Bead(new(60,60),6,edge);break;
   case 8:Strand(-.48+tilt,16,3);break;
   case 9:
    for(int j=0;j<8;j++){var p=Polar(j,8,37,.39);Link(p,Polar(j,8,31,.39),edge,3);Bead(p,2,bright);}
    Strand(tilt,12,2);if(level==100)Ring(8,56,.39,bright,2);break;
  }
  return new Viewbox{Child=c,Width=size,Height=size,HorizontalAlignment=HorizontalAlignment.Center};
 }
 void Gallery(){
  int level=Log.Level(l.Values(l.Sum()));if(decade<0)decade=Math.Max(0,level-1)/10;
  Add(Pair(Text(T("Твой уровень","Your level")+"   "+level+" / 100",19,250,true),Badge(level,74)));
  Add(Wrap(T("Каждое достижение открывает следующий уровень. Посмотри все десять коллекций, включая будущие эмблемы.","Each achievement unlocks the next level. Browse all ten collections, including future emblems.")));
  var buttons=new List<FrameworkElement>();
  for(int i=0;i<10;i++){
   int j=i;var b=Btn($"{10*i+1}–{10*i+10}",()=>{decade=j;Navigate(3,true);},i==decade);
   b.HorizontalAlignment=HorizontalAlignment.Stretch;b.Padding=new(3,8,3,8);buttons.Add(b);
  }Add(Tiles(5,buttons.ToArray()));Section(Family(decade));
  var cards=new List<FrameworkElement>();
  for(int i=decade*10+1;i<=decade*10+10;i++){
   var box=Stack(7);box.Children.Add(new Viewbox{Child=Badge(i,112),MaxHeight=112,StretchDirection=StretchDirection.DownOnly});
   var label=Text((level>=i?"✓  ":"")+T("Ур. ","Lv. ")+i,14,230,true);label.HorizontalAlignment=HorizontalAlignment.Center;box.Children.Add(label);
   var tile=Panel(box,9);tile.Opacity=level>=i?1:.73;
   if(i==level)tile.BorderBrush=new SolidColorBrush(accent);
   ToolTipService.SetToolTip(tile,Family(decade)+"  ·  "+i+(level>=i?T("  Открыто","  Unlocked"):T("  Ещё закрыто","  Locked")));cards.Add(tile);
  }Add(Tiles(5,cards.ToArray()));
 }
}
