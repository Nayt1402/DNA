using Windows.Foundation;
using Microsoft.UI.Xaml.Media.Imaging;
namespace Night;
sealed partial class App {
 static bool paper,violet;
 readonly Grid sky=new(){IsHitTestVisible=false};
 readonly Image brand=new(){Width=26,Height=26};
 readonly StackPanel brandLine=Row(12);
 void SetMark(){
  string path=Path.Combine(AppContext.BaseDirectory,"DNA.ico");
  win.AppWindow.SetIcon(path);
  brand.Source=new BitmapImage(new Uri(Path.Combine(AppContext.BaseDirectory,"Ribbon.png")));
  var prev=tray.Icon;tray.Icon=new System.Drawing.Icon(path,32,32);prev?.Dispose();
 }
 static SolidColorBrush SurfaceBrush(bool active=false)=>paper?B(active?0xcad9ffu:0xffffffu,active?(byte)248:(byte)205):violet?B(active?0x66469du:0x27173fu,active?(byte)232:(byte)192):B(active?0x393941u:0x17171bu,active?(byte)240:(byte)171);
 void Theme(){
  paper=l.Surface==1;violet=l.Surface==2;
  root.RequestedTheme=paper?ElementTheme.Light:ElementTheme.Dark;
  uint[] colors=paper?[0x274fc1,0x006a61,0x8c4f1b,0x5742ad,0x9b336d]:violet?[0x92ceff,0x79efd7,0xffd5a5,0xdfb2ff,0xffa7dd]:[0xbacfff,0x71e0cb,0xf3dbbc,0xd5d3ff,0xe7a6ce];
  accent=C(colors[Math.Clamp(l.Theme,0,4)]);
  var fg=paper?C(0x171d31):Colors.White;
  var bar=win.AppWindow.TitleBar;bar.ButtonForegroundColor=bar.ButtonHoverForegroundColor=fg;
  bar.ButtonHoverBackgroundColor=paper?C(0xd9e1ef):C(0xffffff,35);
  brandLine.Children.Clear();brandLine.Children.Add(brand);brandLine.Children.Add(Text("D N A",15,245,true));brandLine.Children.Add(Text(" /   1.0.0",12,160));
  dock.Background=B(paper?0xf9fbffu:violet?0x201133u:0x17171bu,245);
  dock.BorderBrush=White(44);frame.BorderBrush=White(45);
  if(!l.Glass)win.SystemBackdrop=null;else if(win.SystemBackdrop==null)win.SystemBackdrop=new DesktopAcrylicBackdrop();
  byte a=l.Glass?(byte)229:(byte)255;
  var grad=new LinearGradientBrush{StartPoint=new(0,0),EndPoint=new(1,.92)};
  uint[] tones=paper?[0xd8e3f6,0xfafcff,0xecebf7,0xfbfafa]:violet?[0x331853,0x110a21,0x261144,0x0e0818]:[0x262730,0x09090d,0x19191e,0x060609];
  for(int i=0;i<4;i++)grad.GradientStops.Add(new(){Offset=i/3d,Color=C(tones[i],a)});
  root.Background=grad;
  Atmosphere();
 }
}
