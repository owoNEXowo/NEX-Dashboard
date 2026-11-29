<div align="center">

<a href="https://owonexowo.github.io/NEX-Dashboard/?lang=ru"><img src="docs/assets/nex-logo.webp" alt="NEX Dashboard logo" width="100" height="83"></a>

# NEX Dashboard

**Твой терминал. Твой стиль. Твой контроль.**

![Version](https://img.shields.io/github/v/release/owoNEXowo/NEX-Dashboard?sort=semver&label=Version&color=F5BDE6&style=for-the-badge)
![Windows](https://img.shields.io/badge/Windows-11-89B4FA?style=for-the-badge)
![PowerShell](https://img.shields.io/badge/PowerShell-5.1-CBA6F7?style=for-the-badge)
![License: MIT](https://img.shields.io/badge/License-MIT-A6E3A1?style=for-the-badge)
![Downloads](https://img.shields.io/github/downloads/owoNEXowo/NEX-Dashboard/total?style=for-the-badge&color=94E2D5&label=Downloads)

[![Открыть сайт](https://img.shields.io/badge/NEX_Dashboard-Website-F5C2E7?style=for-the-badge)](https://owonexowo.github.io/NEX-Dashboard/?lang=ru) [![Скачать ZIP](https://img.shields.io/badge/Download-Releases-A6E3A1?style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases)

[English](README.md) · **Русский** · [Deutsch](README.de.md)

<p><a href="https://owonexowo.github.io/NEX-Dashboard/?lang=ru"><strong>Открыть сайт</strong></a> &nbsp;·&nbsp; <a href="https://owonexowo.github.io/NEX-Dashboard/?lang=ru#install">Установка</a> &nbsp;·&nbsp; <a href="https://owonexowo.github.io/NEX-Dashboard/?lang=ru#gallery">Галерея</a> &nbsp;·&nbsp; <a href="https://owonexowo.github.io/NEX-Dashboard/?lang=ru#security">Безопасность</a></p>

</div>

## О NEX Dashboard

Настраиваемый Dashboard для Windows PowerShell: мониторинг комплектующих и сети, 32 варианта оформления, стили Fastfetch, иконки Nerd Font, игровой режим, управление электропитанием, запуск приложений, проводник, диагностика, обновления Windows и сохранение конфигураций.

<div align="center">
  <a href="overview.png"><img src="overview.png" alt="NEX Dashboard — overview" width="100%"></a>
  <p><sub>Скриншоты предыдущих версий; текущий интерфейс может отличаться.</sub></p>
</div>

## Всё в одном терминале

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

## Быстрая установка

Изучите исходник, откройте Windows PowerShell 5.1 и выполните команду. Она скачивает установщик, сверяет его SHA-256 с фиксированным хешем и запрашивает подтверждение перед запуском файла.

<details>
<summary><strong>Показать команду установки PowerShell</strong></summary>

```powershell
& { $ErrorActionPreference='Stop'; $d=Join-Path ([IO.Path]::GetTempPath()) ('NexInstall-'+[guid]::NewGuid().ToString('N')); New-Item -ItemType Directory -Path $d | Out-Null; try { $p=Join-Path $d 'install.ps1'; Invoke-WebRequest -UseBasicParsing -Uri 'https://owonexowo.github.io/NEX-Dashboard/install.ps1' -OutFile $p -TimeoutSec 30; $h=(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash; if ($h -ne '92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a') { throw 'Installer SHA-256 mismatch. Installation stopped.' }; Write-Host "SHA-256 verified: $h"; Write-Host "Installer: $p"; if ((Read-Host 'Run verified NEX installer? [y/N]') -match '^(y|yes|j|ja)$') { & $p } else { Write-Host 'Installation cancelled.' } } finally { Remove-Item -LiteralPath $d -Recurse -Force -ErrorAction SilentlyContinue } }
```

</details>

Онлайн-установщик автоматически находит последний стабильный релиз, проверяет SHA-256 архива и извлечённого файла PowerShell, затем запускает оригинальный мастер установки. WinGet и Scoop не требуются.

Перед запуском изучите [исходник именно проверенного установщика](https://github.com/owoNEXowo/NEX-Dashboard/blob/211f61111d0ebd71c014f89d5752fe4bb875613e/install.ps1). Команда соблюдает действующую политику выполнения PowerShell и не обходит защиту браузера. Если браузер или PowerShell блокирует команду, воспользуйтесь ручной установкой из ZIP, не отключая защиту. Предпочитаете ручную установку? Скачайте архив EasyInstall из [Releases](https://github.com/owoNEXowo/NEX-Dashboard/releases), распакуйте его и запустите `Install.cmd`.

## Безопасность и прозрачность

Отчёты VirusTotal для релиза v2.7.2 и онлайн-установщика, проверенных 29 ноября 2026 года:

| Файл | Результат проверки |
| --- | ---: |
| `NexDashboard-2.7.2-EasyInstall.zip` | [![VirusTotal 0/63](https://img.shields.io/badge/VirusTotal-0%2F63-A6E3A1?style=flat-square)](https://www.virustotal.com/gui/file/1efcf4fb79738fb5d65af35816bec1efefa8875de750238f2824a3fbe4b17e3f) |
| `NexDashboard-2.7.2-Public.ps1` | [![VirusTotal 0/61](https://img.shields.io/badge/VirusTotal-0%2F61-A6E3A1?style=flat-square)](https://www.virustotal.com/gui/file/4f99ff473c986875ced40f58f1bf9aba74d7e83c1d28adc67d187deab9e5d047) |
| `install.ps1` | [![VirusTotal 0/62](https://img.shields.io/badge/VirusTotal-0%2F62-A6E3A1?style=flat-square)](https://www.virustotal.com/gui/file/92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a) |

Отчёты относятся только к конкретным проверенным файлам, определяемым по SHA-256. Ноль обнаружений не гарантирует безопасность. Результаты могут меняться; новые сборки требуют отдельных проверок. Сравните скачанные файлы с [контрольными суммами релиза](https://github.com/owoNEXowo/NEX-Dashboard/releases/tag/v2.7.2) или хешем в соответствующем отчёте. Команда сверяет установщик с опубликованным хешем проверенного файла и запрашивает разрешение на запуск. Это проверка целостности, а не независимая цифровая подпись. При изменении онлайн-установщика нужно обновить фиксированный хеш и отчёт; иначе установка остановится.

## Что нового в 2.7.2

Откройте **F1 → Поддержка и отзывы** или найдите этот пункт через Ctrl+K. Он также доступен в центре обновлений NEX. GitHub открывается в браузере; данные автоматически не отправляются.

[Сообщить об ошибке](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Предложить функцию](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Оставить отзыв](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

[2.7.2](docs/release-notes/2.7.2.md)

## Что нового в 2.7.1

- Центр обновлений показывает размер установщика, прогресс загрузки и статус проверки SHA-256.

[2.7.1](docs/release-notes/2.7.1.md)

## Что нового в 2.7.0

- **Встроенный редактор:** Вкладки, подсветка синтаксиса, поиск с переходом между совпадениями, выделение мышью, буфер обмена, отмена и повтор, автоскобки, отступы, локальное автодополнение, подсветка парных скобок и масштаб со сбросом.
- **Проводник:** Кликабельные сегменты пути, сохранение расширения при переименовании с предпросмотром, опциональная регистрация в «Открыть с помощью» и иконка NEX.
- **Бенчмарки и накопители:** Ограниченные по времени тесты CPU, RAM и GPU, выбор объёма памяти, отчёты и поиск крупных файлов и папок без изменения данных.
- **Персонализация и мониторинг:** Светлый режим на основе темы, избранное (F6), адаптивное меню, компактный режим, блоки главной страницы, перетаскивание карточек, плавные индикаторы и новые виджеты.
- **Диагностика и обновления:** Полная диагностика ПК без автоматического ремонта, сброс с резервной копией, переключение прав F8 через замену окна Terminal, фоновая проверка релизов и анимированные индикаторы.

Бенчмарки не заменяют полноценную проверку стабильности. Доступность датчиков и безопасный объём памяти зависят от железа и драйверов. Автодополнение основано на словарях, это не полноценный языковой сервер. Масштаб и переключение прав зависят от Windows Terminal; F8 использует UAC и заменяет сеанс, поэтому сначала сохраните работу.

[2.7.0 release notes](docs/release-notes/2.7.0.md) · [Website](https://owonexowo.github.io/NEX-Dashboard/)


## Предпросмотр 2.7.0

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


## Другие скриншоты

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

## Предыдущий релиз: что нового в 2.6.2

- Упорядоченное боковое меню с отключаемыми разделителями и группы персонализации.
- Адаптивные подписи и улучшенное изменение размеров стартовых карточек в поддерживаемых терминалах.
- Мониторинг CPU, RAM и GPU по процессам и кнопка открытия монитора ресурсов Windows.
- Автоматическое определение локального сетевого адаптера и сохранение согласия Ookla при обновлении Dashboard.
- Раздельные индикаторы перезапуска Windows Update и системного обслуживания.
- Автоматические тесты синтаксиса, ширины карточек и сохранения согласия в PowerShell 5.1 и 7.

Перерисовка стартовых карточек зависит от терминала и версии PSReadLine; длинные и многострочные команды не перерисовываются. Скорость диска и сети по процессам не предусмотрена.

## Новые возможности 2.6.0

- **Дизайнер Dashboard:** меняйте порядок карточек монитора, скрывайте ненужные, выбирайте одну или две колонки и просматривайте результат.
- **Автозагрузка:** просмотр программ автозагрузки и их команд, переход к настройкам Windows.
- **Глобальный поиск:** нажмите `Ctrl+K`, чтобы найти разделы и основные действия.
- **Менеджер плагинов:** встроенные виджеты батареи, времени сеанса и быстрых ярлыков. Внешние скрипты не запускаются.
- **Студия анимаций:** пять вариантов загрузки, настройка скорости и предпросмотр.
- **Контекстная помощь:** пояснения в окнах выбора настроек, справка по `F1` и точечные разделители между названиями и значениями.

**Обновления:** начиная с версии 2.5.0 используйте центр обновлений для проверки и установки совместимых опубликованных релизов. Установка из локального `.ps1` также поддерживается.

Публичный релиз: совместимость зависит от ПК и терминала. Запускайте установщики только из доверенных источников.

---

[Сообщить об ошибке](https://github.com/owoNEXowo/NEX-Dashboard/issues)

Создатель **NEX**.

## Исходный код

[Скрипт PowerShell](src/NexDashboard.ps1) · [Установщик репозитория](installer/Install.cmd) · [История версий](CHANGELOG.md). Готовые сборки находятся в [Releases](https://github.com/owoNEXowo/NEX-Dashboard/releases). Исходный код NEX Dashboard распространяется по [лицензии MIT](LICENSE). Сторонние программы, шрифты и логотипы сохраняют собственные лицензии.
