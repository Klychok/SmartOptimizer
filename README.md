<div align="center">

# ⚡ SmartOptimizer v3.1

**Портативный оптимизатор, твикер приватности, деблоатер и менеджер автозагрузки для Windows 10 / 11**  
*Portable Windows 10 / 11 Optimizer, Privacy Tweaker, UWP Debloater & Startup Manager*

![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-8A2BE2?style=for-the-badge&logo=windows)
![Framework](https://img.shields.io/badge/.NET-10.0%20WPF-512BD4?style=for-the-badge&logo=dotnet)
![Release](https://img.shields.io/badge/Release-v3.1-00E676?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)

[🇷🇺 Русский](#-о-проекте) • [🇺🇸 English](#-about) • [📥 Скачать v3.1 / Download](https://github.com/Klychok/SmartOptimizer/releases) • [📜 История версий](CHANGELOG.md)

</div>

---

## 🇷🇺 О проекте

**SmartOptimizer** — это лёгкий, прозрачный и полностью портативный инструмент с открытым исходным кодом для тонкой настройки **Windows 10 и Windows 11**. Программа не требует установки, не висит в фоновых процессах после закрытия и показывает точный ключ реестра или команду для каждой настройки.

> ⚠️ **Предупреждение о Windows SmartScreen:**  
> Поскольку программа является бесплатным open-source проектом без дорогостоящей коммерческой цифровой подписи, при первом запуске может появиться синее окно защиты **Microsoft Defender SmartScreen**. Чтобы запустить утилиту, нажмите **«Подробнее»** → **«Выполнить в любом случае»**. Весь исходный код полностью открыт в этом репозитории.

### ✨ 6 встроенных модулей

1. **⚡ Быстрый старт («В 1 клик»):**
   * Мгновенное применение безопасных оптимизаций, очистка временных файлов и сброс DNS-кэша одной кнопкой.
2. **🎛️ Каталог из 24 проверенных твиков (5 категорий):**
   * **Приватность:** отключение телеметрии, рекламного ID, истории активности и рекомендаций в меню «Пуск».
   * **Игры (FPS):** отключение VBS/HVCI и Power Throttling, включение Game Mode и HAGS, честная чувствительность мыши 1:1.
   * **Сеть (Пинг):** отключение алгоритма Нейгла (`TCPNoDelay`) и резервирования пропускной способности QoS.
   * **Службы:** безопасная остановка `SysMain` и индексации поиска.
   * **Интерфейс:** возврат классического контекстного меню Windows 11, отключение лишних анимаций и залипания клавиш.
3. **🚀 Менеджер автозагрузки:**
   * Сканирование программ при старте системы из веток `HKCU` и `HKLM`, удобное отключение или полное удаление лишних записей.
4. **📦 Деблоатер UWP-приложений:**
   * Безопасное удаление предустановленного хлама Windows 10/11 (Новости, Погода, Cortana, Clipchamp, Teams, OneDrive и др.) с защитой критически важных системных компонентов.
5. **🌐 Сетевые и системные инструменты:**
   * **Быстрая смена DNS в 1 клик:** переключение активного адаптера на `Cloudflare (1.1.1.1)`, `Google (8.8.8.8)`, `AdGuard DNS` или возврат на `Авто (DHCP)`.
   * **Тест пинга:** проверка реальной сетевой задержки в миллисекундах (`мс`).
   * **Обслуживание системы:** очистка `%temp%`, сброс кэша обновлений Windows, перезапуск Проводника и проверка целостности файлов (`sfc /scannow`).
6. **🛡️ Система безопасности и автообновления:**
   * Автоматическое создание `.reg`-бэкапов в папке `Backups` перед любыми изменениями.
   * Создание точки восстановления Windows в 1 клик.
   * Экспорт и импорт пользовательских профилей настроек (`.json`).
   * Тихая проверка выхода новых версий прямо из GitHub Releases.

### 🚀 Как начать
1. Скачайте актуальный **`SmartOptimizer.exe`** в разделе **[Releases](https://github.com/Klychok/SmartOptimizer/releases)**.
2. Запустите файл (потребуются права Администратора для работы с системным реестром).
3. Нажмите **«Оптимизировать в 1 клик»** или настройте каждый модуль вручную.

### ❓ Частые вопросы (FAQ)

<details>
<summary><b>Как откатить изменения, если что-то пошло не так?</b></summary>
<br>
Рядом с <code>SmartOptimizer.exe</code> автоматически создаётся папка <code>Backups</code>, куда перед каждым изменением сохраняются <code>.reg</code>-файлы исходных значений. Также в программе есть кнопка <b>«Откатить всё»</b> и функция создания системной точки восстановления Windows.
</details>

<details>
<summary><b>Нашли ошибку или есть идея для новой функции?</b></summary>
<br>
Создайте обращение во вкладке <a href="https://github.com/Klychok/SmartOptimizer/issues">Issues</a> — это поможет сделать следующие версии ещё лучше!
</details>

---

## 🇺🇸 About

**SmartOptimizer** is a lightweight, transparent, and portable open-source tweaking utility for **Windows 10 and Windows 11**. It runs as a single executable with zero background services and displays the exact registry path or command behind every tweak.

### ✨ Key Modules
* **⚡ 1-Click Optimization:** instant safe system tuning, temporary files cleanup, and DNS cache flush.
* **🎛️ 24 Verified Tweaks:** Privacy, Gaming (FPS boost), Network (low latency), Windows Services, and UI tweaks.
* **🚀 Startup Manager:** view, toggle, and remove Windows startup programs from `HKCU` and `HKLM`.
* **📦 UWP App Debloater:** safely remove pre-installed Windows bloatware and OneDrive while protecting core system apps.
* **🌐 Network & System Tools:** 1-click DNS switcher (`Cloudflare`, `Google`, `AdGuard`, `DHCP`), latency ping test, `%temp%` cleaner, Explorer restart, and `sfc /scannow`.
* **🛡️ Safety & Updates:** automatic `.reg` backups in the `Backups` folder, System Restore Point creation, `.json` profiles, and built-in GitHub update checker.

### 🚀 Quick Start
1. Download the latest **`SmartOptimizer.exe`** from **[Releases](https://github.com/Klychok/SmartOptimizer/releases)**.
2. Run the executable as Administrator.
3. Click **1-Click Optimize** or configure individual modules manually.
