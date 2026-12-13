# 📜 История изменений / Changelog

Все значимые изменения в проекте **SmartOptimizer** документируются в этом файле.

## [v5.0] — 2026-12-13

### 🇷🇺 Глобальная пересборка архитектуры и игровые модули
* 🏗️ **Архитектура MVVM:** полный рефакторинг проекта на чистый паттерн MVVM (.NET 10 / WPF) с отделением логики от интерфейса.
* 🎮 **Game Mode Engine:** фоновый игровой движок с авто-детектом полноэкранных игр, переводом системного таймера в **0.5 мс** (`NtSetTimerResolution`), очисткой **Standby RAM**, активацией максимальной производительности и заморозкой фоновых процессов.
* 📊 **Живая телеметрия:** мониторинг загрузки CPU, памяти (`Активно / Standby / Свободно`), разрешения таймера и сетевого пинга в реальном времени без WMI.
* ⏪ **Центр отката транзакций:** журнал всех изменений в формате `Было ➔ Стало` с возможностью точечного отката любого отдельного твика.
* 🌐 **Сетевой инспектор:** просмотр активных TCP/UDP соединений процессов и блокировка фонового трафика в 1 клик через Брандмауэр Windows.
* 🎛️ **Расширенный каталог:** количество твиков увеличено до **29** (добавлены отключение Copilot, виджетов, истории буфера, ускорение служб и др.), добавлен менеджер установки софта через `winget`.
* 🎨 **Dark Glass v2 & Динамический язык:** исправлена вёрстка карточек, кнопок DNS и кодировка путей автозагрузки; мгновенное переключение `RU / EN` на лету.

### 🇺🇸 Major Architecture Overhaul & Gaming Modules
* 🏗️ **Clean MVVM Architecture:** complete project refactoring to modular MVVM (.NET 10 / WPF) separating business logic from UI.
* 🎮 **Game Mode Engine:** background game booster with fullscreen detection, **0.5 ms** timer resolution (`NtSetTimerResolution`), **Standby RAM** purge, Ultimate Performance power plan activation, and background process suspension.
* 📊 **Live WinAPI Telemetry:** real-time CPU load, `Active / Standby / Free` RAM breakdown, timer resolution readout, and ping monitor without slow WMI queries.
* ⏪ **Transaction Rollback Center:** `Before ➔ After` change history allowing single-tweak rollback at any time.
* 🌐 **Network Inspector:** real-time process TCP/UDP connection viewer with 1-click Windows Firewall outbound blocker.
* 🎛️ **Expanded Catalog:** increased to **29** verified tweaks (Copilot, Widgets, Clipboard History, service timeouts, etc.) plus silent `winget` software installer.
* 🎨 **Dark Glass v2 & Live Localization:** fixed tool card grids, DNS buttons, and startup path encoding; instant on-the-fly `RU / EN` language switching.

---

## [v3.1] — 2026-12-13

### 🇷🇺 Добавлено и улучшено
* 🚀 **Менеджер автозагрузки:** добавлена новая вкладка для просмотра, отключения и удаления программ из автозагрузки Windows (`HKCU` и `HKLM`).
* 📦 **Деблоатер UWP-приложений:** добавлена вкладка для безопасного удаления встроенных приложений Windows 10/11 и OneDrive.
* 🌐 **Сетевой модуль:** добавлены кнопки быстрой смены DNS в 1 клик (`Cloudflare`, `Google`, `AdGuard`, `Авто`) и асинхронный тест пинга.
* ✨ **Проверка обновлений:** добавлено фоновое уведомление о выходе новых релизов на GitHub.
* 🎨 **Новый интерфейс:** обновлён дизайн в стиле Dark Glass и исправлено позиционирование переключателей.

### 🇺🇸 Added & Improved
* 🚀 **Startup Manager:** added a new tab to view, toggle, and remove Windows startup items (`HKCU` and `HKLM`).
* 📦 **UWP App Debloater:** added a module to safely remove built-in Windows 10/11 bloatware and OneDrive.
* 🌐 **Network Tools:** added 1-click DNS switcher (`Cloudflare`, `Google`, `AdGuard`, `Auto`) and async latency ping test.
* ✨ **Update Checker:** added background GitHub release notifications.
* 🎨 **Redesigned UI:** updated styling to Dark Glass and fixed toggle switch alignment.

---

## [v3.0] — 2026-12-12

### 🇷🇺 Первый публичный релиз
* ⚡ **Режим «В 1 клик»:** безопасная оптимизация системы и очистка кэша.
* 🎛️ **24 системных твика:** разделены на 5 категорий (Приватность, Игры, Сеть, Службы, Интерфейс).
* 🛡️ **Защита и откат:** автоматические `.reg`-бэкапы в папку `Backups`, создание точек восстановления Windows и экспорт/импорт профилей `.json`.
* 📦 **Автономная сборка:** единый портативный `.exe` файл (.NET 10 WPF) с распаковкой нативных библиотек.

### 🇺🇸 Initial Public Release
* ⚡ **1-Click Mode:** safe system optimization and cache cleanup.
* 🎛️ **24 System Tweaks:** organized into 5 categories (Privacy, Gaming, Network, Services, UI).
* 🛡️ **Safety & Rollback:** automatic `.reg` backups in `Backups`, Windows Restore Point creation, and `.json` profile import/export.
* 📦 **Self-Contained Build:** single portable `.exe` executable (.NET 10 WPF).
