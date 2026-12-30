namespace Night;
sealed partial class App {
 string Time(long s)=>$"{s/3600:00}:{s/60%60:00}:{s%60:00}";
 string Distance(double mm)=>mm<1e6?$"{mm/1000:N1} "+T("м","m"):$"{mm/1e6:N2} "+T("км","km");
 string Cat(int i)=>l.En?new[]{"Games","Study","Social","Creative","Other","Music","Utilities","Browsers","Video","Development","Work","Launchers","VPN"}[i]:Log.Categories[i];
 void Add(UIElement e)=>page.Children.Add(e);
 void Heading(string label)=>Add(Text(label,25,250,true));
 void Section(string label){var t=Text(label,15,200,true);t.Margin=new(2,9,0,1);Add(t);}
 void LineItem(string label,string value)=>Add(Pair(Text(label,14,174),Number(value,15)));
 static Border Bar(double fraction,Color c,double height=5){
  var g=new Grid();double f=Math.Clamp(fraction,0,1);
  g.ColumnDefinitions.Add(new(){Width=new(f,GridUnitType.Star)});g.ColumnDefinitions.Add(new(){Width=new(1-f,GridUnitType.Star)});
  g.Children.Add(new Border{Background=new SolidColorBrush(c),CornerRadius=new(height/2)});
  return new Border{Child=g,Height=height,Background=White(16),CornerRadius=new(height/2)};
 }
 int StartDay()=>period switch{0=>Log.Today,1=>Log.Today-6,2=>Log.Today-DateTime.Today.Day+1,_=>0};
 void Switches(string[] labels,int current,Action<int> set){
  Add(Tiles(labels.Length,labels.Select((s,i)=>{var b=Btn(s,()=>set(i),current==i);b.Padding=new(4,9,4,9);b.HorizontalAlignment=HorizontalAlignment.Stretch;return b;}).ToArray()));
 }
 void Profile(){
  var all=l.Sum();int level=Log.Level(l.Values(all));
  var left=Stack(7);left.VerticalAlignment=VerticalAlignment.Center;
  left.Children.Add(Text(T("ЦИФРОВОЙ ПРОФИЛЬ","DIGITAL PROFILE"),11,152,true));
  left.Children.Add(Pair(Text(l.Nick=="Пользователь"?T("Пользователь","User"):l.Nick,32,255,true),Badge(level,56)));
  if(l.Title!="")left.Children.Add(Text(l.Title,14,184));
  var role=Text(l.Role(all)+"    /    "+T("Ур. ","Lv. ")+level,15,240,true);role.Foreground=new SolidColorBrush(accent);left.Children.Add(role);
  left.Children.Add(Bar(level/100d,accent));
  var art=new Viewbox{Child=Helix(),MaxWidth=520,MaxHeight=166,StretchDirection=StretchDirection.Both};
  Add(Card(Tiles(2,left,art),()=>Navigate(4)));
 }
 string[] Labels=>[T("Активное время","Active time"),T("Путь мышки","Mouse travel"),T("Клавиши","Keystrokes"),T("В играх","Gaming"),T("Клики мыши","Mouse clicks"),T("Музыка","Music"),T("Программы","Apps"),T("Рекорд сессии","Best session")];
 string Metric(Day d,int i)=>i switch{0=>Time(d.Active),1=>Distance(d.Mm),2=>d.Keys.ToString("N0"),3=>Time(l.Totals(d)[0]),4=>d.Clicks.Sum().ToString("N0"),5=>Time(l.Totals(d)[5]),6=>d.Apps.Keys.Count(n=>l.Cat(n)!=12).ToString(),_=>Time(d.Best)};
 void Metrics(bool home){
  string[] glyphs=["\uE916","\uE962","\uE765","\uE7FC","\uE8B0","\uE8D6","\uE71D","\uE9D9"];
  var cells=new List<FrameworkElement>();var values=new List<TextBlock>();
  for(int i=0;i<8;i++){
   int index=i;var box=Stack(10);var label=Text(home&&i==6?T("Программ сегодня","Apps today"):Labels[i],14,195);
   box.Children.Add(Pair(label,Glyph(glyphs[i],15)));var value=Number("");values.Add(value);
   var fit=new Viewbox{Child=value,StretchDirection=StretchDirection.DownOnly,HorizontalAlignment=HorizontalAlignment.Left};
   box.SizeChanged+=(_,e)=>value.FontSize=Math.Clamp(e.NewSize.Width*.14,22,34);
   box.Children.Add(fit);
   cells.Add(Card(box,()=>{detail=index;if(home)period=index==6?0:3;Navigate(1);}));
  }
  Add(Tiles(root.ActualWidth is >0 and <780?2:4,cells.ToArray()));
  live.Add(()=>{var d=l.Sum(home?0:StartDay());for(int i=0;i<8;i++)values[i].Text=Metric(home&&i==6?l.Sum(Log.Today):d,i);});
 }
 void Categories(Day d){
  var totals=l.Totals(d);var sum=totals.Sum();
  if(sum==0){Add(Text(T("Здесь появится время в программах.","Use apps to see your breakdown."),14,155));return;}
  var list=Stack(12);
  foreach(int i in Enumerable.Range(0,13).Where(i=>totals[i]>0).OrderByDescending(i=>totals[i])){
   var f=(double)totals[i]/sum;
   list.Children.Add(Pair(Text(Cat(i)),Text($"{Time(totals[i])}     {f:P0}",13,175)));list.Children.Add(Bar(f,accent));
  }Add(Panel(list));
 }
 void Home(){
  Profile();
  Add(Pair(Text(T("За всё время","All time"),17,240,true),Text(l.Paused?T("Пауза","Paused"):"●  "+T("Идёт подсчёт","Tracking"),13,165)));
  Metrics(true);
  var actions=Row();actions.Children.Add(Btn("−",()=>{weeks=Math.Max(4,weeks-4);Navigate(0,true);}));actions.Children.Add(Btn("+",()=>{weeks=Math.Min(24,weeks+4);Navigate(0,true);}));
  Add(Pair(Text(T("Календарь активности","Activity calendar")+"  ·  "+weeks+T(" нед."," wk"),16,225,true),actions));
  var heat=new Grid{RowSpacing=4,ColumnSpacing=4};heat.ColumnDefinitions.Add(new(){Width=new(30)});
  for(int j=0;j<weeks;j++)heat.ColumnDefinitions.Add(new());
  for(int i=0;i<7;i++){
   heat.RowDefinitions.Add(new(){Height=new(17)});var label=Text((l.En?"Mo Tu We Th Fr Sa Su":"Пн Вт Ср Чт Пт Сб Вс").Split()[i],11,150);Grid.SetRow(label,i);heat.Children.Add(label);
   for(int j=0;j<weeks;j++){
    int key=Log.Today-Log.Today%7+i-(weeks-j-1)*7;
    if(key>Log.Today)continue;
    long s=l.Days.GetValueOrDefault(key)?.Active??0;
    var tile=new Border{CornerRadius=new(4),Background=s==0?White(16):new SolidColorBrush(accent),Opacity=s==0?1:Math.Clamp(s/28800d,.18,1)};
    ToolTipService.SetToolTip(tile,DateTime.Today.AddDays(key-Log.Today).ToString("dd.MM")+"   "+Time(s));Grid.SetColumn(tile,j+1);Grid.SetRow(tile,i);heat.Children.Add(tile);
   }
  }Add(Panel(heat));Section(T("Состав твоей ДНК","Your DNA mix"));Categories(l.Sum());
 }
 void Hours(long[] hours){
  var chart=new Grid{ColumnSpacing=4,Height=114};long peak=Math.Max(1,hours.Max());
  for(int i=0;i<24;i++){
   chart.ColumnDefinitions.Add(new());
   var b=new Border{CornerRadius=new(4),VerticalAlignment=VerticalAlignment.Bottom,Height=3+105d*hours[i]/peak,Background=new SolidColorBrush(accent),Opacity=hours[i]==0?.14:.88};
   ToolTipService.SetToolTip(b,$"{i:00}:00   {Time(hours[i])}");Grid.SetColumn(b,i);chart.Children.Add(b);
  }
  var box=Stack();box.Children.Add(chart);box.Children.Add(Pair(Text("00:00",12,144),Text("23:00",12,144)));Add(Panel(box));
 }
 void Stats(){
  if(detail>=0)Add(Btn(T("‹   К обзору","‹   Overview"),()=>{detail=-1;Navigate(1);}));
  Heading(detail<0?T("Статистика","Statistics"):Labels[detail]);
  Switches([T("Сегодня","Today"),T("7 дней","7 days"),T("Месяц","Month"),T("Всё время","All time")],period,i=>{period=i;Navigate(1);});
  var d=l.Sum(StartDay());
  if(detail<0)Metrics(false);
  else{
   var value=Number("",38);Add(value);live.Add(()=>value.Text=Metric(l.Sum(StartDay()),detail));
   var daily=l.Days.Where(x=>x.Key>=StartDay()).Select(x=>x.Value).ToList();
   double Measure(Day day)=>detail switch{0=>day.Active,1=>day.Mm,2=>day.Keys,3=>l.Totals(day)[0],4=>day.Clicks.Sum(),5=>l.Totals(day)[5],6=>day.Apps.Count,_=>day.Best};
   var best=daily.MaxBy(Measure);
   if(best!=null)LineItem(T("Дневной рекорд","Best daily total"),Metric(best,detail));
   LineItem(T("Дней с активностью","Days with activity"),daily.Count(day=>Measure(day)>0).ToString());
   if(detail==1){LineItem("DPI",l.Dpi.ToString());LineItem(T("За час активности","Per active hour"),Distance(d.Active==0?0:d.Mm*3600/d.Active));}
   if(detail==4)for(int i=0;i<5;i++)LineItem(T("Левая|Правая|Колесо|Боковая 1|Боковая 2","Left|Right|Wheel|Side 1|Side 2").Split('|')[i],d.Clicks[i].ToString("N0"));
   if(detail==2){Keyboard(d);return;}
   if(detail==1||detail==4)return;
  }
  if(detail is -1 or 0 or 7){
   LineItem(T("Простой","Idle"),Time(d.Idle));LineItem(T("Смены окон","Window switches"),d.Switches.ToString("N0"));
   LineItem(T("Доля активности","Active share"),$"{(double)d.Active/Math.Max(1,d.Active+d.Idle):P1}");
   LineItem(T("Сессии","Sessions"),d.Sessions.ToString("N0"));LineItem(T("Средняя сессия","Average session"),Time(d.Measured/Math.Max(1,d.Sessions)));
   Add(Btn(T("Карта клавиатуры  ›","Keyboard map  ›"),()=>{detail=2;Navigate(1);}));
  }
  if(detail!=6){Section(T("По часам","By hour"));Hours(detail switch{3=>d.Games,5=>d.Music,_=>d.Hours});}
  if(detail is -1 or 6){Section(T("Время по категориям","Categories"));Categories(d);}
  if(detail is -1 or 3 or 5 or 6)Programs(d);
 }
 void Keyboard(Day d){
  Add(Btn(l.HeatEnabled?T("Отключить карту","Disable map"):T("Включить карту","Enable map"),()=>{l.HeatEnabled=!l.HeatEnabled;Save();Navigate(1,true);}));
  var hint=Text(T("Только локальные счётчики. Текст и порядок нажатий не сохраняются.","Local counts only. No text or key order is stored."),13,170);hint.TextWrapping=TextWrapping.Wrap;Add(hint);
  string[] names=T("Нет|Редко|Средне|Часто|Макс.","None|Low|Medium|High|Peak").Split('|');
  uint[] colors=[paper?0xdce1eau:0x303443u,0x325bb3,0x00766e,0xffb042,0xff4162];
  var legend=new List<FrameworkElement>();
  for(int i=0;i<5;i++){
   var tag=Text(names[i],12,255,true);tag.HorizontalAlignment=HorizontalAlignment.Center;tag.Foreground=B(i==0&&paper||i>2?0x141521u:0xffffffu);
   legend.Add(new Border{Background=B(colors[i]),Child=tag,Padding=new(1,7,1,7),CornerRadius=new(8)});
  }Add(Tiles(5,legend.ToArray()));
  var readout=Text("",16,248,true);var number=Number("",20);Add(Panel(Pair(readout,number),13));
  var canvas=new Canvas{Width=1150,Height=322};
  var keys=new Dictionary<int,(Border Key,TextBlock Label,string Name)>();
  int pick=-1;
  long[] ranks=[];
  void Read(){
   if(pick<0){readout.Text=T("Наведи на клавишу","Point to a key");number.Text="";return;}
   long v=d.Heat.GetValueOrDefault(pick);int band=Log.HeatBand(v,ranks);
   readout.Text=keys[pick].Name+"   ·   "+names[band];number.Text=T("Нажатий  ","Presses  ")+v.ToString("N0");
  }
  void Key(int code,double x,int y,double units=1,int height=1){
   string name=Tracker.KeyName(code);
   string brief=code switch{1=>"Esc",14=>"⌫",15=>"Tab",28 or 284=>"Enter",42 or 54=>"Shift",29 or 285=>"Ctrl",56 or 312=>"Alt",347 or 348=>"Win",58=>"Caps",57=>T("Пробел","Space"),311=>"Prt",325=>"Paus",70=>"Scr",69=>"Num",338=>"Ins",327=>"Home",329=>"Pg↑",339=>"Del",335=>"End",337=>"Pg↓",328=>"↑",331=>"←",336=>"↓",333=>"→",349=>"☰",_=>name};
   var label=Text(brief,17,255,true);label.HorizontalAlignment=HorizontalAlignment.Center;label.IsHitTestVisible=false;
   var k=new Border{Child=label,Width=units*50-4,Height=50*height-4,CornerRadius=new(9),BorderThickness=new(2),BorderBrush=White(25)};
   Canvas.SetLeft(k,50*x);Canvas.SetTop(k,y==0?0:50*y+15);canvas.Children.Add(k);keys.Add(code,(k,label,name));
   void Select(){pick=code;Read();k.BorderBrush=B(0xffffff);}
   k.PointerEntered+=(_,_)=>Select();k.Tapped+=(_,_)=>Select();
   k.PointerExited+=(_,_)=>k.BorderBrush=White(25);
  }
  void Run(int y,double x,params int[] codes){foreach(int code in codes)Key(code,x++,y);}
  Key(1,0,0);Run(0,2,59,60,61,62);Run(0,6.5,63,64,65,66);Run(0,11,67,68,87,88);
  Run(1,0,41,2,3,4,5,6,7,8,9,10,11,12,13);Key(14,13,1,2);
  Key(15,0,2,1.5);Run(2,1.5,16,17,18,19,20,21,22,23,24,25,26,27);Key(43,13.5,2,1.5);
  Key(58,0,3,1.75);Run(3,1.75,30,31,32,33,34,35,36,37,38,39,40);Key(28,12.75,3,2.25);
  Key(42,0,4,2.25);Run(4,2.25,44,45,46,47,48,49,50,51,52,53);Key(54,12.25,4,2.75);
  double left=0;foreach(int id in new[]{29,347,56,57,312,348,349,285}){double w=id==57?6.25:1.25;Key(id,left,5,w);left+=w;}
  Run(0,15.5,311,70,325);Run(1,15.5,338,327,329);Run(2,15.5,339,335,337);Key(328,16.5,4);Run(5,15.5,331,336,333);
  Run(1,19,69,309,55,74);Run(2,19,71,72,73);Key(78,22,2,1,2);Run(3,19,75,76,77);Run(4,19,79,80,81);Key(284,22,4,1,2);Key(82,19,5,2);Key(83,21,5);
  var keyboard=new Viewbox{Child=canvas,Width=Math.Clamp(root.ActualWidth-86,730,1280)};
  var board=new ScrollViewer{HorizontalScrollMode=ScrollMode.Enabled,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollMode=ScrollMode.Disabled,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled,Content=keyboard,HorizontalContentAlignment=HorizontalAlignment.Center};
  board.SizeChanged+=(_,e)=>keyboard.Width=Math.Clamp(e.NewSize.Width-4,730,1280);
  Add(board);
  Section(T("Самые частые клавиши","Top keys"));
  var top=Stack(9);Add(top);
  long previous=-1;
  live.Add(()=>{
   var updated=l.Sum(StartDay());long total=updated.Heat.Values.Sum();
   if(total==previous)return;previous=total;d=updated;
   ranks=keys.Keys.Select(k=>d.Heat.GetValueOrDefault(k)).Where(v=>v>0).Distinct().Order().ToArray();
   foreach(var (id,item) in keys){
    long count=d.Heat.GetValueOrDefault(id);int band=Log.HeatBand(count,ranks);
    item.Key.Background=B(colors[band]);item.Label.Foreground=B(band==0&&paper||band>2?0x141521u:0xffffffu);
    ToolTipService.SetToolTip(item.Key,item.Name+"   ·   "+count.ToString("N0"));
   }
   top.Children.Clear();
   foreach(var(k,v)in d.Heat.OrderByDescending(x=>x.Value).Take(12)){
    top.Children.Add(Pair(Text(Tracker.KeyName(k)),Number(v.ToString("N0"),15)));
    top.Children.Add(Bar(v/(double)Math.Max(1,d.Heat.Values.Max()),C(colors[Log.HeatBand(v,ranks)])));
   }
   Read();
  });
 }
}
