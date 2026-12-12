<div align="center">

# ⚡ SmartOptimizer ULTIMATE (v3.0)

**Портативный оптимизатор, твикер приватности и системный очиститель для Windows 10 / 11**  
*Portable Windows 10 / 11 Optimizer, Privacy Tweaker & System Cleaner*

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-8A2BE2?style=for-the-badge&logo=windows)](https://github.com/Klychok/SmartOptimizer)
[![Framework](https://img.shields.io/badge/.NET-10.0%20WPF-512BD4?style=for-the-badge&logo=dotnet)](https://github.com/Klychok/SmartOptimizer)
[![License](https://img.shields.io/badge/License-MIT-00E676?style=for-the-badge)](https://github.com/Klychok/SmartOptimizer/blob/main/LICENSE)
[![Release](https://img.shields.io/github/v/release/Klychok/SmartOptimizer?style=for-the-badge&color=00B4D8)](https://github.com/Klychok/SmartOptimizer/releases)

[🇷🇺 Русская документация](#-о-проекте) • [🇺🇸 English Documentation](#-about) • [📥 Скачать / Download](https://github.com/Klychok/SmartOptimizer/releases)

</div>

---

## 🇷🇺 О проекте

**SmartOptimizer ULTIMATE** — это портативная, полностью прозрачная утилита с открытым исходным кодом для тонкой настройки, ускорения и защиты приватности **Windows 10 и Windows 11**. Программа создана как безопасная альтернатива закрытым «ускорителям» ПК.

* **100% Портативность:** работает из одного автономного `.exe` файла без установки.
* **Ноль следов в фоне:** после закрытия окна полностью выгружается из оперативной памяти — никаких служб и задач в планировщике.
* **Бронебойная защита:** перед любыми изменениями программа автоматически создаёт `.reg`-бэкап в папке `Backups`, а в меню доступна кнопка создания точки восстановления Windows.
* **Полная прозрачность:** при наведении на любой твик отображается точный ключ реестра, имя службы или выполняемая консольная команда.

### 🛡️ Защитник Windows (SmartScreen) и антивирусы

> **Примечание:** Поскольку `SmartOptimizer.exe` не имеет платной коммерческой цифровой подписи (EV-сертификата) и изменяет системные параметры реестра для оптимизации, встроенный фильтр **Microsoft Defender SmartScreen** может показать окно *«Система Windows защитила ваш компьютер»*.
> * Нажмите **«Подробнее»** → **«Выполнить в любом случае»**.
> * Вы всегда можете проверить весь исходный код в этом репозитории или собрать `.exe` самостоятельно в Visual Studio.

---

### ⚙️ Каталог возможностей (24 твика по 5 категориям)

#### 🛡️ 1. Приватность (Privacy)
* **Отключение телеметрии Windows** — блокирует сбор диагностических данных (`AllowTelemetry = 0`).
* **Отключение рекламного ID** — запрещает приложениям использовать уникальный идентификатор для таргетированной рекламы.
* **Отключение истории активности (Timeline)** — прекращает запись истории запущенных программ и открытых файлов.
* **Отключение отслеживания запуска программ** — запрещает системе собирать статистику для меню «Пуск».
* **Отключение телеметрии ввода текста** — блокирует сбор данных рукописного ввода и клавиатуры.
* **Отключение рекомендаций в меню «Пуск»** — убирает рекламные плитки и советы Microsoft.

#### 🎮 2. Игры и Производительность (Gaming & FPS)
* **Отключение VBS / HVCI (Целостность памяти)** — снижает нагрузку на процессор и повышает FPS в играх.
* **Отключение Power Throttling** — запрещает Windows искусственно снижать частоты фоновых и игровых процессов.
* **Активация схемы «Максимальная производительность»** — включает скрытый профиль электропитания `Ultimate Performance`.
* **Включение Hardware-Accelerated GPU Scheduling (HAGS)** — переносит планирование задач видеокарты на аппаратный уровень GPU.
* **Включение Игрового режима (Game Mode)** — оптимизирует распределение ресурсов CPU/GPU во время игры.
* **Отключение Xbox Game Bar и фоновой записи (DVR)** — убирает оверлей и скрытую запись экрана, вызывающую микрофризы.
* **Отключение акселерации мыши (1:1)** — убирает программное ускорение курсора для честной наводки в шутерах.

#### 🌐 3. Сеть и Пинг (Network)
* **Отключение алгоритма Нейгла (`TCPNoDelay` / `TcpAckFrequency`)** — отключает буферизацию мелких TCP-пакетов для снижения задержек в онлайн-играх.
* **Снятие ограничения QoS (0%)** — отключает системное резервирование 20% пропускной способности интернет-канала.

#### ⚙️ 4. Службы Windows (Services)
* **Отключение SysMain (Superfetch)** — убирает постоянную фоновую нагрузку на диск и ОЗУ.
* **Отключение Windows Search** *(Ограниченно)* — останавливает фоновую индексацию файлов на диске.

#### 🎨 5. Интерфейс и Удобство (UI & Tweaks)
* **Классическое контекстное меню Windows 11** — возвращает полноценное меню по правому клику без лишней кнопки «Показать дополнительные параметры».
* **Отключение лишних анимаций окон** — делает открытие и сворачивание окон мгновенным.
* **Мгновенное открытие всплывающих меню** — убирает задержку `MenuShowDelay` (`0 мс`).
* **Отключение залипания клавиш (Sticky Keys)** — предотвращает сворачивание игр при частом нажатии `Shift`.
* **Отключение эффектов прозрачности** — снижает нагрузку на видеокарту в интерфейсе системы.

---

### 🧹 Вкладка «Инструменты» и управление профилями
* **⚡ Режим «Оптимизировать в 1 клик»:** автоматически применяет все безопасные (`Recommended`) настройки, чистит `%temp%` и сбрасывает DNS-кэш.
* **🗑️ Очистка временных файлов и DNS:** удаление мусора из `%temp%`, `Windows\Temp` и выполнение `ipconfig /flushdns`.
* **📦 Очистка кэша обновлений Windows:** безопасная очистка папки `SoftwareDistribution\Download` с перезапуском службы обновлений.
* **🔄 Перезапуск Проводника (`explorer.exe`):** мгновенное применение изменений интерфейса без перезагрузки ПК.
* **🩺 Проверка целостности системы (`sfc /scannow`):** запуск встроенного сканирования и восстановления системных файлов Windows.
* **💾 Экспорт и импорт профилей (`.json`):** сохраняйте свою конфигурацию тумблеров в файл и переносите на другой компьютер.

---

### 🚀 Инструкция по запуску
1. Скачайте актуальный файл **`SmartOptimizer.exe`** со страницы **[Releases](https://github.com/Klychok/SmartOptimizer/releases)**.
2. Запустите программу (права Администратора запрашиваются автоматически для доступа к ветке реестра `HKLM`).
3. Нажмите **«⚡ Оптимизировать в 1 клик»** на главном экране или перейдите в **«Каталог настроек»** для ручного выбора.

---

### ☑️ Частые вопросы (FAQ)

<details>
<summary><b>Как вернуть всё как было, если я передумал?</b></summary>
<br>
В программе есть три способа отката:
1. Нажмите кнопку <b>«↩️ Откатить всё»</b> в левом меню программы.
2. Откройте папку <code>Backups</code>, которая автоматически создаётся рядом с <code>SmartOptimizer.exe</code>, и дважды кликните по сохранённому <code>.reg</code>-файлу.
3. Воспользуйтесь стандартным «Восстановлением системы» Windows, если создавали точку восстановления через кнопку в программе.
</details>

<details>
<summary><b>После оптимизации перестал работать поиск в меню «Пуск»</b></summary>
<br>
Это происходит при включении твика <b>«Отключить Windows Search»</b> (помечен жёлтым бейджем <i>Ограниченно</i>). Чтобы вернуть поиск, просто выключите этот тумблер в разделе «Службы» и нажмите «Применить».
</details>

<details>
<summary><b>Классическое контекстное меню Windows 11 не применилось сразу</b></summary>
<br>
Для применения настроек оболочки Windows нужно перезапустить Проводник. Перейдите во вкладку <b>«Инструменты»</b> и нажмите <b>«Перезапустить Проводник»</b>.
</details>

---
---

## 🇺🇸 About

**SmartOptimizer ULTIMATE** is a lightweight, portable, and open-source optimization and privacy utility for **Windows 10 and Windows 11** built with C# (.NET 10 / WPF).

* **100% Portable:** single standalone `.exe` file with no installation required.
* **Zero Background Footprint:** completely unloads from RAM when closed — no background services or scheduled tasks.
* **Built-in Safety:** automatically creates `.reg` backups in the `Backups` folder before modifying keys + 1-click System Restore Point creation.
* **Full Transparency:** hover over any tweak to inspect the exact registry key, service name, or command.

### ✨ Key Features
* **⚡ 1-Click Optimization:** automatically applies all safe (`Recommended`) tweaks, cleans temporary files, and flushes DNS cache.
* **🎛️ 24 Verified Tweaks across 5 Categories:**
  * **Privacy:** disable telemetry, advertising ID, activity timeline, app launch tracking, input personalization, and Start menu recommendations.
  * **Gaming & FPS:** disable VBS/HVCI & Power Throttling, unlock `Ultimate Performance` power plan, enable HAGS & Game Mode, disable Xbox Game Bar/DVR, and set 1:1 mouse sensitivity.
  * **Network:** disable Nagle's Algorithm (`TCPNoDelay` / `TcpAckFrequency`) and remove 20% QoS bandwidth reservation.
  * **Services:** disable `SysMain` (Superfetch) and `Windows Search` indexing.
  * **UI:** restore classic Windows 11 context menu, disable window animations, set `MenuShowDelay = 0`, disable Sticky Keys, and disable transparency effects.
* **🧹 System Tools:** clean `%temp%` & Windows Update cache, flush DNS, restart `explorer.exe`, and run `sfc /scannow`.
* **💾 JSON Profiles:** export and import your custom tweak configurations anytime.

### 🚀 Quick Start
1. Download the latest **`SmartOptimizer.exe`** from **[Releases](https://github.com/Klychok/SmartOptimizer/releases)**.
2. Run the executable (Administrator privileges are requested automatically to modify `HKLM` keys).
3. Click **1-Click Optimize** on the dashboard or customize tweaks manually.

---

## ⭐ Поддержка и лицензия / Support & License
* Если проект оказался полезным, поставьте **⭐ Star** в правом верхнем углу страницы!
* Проект распространяется по свободной лицензии **[MIT License](https://github.com/Klychok/SmartOptimizer/blob/main/LICENSE)**.
