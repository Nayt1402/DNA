using Microsoft.UI.Xaml.Media.Animation;
namespace Night;
sealed partial class App {
 // Only transforms and opacity are animated. No per-frame measurement or layout.
 readonly Storyboard backdropMotion=new();
 readonly Storyboard profileMotion=new();
 readonly TranslateTransform parallax=new();
 bool skyPlaying,profilePlaying,decorFailed;
 void Animate(Storyboard board,FrameworkElement target,string property,double seconds,Func<double,double> value){
  var animation=new DoubleAnimationUsingKeyFrames{Duration=new Duration(TimeSpan.FromSeconds(seconds)),RepeatBehavior=RepeatBehavior.Forever};
  for(int j=0;j<=20;j++)animation.KeyFrames.Add(new LinearDoubleKeyFrame{
   KeyTime=KeyTime.FromTimeSpan(TimeSpan.FromSeconds(seconds*j/20)),Value=value(j*Math.PI/10)});
  Storyboard.SetTarget(animation,target);Storyboard.SetTargetProperty(animation,property);board.Children.Add(animation);
 }
 void RunDecor(){
  if(!frames||!l.Motion||hidden||exiting||!root.IsLoaded||decorFailed)return;
  try{
  if(!skyPlaying&&backdropMotion.Children.Count>0){backdropMotion.Begin();skyPlaying=true;}
  if(!profilePlaying&&profileMotion.Children.Count>0){profileMotion.Begin();profilePlaying=true;}
  }catch(Exception e){decorFailed=true;Trace("Animation: "+e);}

 }
 void StopProfile(){if(profilePlaying)profileMotion.Stop();profilePlaying=false;}
 void StopSky(){if(skyPlaying)backdropMotion.Stop();skyPlaying=false;}
 Canvas Strand(bool large){
  double width=large?2100:312,half=large?265:35,center=large?280:58,period=large?42:7;
  int count=large?87:35;
  var board=large?backdropMotion:profileMotion;
  var canvas=new Canvas{Width=width,Height=2*center,IsHitTestVisible=false};
  Color other=paper?C(0x188793):violet?C(0x88baff):C(0x78bfc2);
  Brush first=new SolidColorBrush(accent),second=large?new SolidColorBrush(other):White(235);
  var cross=large?new SolidColorBrush(accent):White(94);
  for(int i=0;i<count;i++){
   double x=4+(width-8)*i/(count-1),phase=i*(large?.107:.241);
   double seed=Math.Sin(phase);
   var rod=new Border{Width=large?1.8:1.3,Height=half*2,Background=cross,Opacity=large?.37:.76,
    RenderTransformOrigin=new(.5,.5),RenderTransform=new ScaleTransform{ScaleY=seed}};
   Canvas.SetLeft(rod,x-rod.Width/2);Canvas.SetTop(rod,center-half);canvas.Children.Add(rod);
   Animate(board,rod,"(UIElement.RenderTransform).(ScaleTransform.ScaleY)",period,t=>Math.Sin(t+phase));
   void Particle(int side,Brush brush){
    double r=large?5:3;
    var bead=new Ellipse{Width=r*2,Height=r*2,Fill=brush,RenderTransform=new TranslateTransform{Y=side*seed*half}};
    Canvas.SetLeft(bead,x-r);Canvas.SetTop(bead,center-r);canvas.Children.Add(bead);
    Animate(board,bead,"(UIElement.RenderTransform).(TranslateTransform.Y)",period,t=>side*half*Math.Sin(t+phase));
    Animate(board,bead,"Opacity",period,t=>.65+.35*side*Math.Cos(t+phase));
   }
   Particle(1,first);Particle(-1,second);
  }
  return canvas;
 }
 Canvas Helix()=>Strand(false);
 void Atmosphere(){
  StopSky();backdropMotion.Children.Clear();sky.Children.Clear();
  sky.RenderTransform=parallax;
  void Veil(Color tint,double time,double phase){
   var glow=new RadialGradientBrush();
   glow.GradientStops.Add(new(){Offset=0,Color=Color.FromArgb((byte)(paper?35:53),tint.R,tint.G,tint.B)});
   glow.GradientStops.Add(new(){Offset=1,Color=Color.FromArgb(0,tint.R,tint.G,tint.B)});
   var mist=new Ellipse{Fill=glow,Opacity=.51,RenderTransform=new TranslateTransform{X=120*Math.Cos(phase),Y=110*Math.Sin(phase)}};
   sky.Children.Add(mist);
   Animate(backdropMotion,mist,"(UIElement.RenderTransform).(TranslateTransform.X)",time,t=>260*Math.Cos(t+phase));
   Animate(backdropMotion,mist,"(UIElement.RenderTransform).(TranslateTransform.Y)",time,t=>170*Math.Sin(t+phase));
   Animate(backdropMotion,mist,"Opacity",time,t=>.56+.25*Math.Cos(t+phase));
  }
  Veil(accent,26,.1);Veil(violet?C(0x6a72fe):paper?C(0x309dab):C(0x4288ac),37,3.3);
  var plane=new Canvas{Width=1400,Height=930,Opacity=paper?.067:violet?.105:.084};
  var strand=Strand(true);strand.RenderTransformOrigin=new(.5,.5);strand.RenderTransform=new RotateTransform{Angle=-31};
  Canvas.SetLeft(strand,-350);Canvas.SetTop(strand,185);plane.Children.Add(strand);
  var view=new Viewbox{Child=plane,Stretch=Stretch.UniformToFill};
  sky.Children.Add(view);
  RunDecor();
 }
}
