<div align="center">

<a href="https://owonexowo.github.io/NEX-Dashboard/?lang=ru"><img src="docs/assets/nex-readme-header.svg" alt="NEX Dashboard" width="100%"></a>

# NEX Dashboard

**Твой терминал. Твой стиль. Твой контроль.**

Настраиваемая панель для Windows PowerShell: мониторинг ПК, оформление терминала и управление Windows в одном месте.

[![Version](https://img.shields.io/github/v/release/owoNEXowo/NEX-Dashboard?sort=semver&label=Version&color=F5BDE6&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest)
![Windows](https://img.shields.io/badge/Windows-11-89B4FA?style=for-the-badge)
![PowerShell](https://img.shields.io/badge/PowerShell-5.1-CBA6F7?style=for-the-badge)
[![License](https://img.shields.io/badge/License-MIT-A6E3A1?style=for-the-badge)](LICENSE)

[![Downloads](https://img.shields.io/github/downloads/owoNEXowo/NEX-Dashboard/total?label=Downloads&color=94E2D5&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases)
[![Stars](https://img.shields.io/github/stars/owoNEXowo/NEX-Dashboard?label=Stars&color=F9E2AF&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/stargazers)
[![PowerShell checks](https://img.shields.io/github/actions/workflow/status/owoNEXowo/NEX-Dashboard/powershell-syntax.yml?branch=main&label=PowerShell%20checks&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/actions/workflows/powershell-syntax.yml)
[![Website checks](https://img.shields.io/github/actions/workflow/status/owoNEXowo/NEX-Dashboard/website-checks.yml?branch=main&label=Website%20checks&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/actions/workflows/website-checks.yml)
![Languages](https://img.shields.io/badge/Languages-EN%20%7C%20RU%20%7C%20DE-F5BDE6?style=for-the-badge)

[![Сайт](https://img.shields.io/badge/NEX_Dashboard-Website-F5C2E7?style=for-the-badge)](https://owonexowo.github.io/NEX-Dashboard/?lang=ru)
[![Скачать](https://img.shields.io/badge/Download-Latest_Release-A6E3A1?style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest)

[English](README.md) · **Русский** · [Deutsch](README.de.md)

</div>

**[Сайт](https://owonexowo.github.io/NEX-Dashboard/?lang=ru) · [Скачать](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest) · [Установка](#установка) · [Возможности](#возможности) · [Скриншоты](#скриншоты-и-возможности) · [Безопасность](#безопасность) · [Помощь](#помощь-и-обратная-связь)**

![NEX Dashboard overview](overview.png)

*Скриншот предыдущей версии; текущий интерфейс может отличаться.* · [Галерея скриншотов](https://owonexowo.github.io/NEX-Dashboard/?lang=ru#gallery)

## Установка

### Что понадобится

Windows 11 и Windows PowerShell 5.1. Для полноценного оформления и поддерживаемых функций терминала рекомендуется Windows Terminal. Для иконок нужен совместимый шрифт Nerd Font.

### Способ 1 — Скачать и установить (рекомендуется)

1. Откройте [последний релиз](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest) и найдите раздел **Assets** (файлы релиза).
2. Скачайте файл с названием `NexDashboard-<версия>-EasyInstall.zip`, а не архив исходного кода (Source code).
3. Нажмите правой кнопкой на скачанный архив, выберите **Извлечь всё** и откройте распакованную папку.
4. Дважды нажмите `Install.cmd`. Ознакомьтесь с указаниями, подтвердите установку и выберите язык, тему и настройки.

<details>
<summary><strong>Способ 2 — Установить одной командой PowerShell</strong></summary>

Сначала изучите исходник установщика. Откройте меню «Пуск», найдите **Windows PowerShell** и запустите его. Скопируйте полную команду ниже кнопкой GitHub, вставьте в PowerShell и нажмите Enter. Команда сверяет SHA-256 установщика с опубликованным хешем; подтверждайте запуск только при доверии к источнику. Установщик находит последний стабильный релиз и проверяет его файлы.

[install.ps1 — source](https://github.com/owoNEXowo/NEX-Dashboard/blob/211f61111d0ebd71c014f89d5752fe4bb875613e/install.ps1)

```powershell
& { $ErrorActionPreference='Stop'; $d=Join-Path ([IO.Path]::GetTempPath()) ('NexInstall-'+[guid]::NewGuid().ToString('N')); New-Item -ItemType Directory -Path $d | Out-Null; try { $p=Join-Path $d 'install.ps1'; Invoke-WebRequest -UseBasicParsing -Uri 'https://owonexowo.github.io/NEX-Dashboard/install.ps1' -OutFile $p -TimeoutSec 30; $h=(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash; if ($h -ne '92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a') { throw 'Installer SHA-256 mismatch. Installation stopped.' }; Write-Host "SHA-256 verified: $h"; Write-Host "Installer: $p"; if ((Read-Host 'Run verified NEX installer? [y/N]') -match '^(y|yes|j|ja)$') { & $p } else { Write-Host 'Installation cancelled.' } } finally { Remove-Item -LiteralPath $d -Recurse -Force -ErrorAction SilentlyContinue } }
```

WinGet и Scoop не требуются. Если браузер или PowerShell блокирует команду, воспользуйтесь ZIP-архивом и не отключайте защиту.

</details>

### Что делать после установки

Откройте меню **Пуск**, найдите **NEX Dashboard** и запустите его либо заново откройте PowerShell. Если мастер предложит применить оформление ко всем профилям Windows Terminal, выберите, нужно ли вам это. Позже тему можно поменять в разделе персонализации NEX.

**Уже установлен?** Откройте центр обновлений NEX для проверки совместимых опубликованных релизов.

## Возможности

- **Мониторинг** — нагрузка CPU, GPU, RAM, накопителей и сети.
- **Персонализация** — 32 варианта оформления, светлый режим, стили Fastfetch, перемещение карточек и анимации.
- **Инструменты Windows** — проводник, запуск приложений, автозагрузка, управление питанием и диагностика.
- **Редактор терминала** — вкладки, подсветка синтаксиса, поиск и локальное автодополнение.
- **Бенчмарки и накопители** — ограниченные по времени тесты CPU, RAM и GPU, поиск крупных файлов и папок без изменения данных.
- **Навигация и обновления** — поиск Ctrl+K, справка F1, встроенные виджеты, резервные копии настроек и центр обновлений.

Доступность датчиков зависит от оборудования и драйверов. Бенчмарки не заменяют полноценную проверку стабильности; автодополнение основано на словарях, а не на полноценном языковом сервере.

[Подробные возможности и история версий](docs/overview-history.ru.md)

### Полезные сочетания клавиш

| Клавиши | Действие |
| :--- | :--- |
| `Ctrl+K` | Найти функцию или действие |
| `F1` | Открыть контекстную справку |
| `F6` | Открыть избранное |

## Скриншоты и возможности

<table>
<tr>
<td width="50%" valign="top"><a href="system-monitor.png"><img src="system-monitor.png" alt="Мониторинг" width="100%"></a><br><strong>Мониторинг</strong><br>CPU, GPU, RAM, сеть и накопители.</td>
<td width="50%" valign="top"><a href="theme-selector.png"><img src="theme-selector.png" alt="Персонализация" width="100%"></a><br><strong>Персонализация</strong><br>32 варианта оформления, светлый режим и Fastfetch.</td>
</tr>
<tr>
<td width="50%" valign="top"><a href="editor-completion.png"><img src="editor-completion.png" alt="Редактор терминала" width="100%"></a><br><strong>Редактор терминала</strong><br>Вкладки, подсветка синтаксиса и локальное автодополнение.</td>
<td width="50%" valign="top"><a href="benchmark-center.png"><img src="benchmark-center.png" alt="Бенчмарки" width="100%"></a><br><strong>Бенчмарки</strong><br>Ограниченные по времени тесты CPU, RAM и GPU.</td>
</tr>
<tr>
<td width="50%" valign="top"><a href="large-files.png"><img src="large-files.png" alt="Работа с файлами" width="100%"></a><br><strong>Работа с файлами</strong><br>Проводник и поиск крупных файлов.</td>
<td width="50%" valign="top"><a href="update-center.png"><img src="update-center.png" alt="Центр обновлений" width="100%"></a><br><strong>Центр обновлений</strong><br>Совместимые релизы и проверка SHA-256.</td>
</tr>
</table>

*Скриншоты предыдущих версий; текущий интерфейс может отличаться.*

### Предпросмотр 2.7.0

Скриншоты финальной тестовой сборки FIX14; публичная версия имеет тот же интерфейс без маркировки TEST.

| Бенчмарки | Розовая светлая тема |
| :---: | :---: |
| ![Бенчмарки](benchmark-center.png) | ![Розовая светлая тема](theme-light-pink.png) |

<details>
<summary>Предпросмотр 2.7.0 — Открытие файла во вкладке</summary>

### Крупные файлы и папки

![Крупные файлы и папки](large-files.png)

### Предпросмотр имени

![Предпросмотр имени](rename-preview.png)

### Автодополнение кода

![Автодополнение кода](editor-completion.png)

### Открытие файла во вкладке

![Открытие файла во вкладке](editor-open-tab.png)

### Светлая Midnight Aurora

![Светлая Midnight Aurora](theme-light-aurora.png)

</details>


### Другие скриншоты

*Скриншоты предыдущих версий; текущий интерфейс может отличаться.*

<details>
<summary>Dashboard 2.6.0</summary>

### Монитор системы
![Монитор системы](system-monitor.png)

### Персонализация
![Персонализация](personalization.png)

### Центр обновлений
![Центр обновлений](update-center.png)

</details>

<details>
<summary>Другие функции — скриншоты версии 2.4.9</summary>

### О системе
![System Info](system-info.png)

### Сеть
![Network](network.png)

### Проводник
![File Explorer](file-explorer.png)

### Состояние системы
![System Health](system-health.png)

</details>


<details>
<summary>Стили Fastfetch</summary>

### Карточки

![Fastfetch Cards](fastfetch-cards.png)

### Обзор системы

![Fastfetch System Overview](fastfetch-classic.png)

### Выбор пресета

![Fetch preset selector](fetch-presets.png)

</details>

<details>
<summary>Цветовые темы</summary>

### Mint и Glacier (2.4.9)

| Mint | Glacier |
| :---: | :---: |
| ![Mint theme](theme-mint.png) | ![Glacier theme](theme-glacier.png) |

### Выбор темы

![Built-in color themes](theme-selector.png)

</details>

## Безопасность

Результаты VirusTotal для v2.7.2 и онлайн-установщика от 29 ноября 2026 года:

| Файл | Обнаружения |
| --- | ---: |
| Архив EasyInstall | [0/63](https://www.virustotal.com/gui/file/1efcf4fb79738fb5d65af35816bec1efefa8875de750238f2824a3fbe4b17e3f) |
| Основной скрипт PowerShell | [0/61](https://www.virustotal.com/gui/file/4f99ff473c986875ced40f58f1bf9aba74d7e83c1d28adc67d187deab9e5d047) |
| Онлайн-установщик | [0/62](https://www.virustotal.com/gui/file/92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a) |

Отчёты относятся только к конкретным проверенным файлам. Ноль обнаружений не гарантирует безопасность. Сверяйте SHA-256 с отчётами или [контрольными суммами релиза](https://github.com/owoNEXowo/NEX-Dashboard/releases/tag/v2.7.2). Команда проверяет целостность, а не независимую цифровую подпись. При изменении установщика необходимо обновить фиксированный хеш и отчёт, иначе установка остановится.

SHA-256 — цифровой отпечаток файла. Совпадение хеша подтверждает целостность, но не гарантирует безопасность кода или доверие к его автору.

## Помощь и обратная связь

Откройте `F1` → Поддержка и отзывы или воспользуйтесь поиском `Ctrl+K`. GitHub открывается в браузере; отчёты автоматически не отправляются.

[Сообщить об ошибке](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Предложить функцию](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Оставить отзыв](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

## Исходный код и лицензия

[Скрипт PowerShell](src/NexDashboard.ps1) · [Установщик репозитория](installer/Install.cmd) · [История изменений](CHANGELOG.md) · [Лицензия MIT](LICENSE)

Сторонние программы, шрифты и логотипы сохраняют собственные лицензии.

Создатель **NEX**.

## История обновлений

Подробные изменения доступны ниже и в описаниях релизов.

[2.7.2](docs/release-notes/2.7.2.md) · [2.7.1](docs/release-notes/2.7.1.md) · [2.7.0](docs/release-notes/2.7.0.md) · [Changelog](CHANGELOG.md)

<details>
<summary><strong>Показать подробную историю обновлений</strong></summary>

### Что нового в 2.7.2

Откройте **F1 → Поддержка и отзывы** или найдите этот пункт через Ctrl+K. Он также доступен в центре обновлений NEX. GitHub открывается в браузере; данные автоматически не отправляются.

[Сообщить об ошибке](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Предложить функцию](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Оставить отзыв](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

[2.7.2](docs/release-notes/2.7.2.md)

### Что нового в 2.7.1

- Центр обновлений показывает размер установщика, прогресс загрузки и статус проверки SHA-256.

[2.7.1](docs/release-notes/2.7.1.md)

### Что нового в 2.7.0

- **Встроенный редактор:** Вкладки, подсветка синтаксиса, поиск с переходом между совпадениями, выделение мышью, буфер обмена, отмена и повтор, автоскобки, отступы, локальное автодополнение, подсветка парных скобок и масштаб со сбросом.
- **Проводник:** Кликабельные сегменты пути, сохранение расширения при переименовании с предпросмотром, опциональная регистрация в «Открыть с помощью» и иконка NEX.
- **Бенчмарки и накопители:** Ограниченные по времени тесты CPU, RAM и GPU, выбор объёма памяти, отчёты и поиск крупных файлов и папок без изменения данных.
- **Персонализация и мониторинг:** Светлый режим на основе темы, избранное (F6), адаптивное меню, компактный режим, блоки главной страницы, перетаскивание карточек, плавные индикаторы и новые виджеты.
- **Диагностика и обновления:** Полная диагностика ПК без автоматического ремонта, сброс с резервной копией, переключение прав F8 через замену окна Terminal, фоновая проверка релизов и анимированные индикаторы.

Бенчмарки не заменяют полноценную проверку стабильности. Доступность датчиков и безопасный объём памяти зависят от железа и драйверов. Автодополнение основано на словарях, это не полноценный языковой сервер. Масштаб и переключение прав зависят от Windows Terminal; F8 использует UAC и заменяет сеанс, поэтому сначала сохраните работу.

[2.7.0 release notes](docs/release-notes/2.7.0.md) · [Website](https://owonexowo.github.io/NEX-Dashboard/)

### Предыдущий релиз: что нового в 2.6.2

- Упорядоченное боковое меню с отключаемыми разделителями и группы персонализации.
- Адаптивные подписи и улучшенное изменение размеров стартовых карточек в поддерживаемых терминалах.
- Мониторинг CPU, RAM и GPU по процессам и кнопка открытия монитора ресурсов Windows.
- Автоматическое определение локального сетевого адаптера и сохранение согласия Ookla при обновлении Dashboard.
- Раздельные индикаторы перезапуска Windows Update и системного обслуживания.
- Автоматические тесты синтаксиса, ширины карточек и сохранения согласия в PowerShell 5.1 и 7.

Перерисовка стартовых карточек зависит от терминала и версии PSReadLine; длинные и многострочные команды не перерисовываются. Скорость диска и сети по процессам не предусмотрена.

### Новые возможности 2.6.0

- **Дизайнер Dashboard:** меняйте порядок карточек монитора, скрывайте ненужные, выбирайте одну или две колонки и просматривайте результат.
- **Автозагрузка:** просмотр программ автозагрузки и их команд, переход к настройкам Windows.
- **Глобальный поиск:** нажмите `Ctrl+K`, чтобы найти разделы и основные действия.
- **Менеджер плагинов:** встроенные виджеты батареи, времени сеанса и быстрых ярлыков. Внешние скрипты не запускаются.
- **Студия анимаций:** пять вариантов загрузки, настройка скорости и предпросмотр.
- **Контекстная помощь:** пояснения в окнах выбора настроек, справка по `F1` и точечные разделители между названиями и значениями.

**Обновления:** начиная с версии 2.5.0 используйте центр обновлений для проверки и установки совместимых опубликованных релизов. Установка из локального `.ps1` также поддерживается.

Публичный релиз: совместимость зависит от ПК и терминала. Запускайте установщики только из доверенных источников.

</details>

