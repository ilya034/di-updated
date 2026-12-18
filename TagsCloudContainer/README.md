# TagsCloudContainer

## Быстрый запуск

Из корня:

```powershell
dotnet run --project TagsCloudContainer\TagsCloudContainer.Cli -- `
  -i TagsCloudContainer\TagsCloudContainer.Cli\samples\words.txt `
  -o cloud.png
```

## Настройки

Свой размер, фон, палитра и шрифт:

```powershell
dotnet run --project TagsCloudContainer\TagsCloudContainer.Cli -- `
  -i TagsCloudContainer\TagsCloudContainer.Cli\samples\words.txt `
  -o cloud.png `
  --width 1600 --height 900 `
  --bg "#181820" `
  --colors "#ff6b6b,#ffd43b,#51cf66,#339af0" `
  --font "Segoe UI" `
  --min-font 16 --max-font 80
```

Генерация нескольких вариантов за один запуск (сохранятся как `cloud_1.png`, `cloud_2.png`, ...):

```powershell
dotnet run --project TagsCloudContainer\TagsCloudContainer.Cli -- `
  -i TagsCloudContainer\TagsCloudContainer.Cli\samples\words.txt `
  -o cloud.png `
  --spiral-steps 0.5,1.5 `
  --angle-steps 0.05,0.1
```

## Параметры

Справка:

```powershell
dotnet run --project TagsCloudContainer\TagsCloudContainer.Cli -- --help
```

| Параметр | Обязательный | По умолчанию | Описание |
| --- | :---: | --- | --- |
| `-i`, `--input` | да | — | Входной файл |
| `-o`, `--output` | да | — | Выходное изображение (`.png`) |
| `--width` | нет | `1200` | Ширина изображения в пикселях |
| `--height` | нет | `800` | Высота изображения в пикселях |
| `--margin` | нет | `24` | Отступ от краёв изображения в пикселях |
| `--font` | нет | системный | Название семейства шрифтов |
| `--min-font` | нет | `14` | Минимальный размер шрифта |
| `--max-font` | нет | `72` | Максимальный размер шрифта |
| `--word-padding` | нет | `4` | Отступ вокруг каждого слова в пикселях |
| `--bg` | нет | `#181820` | Цвет фона (HEX или имя цвета) |
| `--colors` | нет | встроенная палитра | Цвета слов через запятую (HEX или имена цветов) |
| `--algorithms` | нет | `circular` | Алгоритмы раскладки через запятую |
| `--colorizer` | нет | `palette` | Стратегия раскраски слов |
| `--spiral-steps` | нет | `0.5` | Шаги спирали Архимеда через запятую |
| `--angle-steps` | нет | `0.05` | Угловые шаги спирали через запятую |
