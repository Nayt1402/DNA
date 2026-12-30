# DNA

**Personal activity dashboard for Windows 11 x64** · **Статистика активности за компьютером**

[Download / Скачать](https://github.com/Nayt1402/DNA/releases) · [Русский](#русский) · [Build / Сборка](#build--сборка) · [Detailed notes / Подробности](README.txt)

## English

See how your day splits between apps, games and music. Compare time periods, check mouse travel and explore the optional keyboard heatmap. Your two leading categories shape a profile with 199 status descriptions and a gallery of 100 levels.

| View | What to look for |
| --- | --- |
| Apps & games | Right-click an app to change its category. Overlapping activity can make totals exceed wall-clock time. |
| Keyboard & mouse | Enable the key map and hover over a key for its count. Mouse distance assumes 800 DPI. |
| Evolution | Search the status descriptions and see how your category mix affects your profile. |

### Start and stop

1. Exit the old version via **Settings → Exit DNA**. Back up `%LOCALAPPDATA%\NightDNA` before switching builds.
2. Choose **1.0.0 Recovery**. Run Setup or extract the entire Windows ZIP and open `DNA.exe`. Keep the DLLs and folders alongside it. Choose English or Russian on first launch.
3. Closing the window keeps the counters running in the tray. Use Pause to stop counting. If the window never opens, run `Start-DNA.cmd` in the application folder and inspect `%LOCALAPPDATA%\NightDNA\startup.log`.

### Data and limits

Per-key statistics are optional and stored as counts without typed text or key order. After 60 seconds without input DNA marks idle time. Games and VPN can count in the background. Music detection depends on Windows media and audio sessions. Versions 0.10.0 and 1.0.0 share local data in `winui.json` and its backup. Earlier history can be imported from 0.9.4. Avoid running two builds together.

## Русский

DNA показывает время в программах, играх и музыкальных плеерах. Сравнивайте периоды, смотрите активность мыши и включайте карту клавиш по желанию. Две ведущие категории определяют статус профиля. В «Эволюции» есть поиск по 199 описаниям и галерея из 100 уровней.

### Первый запуск

1. В старой версии выберите **Настройки → Выйти из DNA**. Перед сменой сборки сохраните копию папки `%LOCALAPPDATA%\NightDNA`.
2. В релизе **1.0.0 Recovery** скачайте установщик или полностью распакуйте архив для Windows и откройте `DNA.exe`. Оставьте библиотеки и подпапки рядом с ним. Язык можно поменять в настройках.
3. Крестик скрывает окно в трей. Чтобы приостановить подсчёт, нажмите «Пауза». Если окно не появляется, запустите `Start-DNA.cmd` из папки программы. Журнал запуска находится в `%LOCALAPPDATA%\NightDNA\startup.log`.

### Как читать статистику

- Категорию приложения можно сменить правой кнопкой мыши. Периоды работы могут пересекаться. После 60 секунд без ввода начинается простой. Игры и VPN могут учитываться в фоне. Для музыки важны данные медиасеанса Windows.
- Включите карту клавиш и наведите указатель на клавишу. Сохраняются счётчики без текста и порядка нажатий. Расстояние мыши рассчитано для 800 DPI.
- Версии 0.10.0 и 1.0.0 используют общие файлы `winui.json` и `winui.json.bak`. Возможен импорт из 0.9.4. Не запускайте две версии одновременно.

## Build / Сборка

Windows x64 · .NET 8 SDK · Windows SDK · Visual Studio 2022 Windows build tools · WinUI 3

```bat
build.cmd
```

Runs the model tests and publishes to `publish\DNA.exe`. NuGet access is required. The Windows builds are unsigned. See [third-party notices](notices/NOTICE.txt).

Сценарий запускает тесты модели и собирает приложение в `publish\DNA.exe`. Нужен доступ к NuGet. Сборки без цифровой подписи. [Сведения о компонентах](notices/NOTICE.txt).
