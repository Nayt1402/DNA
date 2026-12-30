namespace Night;
sealed partial class App {
 int evolutionTab;
 TextBlock Wrap(string value,double size=14){
  var t=Text(value,size,211);t.TextWrapping=TextWrapping.Wrap;t.TextTrimming=TextTrimming.None;t.LineHeight=size*1.48;return t;
 }
 void StatusIndex(){
  var all=l.Sum();var entries=l.Guide().ToArray();var current=entries.Single(e=>e.Name==l.Role(all));
  var box=Stack(9);
  box.Children.Add(Text(T("ТВОЙ СТАТУС  •  ЗА ВСЁ ВРЕМЯ","YOUR STATUS  •  ALL TIME"),11,174,true));
  var name=Text(current.Name,24,255,true);name.Foreground=new SolidColorBrush(accent);box.Children.Add(name);
  box.Children.Add(Wrap(current.Meaning,16));
  long[] times=l.Totals(all);
  foreach(var i in Enumerable.Range(0,12).Where(i=>i!=4&&times[i]>0).OrderByDescending(i=>times[i]).Take(2)){
   box.Children.Add(Pair(Text(Cat(i)),Number(Time(times[i]),16)));
   box.Children.Add(Bar((double)times[i]/Enumerable.Range(0,12).Where(k=>k!=4).Max(k=>times[k]),accent));
  }
  if(current.Mode is 1 or 2){
   double part=(double)all.Hours.Skip((current.Mode-1)*6).Take(6).Sum()/Math.Max(1,all.Active);
   box.Children.Add(Text(T("Доля активности в эти часы","Active time in this window")+"   "+part.ToString("P1")));
  }
  Add(Panel(box));
  var rules=new Expander{Header=T("Как DNA выбирает статус?","How does DNA choose a status?"),HorizontalAlignment=HorizontalAlignment.Stretch,HorizontalContentAlignment=HorizontalAlignment.Stretch};
  rules.Content=Wrap(T("DNA сравнивает время в программах. VPN и «Другое» пропускаются. Если вторая категория набрала хотя бы 50% времени первой, получается парный статус. От 90% включительно это равная пара. Иначе выбирается одиночный статус. При 5 часах активности и более он может смениться ночным или утренним, если на один из этих промежутков приходится хотя бы 80% активности. Названия образные. DNA не читает сайты и переписку.",
   "DNA ranks time in apps, excluding VPN and Other. A second category with at least 50% of the leader’s time creates a pair. At 90% or more it is a balanced pair. Otherwise a solo status applies. After five active hours, a night or morning status takes priority over a solo one if that window accounts for at least 80% of active time. The titles are playful. DNA does not read websites or messages."));
  Add(rules);
  Section(T("Все статусы","All statuses")+"   ·   "+entries.Length);
  var search=new TextBox{PlaceholderText=T("Название статуса или категория","Search by status or category")};Add(search);
  int offset=0;var results=Stack(9);Add(results);
  void List(){
   results.Children.Clear();string q=search.Text.Trim();
   var matches=entries.Where(x=>q.Length==0||x.Name.Contains(q,StringComparison.CurrentCultureIgnoreCase)||x.Id.Contains(q,StringComparison.CurrentCultureIgnoreCase)||Cat(x.Lead).Contains(q,StringComparison.CurrentCultureIgnoreCase)||(x.Other>=0&&Cat(x.Other).Contains(q,StringComparison.CurrentCultureIgnoreCase))).OrderBy(x=>x.Name).ToArray();
   if(matches.Length==0){results.Children.Add(Text(T("Совпадений нет","No results")));return;}
   var pager=Row();
   var prev=Btn("‹",()=>{offset-=10;List();});prev.IsEnabled=offset>0;pager.Children.Add(prev);
   pager.Children.Add(Text($"{offset+1}–{Math.Min(offset+10,matches.Length)}  /  {matches.Length}"));
   var next=Btn("›",()=>{offset+=10;List();});next.IsEnabled=offset+10<matches.Length;pager.Children.Add(next);
   results.Children.Add(pager);
   foreach(var entry in matches.Skip(offset).Take(10)){
    var row=Stack(6);
    row.Children.Add(Text((entry==current?"●   ":"")+entry.Name,17,245,true));
    row.Children.Add(Wrap(entry.Meaning));
    var panel=Panel(row);
    if(entry==current)panel.BorderBrush=new SolidColorBrush(accent);
    results.Children.Add(panel);
   }
  }
  search.TextChanged+=(_,_)=>{offset=0;List();};List();
 }
}
