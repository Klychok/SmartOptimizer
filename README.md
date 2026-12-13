<div align="center">

# ⚡ SmartOptimizer v3.1

**Портативный комбайн для оптимизации, приватности и настройки Windows 10 / 11**  
*Portable All-in-One Windows 10 / 11 Optimizer, Privacy Tweaker & System Utility*

![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6?style=for-the-badge&logo=windows)
![Framework](https://img.shields.io/badge/.NET-10.0%20WPF-8A2BE2?style=for-the-badge&logo=dotnet)
![License](https://img.shields.io/badge/License-MIT-00E676?style=for-the-badge)
![Release](https://img.shields.io/badge/Release-v3.1-FF4081?style=for-the-badge)

[🇷🇺 Русский](#-о-проекте) • [🇺🇸 English](#-about) • [📥 Скачать / Download](https://github.com/Klychok/SmartOptimizer/releases) • [💬 Вопросы / Issues](https://github.com/Klychok/SmartOptimizer/issues)

</div>

---

## 🇷🇺 О проекте

**SmartOptimizer** — это лёгкая, прозрачная и полностью автономная утилита для глубокой настройки Windows 10 и Windows 11. Программа не требует установки, не создаёт фоновых служб и показывает точный путь в реестре или команду для каждого действия.

### 🧩 6 встроенных модулей

1. **⚡ Быстрый старт (В 1 клик):** автоматическое применение безопасных оптимизаций, очистка временных файлов и сброс DNS-кэша одной кнопкой.
2. **🎛️ Каталог из 24 твиков (5 категорий):**
   * **Приватность:** отключение телеметрии, рекламного ID, истории активности и рекомендаций в меню «Пуск».
   * **Игры:** отключение VBS/HVCI и Power Throttling, включение Game Mode и HAGS, честная чувствительность мыши 1:1.
   * **Сеть:** отключение алгоритма Нейгла (`TCPNoDelay`) и резервирования канала QoS.
   * **Службы:** безопасная остановка `SysMain` и индексации.
   * **Интерфейс:** классическое контекстное меню Windows 11, отключение лишних анимаций и залипания клавиш.
3. **🚀 Менеджер автозагрузки:** сканирование программ при запуске Windows (`HKCU` / `HKLM` Run), быстрое отключение или удаление лишних записей.
4. **📦 Деблоатер UWP-приложений:** безопасное удаление предустановленных приложений Windows 10/11 (Cortana, Новости, Погода, Clipchamp, Teams, OneDrive и др.) с защитой критических компонентов системы.
5. **🧹 Системные и сетевые инструменты:**
   * **Сменщик DNS в 1 клик:** мгновенное переключение на `Cloudflare (1.1.1.1)`, `Google (8.8.8.8)`, `AdGuard DNS` (блокировка рекламы) или возврат на `Авто (DHCP)`.
   * **Проверка пинга:** замер реального отклика (`мс`) до популярных серверов.
   * **Обслуживание:** очистка `%temp%` и кэша Windows Update, перезапуск Проводника, проверка целостности файлов (`sfc /scannow`).
6. **🛡️ Безопасность, профили и обновления:**
   * Автоматическое создание `.reg`-бэкапов в папке `Backups` перед любыми изменениями.
   * Создание точки восстановления Windows в 1 клик.
   * Экспорт и импорт своих настроек в формате `.json`.
   * Встроенная проверка выхода новых версий на GitHub.

### 🚀 Как начать
1. Скачайте актуальный **`SmartOptimizer.exe`** в разделе **[Releases](https://github.com/Klychok/SmartOptimizer/releases)**.
2. Запустите файл (потребуются права Администратора для работы с системным реестром).
3. Нажмите **«Оптимизировать в 1 клик»** или перейдите в нужный модуль в левом меню.

> **Примечание о SmartScreen:** При первом запуске Windows может показать стандартное окно *«Система защиты Windows предотвратила запуск неопознанного приложения»*, так как у независимых open-source программ нет платной коммерческой подписи. Нажмите **«Подробнее» → «Выполнить в любом случае»**.

<details>
<summary><b>❓ Частые вопросы (FAQ)</b></summary>

* **Как откатить изменения?**  
  Нажмите кнопку **«Откатить всё»** в левом меню программы или запустите нужный `.reg`-файл из папки `Backups`, которая автоматически создаётся рядом с `.exe`.
* **Зависает ли программа в фоне после закрытия?**  
  Нет. При закрытии окна процесс полностью выгружается из памяти и не тратит ресурсы ПК.
* **Нужно ли устанавливать .NET?**  
  Нет, релизный `SmartOptimizer.exe` собран в полностью автономном режиме (Self-Contained) и запускается сразу.

</details>

---

## 🇺🇸 About

**SmartOptimizer** is a lightweight, transparent, and portable Windows 10/11 optimization suite built with C# and WPF (.NET 10). It runs as a single standalone executable with zero background services.

### 🧩 6 Built-in Modules

1. **⚡ 1-Click Quick Start:** apply safe optimizations, clean temporary files, and flush DNS cache instantly.
2. **🎛️ 24 Verified Tweaks:** Privacy, Gaming (FPS boost), Network (low latency), Services, and UI tweaks with transparent registry paths.
3. **🚀 Startup Manager:** view, toggle, and remove Windows startup programs (`HKCU` / `HKLM`).
4. **📦 UWP App Debloater:** safely uninstall pre-installed Windows 10/11 bloatware and OneDrive without breaking core system apps.
5. **🧹 System & Network Tools:** 1-click DNS switcher (`Cloudflare`, `Google`, `AdGuard`, `DHCP`), ping test, `%temp%` & Windows Update cache cleaner, Explorer restart, and `sfc /scannow`.
6. **🛡️ Safety, JSON Profiles & Updates:** automatic `.reg` backups in the `Backups` folder, 1-click System Restore Point creation, `.json` profile export/import, and built-in GitHub release checker.

### 🚀 Quick Start
1. Download the latest **`SmartOptimizer.exe`** from **[Releases](https://github.com/Klychok/SmartOptimizer/releases)**.
2. Run as Administrator to allow modifying `HKLM` registry keys.
3. Click **1-Click Optimize** or explore individual modules from the sidebar.
