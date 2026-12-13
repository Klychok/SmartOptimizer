<div align="center">

# ⚡ SmartOptimizer v5.0

**Системный комбайн, игровой ускоритель, твикер приватности и сетевой инспектор для Windows 10 / 11**  
*All-in-One Windows 10 / 11 System Optimizer, Game Engine, Privacy Tweaker & Network Inspector*

![Platform](https://shields.io)
![Framework](https://shields.io)
![Release](https://shields.io)
![License](https://shields.io)

[🇷🇺 Русский](#-о-проекте) • [🇺🇸 English](#-about) • [📥 Скачать v5.0 / Download](https://github.com) • [📜 История версий](CHANGELOG.md)

</div>

---

## 🇷🇺 О проекте

**SmartOptimizer v5.0** — это переработанный с нуля на чистую модульную архитектуру **MVVM** системный комбайн с открытым исходным кодом для тонкой настройки, мониторинга и игрового ускорения **Windows 10 и Windows 11**. Программа работает как единый автономный `.exe` файл с дизайном **Dark Glass** и использует нативные вызовы WinAPI без тормозного WMI.

> ⚠️ **Предупреждение о Windows SmartScreen:**  
> Поскольку программа является бесплатным open-source проектом без дорогостоящей коммерческой цифровой подписи, при первом запуске может появиться синее окно защиты **Microsoft Defender SmartScreen**. Чтобы запустить утилиту, нажмите **«Подробнее»** → **«Выполнить в любом случае»**. Весь исходный код полностью открыт в этом репозитории.

### ✨ Встроенные модули v5.0

1. **🎮 Game Mode Engine (Игровой движок):**
   * **Авто-детект полноэкранных игр** (DirectX 11/12, Vulkan) и поддержка пользовательского списка `.exe`.
   * **Таймер высокого разрешения 0.5 мс** (`NtSetTimerResolution`) для снижения input lag и устранения микрофризов.
   * **Авто-очистка Standby RAM** (`NtSetSystemInformation`) перед стартом игры без закрытия программ.
   * **Максимальная производительность:** автоматическое включение скрытой схемы питания и повышение приоритета CPU / I/O диска.
   * **Заморозка фоновых процессов** (`NtSuspendProcess`) на время игровой сессии с автоматическим откатом при выходе из игры.
2. **⚡ Быстрый старт и живая телеметрия:**
   * Мониторинг в реальном времени без WMI: загрузка CPU, память (`Активно / Standby / Свободно`), текущее разрешение таймера Windows и живой пинг.
   * Мгновенная очистка **Standby RAM** и оптимизация системы в 1 клик.
3. **🎛️ Каталог из 29 проверенных твиков (6 категорий):**
   * **Приватность:** отключение телеметрии, рекламного ID, Copilot, виджетов, истории буфера и рекомендаций в «Пуске».
   * **Игры (FPS):** отключение VBS/HVCI и Power Throttling, включение Game Mode и HAGS, честная чувствительность мыши 1:1.
   * **Сеть (Пинг):** отключение алгоритма Нейгла (`TCPNoDelay`) и резервирования QoS.
   * **Службы, Система и Интерфейс:** отключение `SysMain`, гибернации, классическое контекстное меню Windows 11, ускорение завершения служб.
4. **⏪ Центр отката транзакций:**
   * История всех применённых изменений в формате **`Было ➔ Стало`** с возможностью точечно откатить любой отдельный твик.
5. **🌐 Сетевой инспектор и инструменты:**
   * Просмотр активных TCP/UDP подключений процессов и блокировка фонового трафика в 1 клик через Брандмауэр Windows.
   * Быстрая смена DNS (`Cloudflare`, `Google`, `AdGuard`, `Авто`), редактор `hosts`, очистка `%temp%`, кэша иконок и обновлений, `sfc /scannow`.
6. **🚀 Автозагрузка, деблоатер UWP и установка софта (`winget`):**
   * Управление автозагрузкой реестра (`HKCU`/`HKLM`) и планировщиком задач.
   * Безопасное удаление предустановленных UWP-приложений и OneDrive, а также тихая установка нужного софта через `winget`.

### 🚀 Как начать
1. Скачайте актуальный **`SmartOptimizer.exe`** в разделе **[Releases](https://github.com)**.
2. Запустите файл (потребуются права Администратора для работы с системным реестром и WinAPI).
3. Нажмите **«Оптимизировать в 1 клик»** или настройте каждый модуль вручную.

### ❓ Частые вопросы (FAQ)

<details>
<summary><b>Как откатить изменения, если что-то пошло не так?</b></summary>
<br>
В программе встроен <b>Центр отката транзакций</b>, где можно отменить любое конкретное действие по отдельности. Кроме того, рядом с <code>SmartOptimizer.exe</code> создаётся папка <code>Backups</code> с <code>.reg</code>-бэкапами, а в боковом меню есть кнопка создания системной точки восстановления Windows.
</details>

<details>
<summary><b>Нашли ошибку или есть идея для новой функции?</b></summary>
<br>
Создайте обращение во вкладке <a href="https://github.com">Issues</a> — это поможет сделать следующие версии ещё лучше!
</details>

---

## 🇺🇸 About

**SmartOptimizer v5.0** is a completely rewritten, modular **MVVM** system optimization suite, game booster, and privacy tweaker for **Windows 10 and Windows 11**. It runs as a single portable `.exe` with a **Dark Glass** UI and uses native WinAPI calls without slow WMI queries.

### ✨ Key Modules
* **🎮 Game Mode Engine:** auto-detects fullscreen games (DirectX/Vulkan) or custom `.exe` lists, sets **0.5 ms** Windows timer resolution (`NtSetTimerResolution`), purges **Standby RAM**, activates Ultimate Performance power plan, boosts CPU/IO priority, and suspends background resource hogs during gameplay.
* **⚡ Live Telemetry & 1-Click Boost:** real-time CPU load, `Active / Standby / Free` RAM breakdown with 1-click Standby cleaner, live timer resolution readout, and ping monitor.
* **🎛️ 29 Verified Tweaks:** Privacy, Gaming (FPS boost), Network (low latency), Services, System, and UI tweaks with instant `RU / EN` switching.
* **⏪ Transaction History & Rollback:** `Before ➔ After` change log allowing single-tweak rollback at any time.
* **🌐 Network Inspector & Tools:** real-time process TCP/UDP monitor with 1-click Windows Firewall outbound blocker, 1-click DNS switcher (`Cloudflare`, `Google`, `AdGuard`, `Auto`), `hosts` editor, `%temp%` cleaner, and `sfc /scannow`.
* **🚀 Startup Manager, UWP Debloater & Winget Installer:** manage registry/scheduled startup items, safely remove pre-installed Windows bloatware/OneDrive, and install essential apps silently via `winget`.

### 🚀 Quick Start
1. Download the latest **`SmartOptimizer.exe`** from **[Releases](https://github.com)**.
2. Run the executable as Administrator.
3. Click **1-Click Optimize** or configure individual modules manually.
