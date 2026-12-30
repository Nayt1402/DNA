using Microsoft.UI.Xaml.Media.Animation;
namespace Night;
sealed partial class App {
 void Programs(Day d){
  Section(T("Программы","Programs"));
  void Refresh(){Save();Navigate(1,true);}
  var buttons=Row();
  buttons.Children.Add(Btn(T("Время ↓|Время ↑|Имя","Time ↓|Time ↑|Name").Split('|')[l.Sort%3],()=>{l.Sort=(l.Sort+1)%3;Refresh();}));
  buttons.Children.Add(Btn(T("+ Добавить","+ Add"),()=>{
   using var picker=new F.OpenFileDialog{Filter="Applications|*.exe"};
   if(picker.ShowDialog()!=F.DialogResult.OK)return;
   string n=Path.GetFileName(picker.FileName).ToLowerInvariant();if(!l.Added.Contains(n))l.Added.Add(n);
   selected=n;hiddenList=false;l.Hidden.Remove(n);more=true;Refresh();
  }));
  buttons.Children.Add(Btn(hiddenList?T("Назад","Back"):T("Скрытые","Hidden"),()=>{hiddenList=!hiddenList;selected="";Refresh();}));Add(buttons);
  var apps=d.Apps.Keys.Concat(l.Pins).Concat(l.Added).Concat(l.Hidden).Distinct()
   .Where(n=>l.Hidden.Contains(n)==hiddenList&&(detail is not(3 or 5)||l.Cat(n)==(detail==3?0:5)))
   .OrderBy(n=>l.Pins.Contains(n)?l.Pins.IndexOf(n):int.MaxValue)
   .ThenBy(n=>l.Sort==2?0:d.Apps.GetValueOrDefault(n)*(l.Sort==0?-1:1)).ThenBy(n=>n).ToList();
  if(apps.Count==0)Add(Text(T("Список пуст","Nothing here yet"),14,158));
  foreach(var n in apps.Take(more?int.MaxValue:12)){
   var menu=new MenuFlyout();
   void Item(string title,Action action){var m=new MenuFlyoutItem{Text=title};m.Click+=(_,_)=>{action();Refresh();};menu.Items.Add(m);}
   Item(T("Автоматически","Automatic"),()=>l.Cats.Remove(n));
   for(int i=0;i<13;i++){int j=i;Item((i==l.Cat(n)?"✓   ":"     ")+Cat(i),()=>l.Cats[n]=j);}
   var name=Text((l.Pins.Contains(n)?"●  ":"")+n,15,243,true);
   var desc=Stack(3);desc.Children.Add(name);desc.Children.Add(Text(Cat(l.Cat(n)),12,152));
   var row=Card(Pair(desc,Number(Time(d.Apps.GetValueOrDefault(n)),16)),()=>{selected=selected==n?"":n;Navigate(1,true);},selected==n);
   row.ContextFlyout=menu;Add(row);
   if(selected!=n)continue;
   int pin=l.Pins.IndexOf(n);var controls=Row(5);
   controls.Children.Add(Btn(pin>=0?T("Открепить","Unpin"):T("Закрепить","Pin"),()=>{if(pin>=0)l.Pins.Remove(n);else l.Pins.Add(n);Refresh();}));
   void Shift(int dir){l.Pins.RemoveAt(pin);l.Pins.Insert(pin+dir,n);Refresh();}
   if(pin>0)controls.Children.Add(Btn("↑",()=>Shift(-1)));
   if(pin>=0&&pin<l.Pins.Count-1)controls.Children.Add(Btn("↓",()=>Shift(1)));
   var category=Btn(T("Категория","Category"),()=>menu.ShowAt(row));controls.Children.Add(category);
   controls.Children.Add(Btn(hiddenList?T("Вернуть","Restore"):T("Скрыть","Hide"),()=>{if(!l.Hidden.Remove(n))l.Hidden.Add(n);selected="";Refresh();}));
   var extra=new Viewbox{Child=controls,StretchDirection=StretchDirection.DownOnly,HorizontalAlignment=HorizontalAlignment.Left};Add(extra);Expand(extra);
  }
  if(apps.Count>12)Add(Btn(more?T("Свернуть","Show less"):T("Ещё","More")+"   +"+(apps.Count-12),()=>{more=!more;Navigate(1,true);}));
 }
 void Achievements(){
  var values=l.Values(l.Sum());var cells=new List<FrameworkElement>();int total=0;
  string[] dif=T("Все|Лёгкие|Средние|Сложные|Хардкор","All|Easy|Medium|Hard|Extreme").Split('|');
  for(int i=0;i<Log.Awards.Length;i++){
   var a=Log.Awards[i];
   for(int j=0;j<a.Goals.Length;j++){
    int tier=i==10||j==9?4:j<(i==1?3:4)?1:j<(i==1?6:7)?2:3;
    long goal=a.Goals[j]*(long)a.Unit;bool done=values[i]>=goal;if(done)total++;
    if(difficulty!=0&&difficulty!=tier)continue;
    var box=Stack(8);string name=T(a.Ru,a.En)+(i==10?"":"  "+"I II III IV V VI VII VIII IX X".Split()[j]);
    box.Children.Add(Pair(Text(name,15,245,true),Glyph(done?"\uE73E":"\uE72E")));
    string Fmt(long v)=>a.Unit switch{60=>Time(v),1000=>Distance(v),_=>v.ToString("N0")};
    box.Children.Add(Text(T(a.Desc,a.Label)+"   ·   "+Fmt(goal),13,180));
    box.Children.Add(Bar((double)values[i]/goal,accent));
    box.Children.Add(Pair(Text(dif[tier],12,160),Text(done?"✓":Fmt(values[i]),12,190)));
    var card=Panel(box);card.Opacity=done?1:.76;cells.Add(card);
   }
  }
  Heading(T("Достижения","Achievements")+"   "+total+" / 101");Switches(dif,difficulty,i=>{difficulty=i;Navigate(2);});Add(Tiles(2,cells.ToArray()));
 }
 void Evolution(){
  Heading(T("Эволюция","Evolution"));
  Switches([T("По неделям","Weekly"),T("Статусы","Statuses"),T("100 уровней","100 levels")],evolutionTab,i=>{evolutionTab=i;Navigate(3);});
  if(evolutionTab==1){StatusIndex();return;}
  if(evolutionTab==2){Gallery();return;}
  Profile();
  Add(Btn(T("Почему у меня этот статус?","Why this status?"),()=>{evolutionTab=1;Navigate(3);}));
  Section(T("Твоя ДНК по неделям","Weekly DNA"));
  for(int i=0;i<weeks;i++){
   int start=Log.Today-Log.Today%7-7*i;var d=l.Sum(start,start+6);
   var box=Stack(7);box.Children.Add(Pair(Text(i==0?T("Эта неделя","This week"):DateTime.Today.AddDays(start-Log.Today).ToString("dd.MM.yyyy"),14,165),Text(Time(d.Active))));
   box.Children.Add(Text(d.Apps.Count==0?T("Нет данных","No data"):l.Role(d),17,235,true));
   var mix=l.Totals(d);long sum=mix.Sum();
   if(sum>0){
    var stripe=new Grid{ColumnSpacing=2,Height=6};int j=0;
    foreach(int cat in Enumerable.Range(0,13).Where(c=>mix[c]>0)){
     stripe.ColumnDefinitions.Add(new(){Width=new(mix[cat],GridUnitType.Star)});
     var mark=new Border{Background=new SolidColorBrush(accent),Opacity=1-.055*j,CornerRadius=new(3)};
     ToolTipService.SetToolTip(mark,Cat(cat)+"  "+Time(mix[cat]));Grid.SetColumn(mark,j++);stripe.Children.Add(mark);
    }box.Children.Add(stripe);
   }Add(Panel(box));
  }
 }
 string? draftNick,draftTitle;
 void Settings(){
  Heading(T("Настройки","Settings"));Section(T("Цифровой профиль","Digital profile"));
  var nick=new TextBox{Text=draftNick??l.Nick,PlaceholderText=T("Никнейм","Nickname"),MaxLength=36};
  var title=new TextBox{Text=draftTitle??l.Title,PlaceholderText=T("Подпись","Tagline"),MaxLength=80};
  nick.TextChanged+=(_,_)=>draftNick=nick.Text;title.TextChanged+=(_,_)=>draftTitle=title.Text;
  Add(Tiles(2,nick,title));
  Add(Btn(T("Сохранить профиль","Save profile"),()=>{
   if(!string.IsNullOrWhiteSpace(nick.Text))l.Nick=nick.Text.Trim();l.Title=title.Text.Trim();draftNick=draftTitle=null;
   if(Save())Navigate(0);
  },true));
  Add(Btn(T("Коллекция эмблем  ·  100 уровней","Emblem collection  ·  100 levels"),()=>{evolutionTab=2;Navigate(3);}));
  Section(T("Оформление","Appearance"));
  Switches([T("Чёрное","Black"),T("Белое","White"),T("Фиолетовое","Violet")],l.Surface,i=>{l.Surface=i;Theme();Save();Navigate(4,true);});
  Section(T("Цвет свечения","Glow color"));
  Switches(["Cloud","Lagoon","Pearl","Dusk","Orbit"],l.Theme,i=>{l.Theme=i;Theme();Save();Navigate(4,true);});
  Section(T("Частота анимаций  ·  в трее 0 FPS","Animation rate  ·  0 FPS in tray"));
  int[] rates=[0,60,120,144];Switches([T("Авто · Гц","Auto · Hz"),"60 FPS","120 FPS","144 FPS"],Array.IndexOf(rates,l.Fps),i=>{l.Fps=rates[i];deadline=0;Save();Navigate(4,true);});
  void Toggle(string label,bool state,Action flip){
   var sw=new ToggleSwitch{IsOn=state,OnContent="",OffContent="",MinWidth=56};
   sw.Toggled+=(_,_)=>{flip();Save();};Add(Pair(Text(label,15),sw));
  }
  Toggle(T("Анимации и фон","Animations and backdrop"),l.Motion,()=>{l.Motion=!l.Motion;StopFrames();Sync();});
  Toggle(T("Размытие фона","Acrylic background"),l.Glass,()=>{l.Glass=!l.Glass;Theme();});
  Toggle(T("Карта клавиатуры","Keyboard map"),l.HeatEnabled,()=>l.HeatEnabled=!l.HeatEnabled);
  Toggle(T("Пауза подсчёта","Pause tracking"),l.Paused,()=>{l.Paused=!l.Paused;tracker.Reset();input.Reset();});
  Section(T("Язык","Language"));Switches(["Русский","English"],l.En?1:0,i=>{l.En=i==1;Save();Navigate(4,true);});
  Section("Windows");
  Add(Btn(T("Автозапуск","Start with Windows")+(Startup()?T("  ·  вкл.","  ·  on"):T("  ·  выкл.","  ·  off")),ToggleStartup));
  Add(Btn(T("Папка статистики","Statistics folder"),()=>Process.Start(new ProcessStartInfo(Log.Folder){UseShellExecute=true})));
  Add(Btn(T("Выйти из DNA","Exit DNA"),Quit));
 }
}
