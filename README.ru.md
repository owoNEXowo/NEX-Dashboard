<div align="center">

<img src="docs/assets/nex-logo.webp" alt="NEX Dashboard" width="100">

# NEX Dashboard

Настраиваемая панель для Windows PowerShell: мониторинг ПК, оформление терминала и управление Windows в одном месте.

![Version](https://img.shields.io/github/v/release/owoNEXowo/NEX-Dashboard?sort=semver&label=Version&color=F5BDE6&style=flat-square)
![Windows](https://img.shields.io/badge/Windows-11-89B4FA?style=flat-square)
![Downloads](https://img.shields.io/github/downloads/owoNEXowo/NEX-Dashboard/total?label=Downloads&color=94E2D5&style=flat-square)

**[Сайт](https://owonexowo.github.io/NEX-Dashboard/?lang=ru) · [Скачать](https://github.com/owoNEXowo/NEX-Dashboard/releases)**

[English](README.md) · **Русский** · [Deutsch](README.de.md)

</div>

![NEX Dashboard overview](overview.png)

*Скриншот предыдущей версии; текущий интерфейс может отличаться.* · [Галерея скриншотов](https://owonexowo.github.io/NEX-Dashboard/?lang=ru#gallery)

## Установка

**Windows 11 · Windows PowerShell 5.1**

Рекомендуемый способ: скачайте архив EasyInstall из [Releases](https://github.com/owoNEXowo/NEX-Dashboard/releases), распакуйте его и запустите `Install.cmd`. Следуйте указаниям мастера.

<details>
<summary><strong>Альтернатива: установка одной командой PowerShell</strong></summary>

Изучите [исходник проверенного установщика](https://github.com/owoNEXowo/NEX-Dashboard/blob/211f61111d0ebd71c014f89d5752fe4bb875613e/install.ps1), затем откройте Windows PowerShell 5.1. Команда проверяет фиксированный SHA-256 установщика и запрашивает разрешение на запуск. Установщик находит последний стабильный релиз и проверяет его файлы.

```powershell
& { $ErrorActionPreference='Stop'; $d=Join-Path ([IO.Path]::GetTempPath()) ('NexInstall-'+[guid]::NewGuid().ToString('N')); New-Item -ItemType Directory -Path $d | Out-Null; try { $p=Join-Path $d 'install.ps1'; Invoke-WebRequest -UseBasicParsing -Uri 'https://owonexowo.github.io/NEX-Dashboard/install.ps1' -OutFile $p -TimeoutSec 30; $h=(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash; if ($h -ne '92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a') { throw 'Installer SHA-256 mismatch. Installation stopped.' }; Write-Host "SHA-256 verified: $h"; Write-Host "Installer: $p"; if ((Read-Host 'Run verified NEX installer? [y/N]') -match '^(y|yes|j|ja)$') { & $p } else { Write-Host 'Installation cancelled.' } } finally { Remove-Item -LiteralPath $d -Recurse -Force -ErrorAction SilentlyContinue } }
```

WinGet и Scoop не требуются. Если браузер или PowerShell блокирует команду, воспользуйтесь ZIP-архивом и не отключайте защиту.

</details>

Уже установлен? Проверяйте совместимые опубликованные релизы в центре обновлений.

## Возможности

- **Мониторинг** — нагрузка CPU, GPU, RAM, накопителей и сети.
- **Персонализация** — 32 варианта оформления, светлый режим, стили Fastfetch, перемещение карточек и анимации.
- **Инструменты Windows** — проводник, запуск приложений, автозагрузка, управление питанием и диагностика.
- **Редактор терминала** — вкладки, подсветка синтаксиса, поиск и локальное автодополнение.
- **Бенчмарки и накопители** — ограниченные по времени тесты CPU, RAM и GPU, поиск крупных файлов и папок без изменения данных.
- **Навигация и обновления** — поиск Ctrl+K, справка F1, встроенные виджеты, резервные копии настроек и центр обновлений.

Доступность датчиков зависит от оборудования и драйверов. Бенчмарки не заменяют полноценную проверку стабильности; автодополнение основано на словарях, а не на полноценном языковом сервере.

[Подробные возможности и история версий](docs/overview-history.ru.md)

## Безопасность

Результаты VirusTotal для v2.7.2 и онлайн-установщика от 29 ноября 2026 года:

| Файл | Обнаружения |
| --- | ---: |
| Архив EasyInstall | [0/63](https://www.virustotal.com/gui/file/1efcf4fb79738fb5d65af35816bec1efefa8875de750238f2824a3fbe4b17e3f) |
| Основной скрипт PowerShell | [0/61](https://www.virustotal.com/gui/file/4f99ff473c986875ced40f58f1bf9aba74d7e83c1d28adc67d187deab9e5d047) |
| Онлайн-установщик | [0/62](https://www.virustotal.com/gui/file/92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a) |

Отчёты относятся только к конкретным проверенным файлам. Ноль обнаружений не гарантирует безопасность. Сверяйте SHA-256 с отчётами или [контрольными суммами релиза](https://github.com/owoNEXowo/NEX-Dashboard/releases/tag/v2.7.2). Команда проверяет целостность, а не независимую цифровую подпись. При изменении установщика необходимо обновить фиксированный хеш и отчёт, иначе установка остановится.

## Помощь и обратная связь

Откройте `F1` → Поддержка и отзывы или воспользуйтесь поиском `Ctrl+K`. GitHub открывается в браузере; отчёты автоматически не отправляются.

[Сообщить об ошибке](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Предложить функцию](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Оставить отзыв](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

---

[Скрипт PowerShell](src/NexDashboard.ps1) · [Установщик репозитория](installer/Install.cmd) · [История изменений](CHANGELOG.md) · [Лицензия MIT](LICENSE)

Сторонние программы, шрифты и логотипы сохраняют собственные лицензии.

Создатель **NEX**.
