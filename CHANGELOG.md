# 📜 История изменений / Changelog

Все значимые изменения в проекте **SmartOptimizer** документируются в этом файле.

---

## [v3.1] — 2026-12-13

### 🇷🇺 Добавлено и улучшено
* **🚀 Менеджер автозагрузки:** добавлена новая вкладка для просмотра, отключения и удаления программ из автозагрузки Windows (`HKCU` и `HKLM`).
* **📦 Деблоатер UWP-приложений:** добавлена вкладка для безопасного удаления встроенных приложений Windows 10/11 и OneDrive.
* **🌐 Сетевой модуль:** добавлены кнопки быстрой смены DNS в 1 клик (`Cloudflare`, `Google`, `AdGuard`, `Авто`) и асинхронный тест пинга.
* **✨ Проверка обновлений:** добавлено фоновое уведомление о выходе новых релизов на GitHub.
* **🎨 Новый интерфейс:** обновлён дизайн в стиле Dark Glass и исправлено позиционирование переключателей.

### 🇺🇸 Added & Improved
* **🚀 Startup Manager:** added a new tab to view, toggle, and remove Windows startup items (`HKCU` and `HKLM`).
* **📦 UWP App Debloater:** added a module to safely remove built-in Windows 10/11 bloatware and OneDrive.
* **🌐 Network Tools:** added 1-click DNS switcher (`Cloudflare`, `Google`, `AdGuard`, `Auto`) and async latency ping test.
* **✨ Update Checker:** added background GitHub release notifications.
* **🎨 Redesigned UI:** updated styling to Dark Glass and fixed toggle switch alignment.

---

## [v3.0] — 2026-12-12

### 🇷🇺 Первый публичный релиз
* **⚡ Режим «В 1 клик»:** безопасная оптимизация системы и очистка кэша.
* **🎛️ 24 системных твика:** разделены на 5 категорий (Приватность, Игры, Сеть, Службы, Интерфейс).
* **🛡️ Защита и откат:** автоматические `.reg`-бэкапы в папку `Backups`, создание точек восстановления Windows и экспорт/импорт профилей `.json`.
* **📦 Автономная сборка:** единый портативный `.exe` файл (.NET 10 WPF) с распаковкой нативных библиотек.

### 🇺🇸 Initial Public Release
* **⚡ 1-Click Mode:** safe system optimization and cache cleanup.
* **🎛️ 24 System Tweaks:** organized into 5 categories (Privacy, Gaming, Network, Services, UI).
* **🛡️ Safety & Rollback:** automatic `.reg` backups in `Backups`, Windows Restore Point creation, and `.json` profile import/export.
* **📦 Self-Contained Build:** single portable `.exe` executable (.NET 10 WPF).
