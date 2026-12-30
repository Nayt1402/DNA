using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Windowing;
using Windows.Foundation;
using Windows.Graphics;
using Microsoft.UI.Text;
namespace Night;
sealed partial class App {
 readonly Grid root=new(),shell=new();
 readonly StackPanel page=new(){Spacing=14,HorizontalAlignment=HorizontalAlignment.Stretch,Margin=new(24,12,24,28)};
 readonly ScrollViewer scroll=new(){HorizontalAlignment=HorizontalAlignment.Stretch,HorizontalContentAlignment=HorizontalAlignment.Stretch,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,HorizontalScrollMode=ScrollMode.Disabled};
 readonly Border dock=new(),frame=new();
 readonly CompositeTransform entrance=new(),slide=new();
 readonly Stopwatch clock=Stopwatch.StartNew();
 readonly List<Action> live=[];
  FrameworkElement? expansion;
  double expandAt;
  void Expand(FrameworkElement element){
   if(!l.Motion)return;
   expansion=element;expandAt=clock.Elapsed.TotalSeconds;
   element.MaxHeight=0;element.Opacity=0;
  }
 readonly Dictionary<FrameworkElement,Spring> springs=new();
 class Spring{public double X=1,V,Target=1;public ScaleTransform Scale=new(){ScaleX=1,ScaleY=1};}
 bool frames,inside;
 double openedAt,closedAt,pageAt,deadline,last,mx,my;
 int tab,period,difficulty,weeks=12,detail=-1;
 string selected="";
 bool more,hiddenList;
 Color accent;
 string T(string ru,string en)=>l.En?en:ru;
 static Color C(uint rgb,byte alpha=255)=>Color.FromArgb(alpha,(byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb);
 static SolidColorBrush B(uint rgb,byte alpha=255)=>new(C(rgb,alpha));
 static SolidColorBrush White(byte a)=>B(paper?0x141c32u:violet?0xf6edffu:0xffffffu,a);
 static StackPanel Stack(double gap=6)=>new(){Spacing=gap};
 static StackPanel Row(double gap=8)=>new(){Spacing=gap,Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
 static TextBlock Text(string s,double size=14,byte alpha=245,bool bold=false)=>new(){Text=s,FontFamily=new("Segoe UI Variable Text, Segoe UI"),FontSize=size,FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,Foreground=White(alpha),VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};
 static TextBlock Number(string s,double size=25){
  var t=Text(s,size,252,true);
  t.FontFamily=new("Segoe UI Variable Display, Segoe UI");
  Microsoft.UI.Xaml.Documents.Typography.SetNumeralAlignment(t,Microsoft.UI.Xaml.FontNumeralAlignment.Tabular);
  t.CharacterSpacing=-12;
  return t;
 }
 TextBlock Glyph(string s,double size=17)=>new(){Text=s,FontFamily=new("Segoe Fluent Icons, Segoe MDL2 Assets"),FontSize=size,Foreground=new SolidColorBrush(accent),VerticalAlignment=VerticalAlignment.Center};
 static Grid Pair(FrameworkElement a,FrameworkElement b){
  Grid g=new(){ColumnSpacing=12};g.ColumnDefinitions.Add(new(){Width=new(1,GridUnitType.Star)});g.ColumnDefinitions.Add(new(){Width=GridLength.Auto});
  Grid.SetColumn(b,1);g.Children.Add(a);g.Children.Add(b);return g;
 }
 static Grid Tiles(int n,params FrameworkElement[] items){
  Grid g=new(){ColumnSpacing=10,RowSpacing=10};
  for(int i=0;i<n;i++)g.ColumnDefinitions.Add(new());
  for(int i=0;i<items.Length;i++){if(i%n==0)g.RowDefinitions.Add(new(){Height=GridLength.Auto});Grid.SetRow(items[i],i/n);Grid.SetColumn(items[i],i%n);g.Children.Add(items[i]);}return g;
 }
 static Border Panel(UIElement child,double pad=17)=>new(){Child=child,CornerRadius=new(17),Padding=new(pad),BorderThickness=new(1),BorderBrush=White(23),Background=SurfaceBrush()};
 Button Btn(object content,Action click,bool active=false){
  var b=new Button{Content=content,CornerRadius=new(11),BorderBrush=White(active?(byte)47:(byte)16),BorderThickness=new(1),Foreground=White(248),Background=SurfaceBrush(active),Padding=new(13,9,13,9),VerticalAlignment=VerticalAlignment.Center,HorizontalContentAlignment=HorizontalAlignment.Center};
  b.Click+=(_,_)=>click();
  var spring=new Spring();
  b.RenderTransformOrigin=new(.5,.5);b.RenderTransform=spring.Scale;
  void Move(double target){if(!l.Motion||!frames)return;spring.Target=target;springs[b]=spring;}
  b.PointerEntered+=(_,_)=>Move(1.005);b.PointerExited+=(_,_)=>Move(1);
  b.AddHandler(UIElement.PointerPressedEvent,new PointerEventHandler((_,_)=>Move(.963)),true);
  b.AddHandler(UIElement.PointerReleasedEvent,new PointerEventHandler((_,_)=>Move(1.004)),true);
  b.PointerCanceled+=(_,_)=>Move(1);
  return b;
 }
 Button Card(UIElement content,Action click,bool active=false){
  var b=Btn(content,click,active);b.HorizontalAlignment=HorizontalAlignment.Stretch;b.HorizontalContentAlignment=HorizontalAlignment.Stretch;b.Padding=new(16,14,16,14);b.CornerRadius=new(16);return b;
 }
 double lastScroll=-1;
 void Build(){
  scroll.ViewChanged+=(_,_)=>lastScroll=clock.Elapsed.TotalSeconds;
  root.Loaded+=(_,_)=>{Trace("Root loaded");RunDecor();};
  root.RequestedTheme=ElementTheme.Dark;
  win.Content=root;SetMark();win.ExtendsContentIntoTitleBar=true;
  win.AppWindow.TitleBar.ButtonForegroundColor=Colors.White;
  win.AppWindow.TitleBar.ButtonHoverForegroundColor=Colors.White;
  win.AppWindow.TitleBar.ButtonBackgroundColor=Colors.Transparent;
  win.AppWindow.TitleBar.ButtonInactiveBackgroundColor=Colors.Transparent;
  var area=DisplayArea.GetFromWindowId(win.AppWindow.Id,DisplayAreaFallback.Primary).WorkArea;
  int width=Math.Min(920,area.Width),height=Math.Min(810,area.Height);
  win.AppWindow.MoveAndResize(new RectInt32(area.X+(area.Width-width)/2,area.Y+(area.Height-height)/2,width,height));
  var pres=(OverlappedPresenter)win.AppWindow.Presenter;
  pres.PreferredMinimumWidth=520;pres.PreferredMinimumHeight=440;
  root.Children.Add(sky);
  root.Children.Add(shell);shell.RenderTransform=entrance;shell.RenderTransformOrigin=new(.5,.5);
  shell.RowDefinitions.Add(new(){Height=new(54)});shell.RowDefinitions.Add(new());shell.RowDefinitions.Add(new(){Height=GridLength.Auto});
  var title=brandLine;title.Margin=new(24,0,146,0);
  var drag=new Grid{Background=White(0)};drag.Children.Add(title);shell.Children.Add(drag);win.SetTitleBar(drag);
  Grid.SetRow(scroll,1);scroll.Content=page;shell.Children.Add(scroll);page.RenderTransform=slide;page.RenderTransformOrigin=new(.5,.1);
  dock.HorizontalAlignment=HorizontalAlignment.Center;dock.Margin=new(8,10,8,17);dock.CornerRadius=new(19);dock.BorderBrush=White(32);dock.BorderThickness=new(1);dock.Padding=new(6);dock.Background=B(0x212123,222);
  Grid.SetRow(dock,2);shell.Children.Add(dock);
  frame.BorderBrush=White(35);frame.BorderThickness=new(1);frame.CornerRadius=new(9);frame.IsHitTestVisible=false;root.Children.Add(frame);
  Theme();
  root.AddHandler(UIElement.PointerMovedEvent,new PointerEventHandler((_,e)=>{var p=e.GetCurrentPoint(root).Position;inside=true;mx=p.X;my=p.Y;}),true);
  root.PointerExited+=(_,_)=>inside=false;
  root.SizeChanged+=(_,args)=>{
   double margin=Math.Clamp(Math.Round(args.NewSize.Width*.027),18,54);
   page.Margin=new(margin,12,margin,28);
   title.Margin=new(margin,0,146,0);
   if((args.NewSize.Width<780)!=(args.PreviousSize.Width<780)&&tab<2)Navigate(tab,true);
   else Nav();
  };
  Navigate(0);
 }
 void Nav(){
  var bar=Row(5);
  string[] names=[T("Главная","Home"),T("Статистика","Statistics"),T("Ачивки","Awards"),T("Эволюция","Evolution"),T("Настройки","Settings")];
  string[] icons=["\uE80F","\uE9D2","\uE735","\uE81C","\uE713"];
  for(int i=0;i<5;i++){
   int id=i;var item=Row();item.Children.Add(Glyph(icons[i]));
   if(i<4&&root.ActualWidth>660)item.Children.Add(Text(names[i],13,tab==i?(byte)255:(byte)180));
   var b=Btn(item,()=>{detail=-1;Navigate(id);},tab==id);ToolTipService.SetToolTip(b,names[i]);bar.Children.Add(b);
  }dock.Child=bar;
 }
 void Navigate(int id,bool keep=false){
  double offset=keep?scroll.VerticalOffset:0;
  var locale=System.Globalization.CultureInfo.GetCultureInfo(T("ru-RU","en-US"));
  System.Globalization.CultureInfo.CurrentCulture=locale;
  root.Language=locale.Name;
  tab=id;expansion=null;live.Clear();StopProfile();profileMotion.Children.Clear();ResetSprings();page.Children.Clear();Nav();
  switch(tab){case 0:Home();break;case 1:Stats();break;case 2:Achievements();break;case 3:Evolution();break;case 4:Settings();break;}
  pageAt=keep?-10:clock.Elapsed.TotalSeconds;
  scroll.ChangeView(null,offset,null,true);RunDecor();lastScroll=-1;UpdateLive();Draw(clock.Elapsed.TotalSeconds,0);
 }
 void UpdateLive(){
  if(clock.Elapsed.TotalSeconds-lastScroll<.15)return;
  foreach(var f in live)f();
 }
 void OpenMotion(){openedAt=clock.Elapsed.TotalSeconds;Draw(openedAt,0);}
 void StartFrames(){
  if(frames||hidden||exiting)return;
  if(!l.Motion){Draw(clock.Elapsed.TotalSeconds,0);return;}
  frames=true;last=deadline=clock.Elapsed.TotalSeconds;CompositionTarget.Rendering+=Render;RunDecor();
 }
 void ResetSprings(){foreach(var s in springs.Values){s.X=s.Target=s.Scale.ScaleX=s.Scale.ScaleY=1;s.V=0;}springs.Clear();}
 void StopFrames(){
  if(frames)CompositionTarget.Rendering-=Render;
  frames=false;StopSky();StopProfile();ResetSprings();parallax.X=parallax.Y=0;
 }
 void Render(object? sender,object args){
  if(hidden||IsIconic(hwnd)||!win.AppWindow.IsVisible){StopFrames();return;}
  double now=clock.Elapsed.TotalSeconds;
  if(now+.0006<deadline)return;
  double interval=l.Fps==0?0:1d/l.Fps;
  deadline+=interval;if(deadline<now)deadline=now+interval;
  double dt=Math.Clamp(now-last,0,.05);last=now;
  Draw(now,dt);
 }
 static double SpringIn(double time)=>time>=.55?1:1-Math.Exp(-11*time)*(Math.Cos(14*time)+.79*Math.Sin(14*time));
 void Draw(double now,double dt){
  double open=l.Motion?SpringIn(now-openedAt):1;
  double p=l.Motion?SpringIn(now-pageAt):1;
  if(closing){open=1-Math.Pow(Math.Clamp((now-closedAt)/.155,0,1),2);if(open<=0){Hide();return;}}
  if(open!=1||entrance.TranslateY!=0||shell.Opacity!=1){
   shell.Opacity=Math.Clamp(open*1.35,0,1);entrance.ScaleX=entrance.ScaleY=.955+.045*open;entrance.TranslateY=(1-open)*16;
  }
  if(p!=1||slide.TranslateY!=0||page.Opacity!=1){slide.TranslateY=(1-p)*22;page.Opacity=Math.Clamp(p*1.4,0,1);}
  double x=inside&&l.Motion?Math.Clamp(mx/Math.Max(1,root.ActualWidth)-.5,-.5,.5)*8:0;
  double y=inside&&l.Motion?Math.Clamp(my/Math.Max(1,root.ActualHeight)-.5,-.5,.5)*6:0;
  double ease=1-Math.Exp(-dt*5);
  if(Math.Abs(x-parallax.X)>.02)parallax.X+=(x-parallax.X)*ease;
  if(Math.Abs(y-parallax.Y)>.02)parallax.Y+=(y-parallax.Y)*ease;
  foreach(var s in springs.Values){
   if(s.X==s.Target&&s.V==0)continue;
   for(int i=0;i<4;i++){s.V+=(490*(s.Target-s.X)-30*s.V)*dt/4;s.X+=s.V*dt/4;}
   if(Math.Abs(s.X-s.Target)<.0001&&Math.Abs(s.V)<.002){s.X=s.Target;s.V=0;}
   s.Scale.ScaleX=s.Scale.ScaleY=s.X;
  }
  if(expansion!=null){
   double u=l.Motion?Math.Clamp((now-expandAt)/.26,0,1):1;
   expansion.MaxHeight=50*(1-Math.Pow(1-u,3));expansion.Opacity=u;
   if(u>=1){expansion.MaxHeight=double.PositiveInfinity;expansion=null;}
  }
 }
}
