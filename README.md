# Arena Survival

Учебный шутер от первого лица на Unity. Игрок появляется на замкнутой арене, уничтожает
врагов-шаров и включает сигнальную панель, чтобы выиграть раунд. Если здоровье заканчивается —
раунд проигран.

**Автор:** Харитонов Даниил Дмитриевич  
**Группа:** VДБИ-302рки

![Главное меню](docs/screenshots/01-main-menu.png)

## Что есть в игре

- Вид от первого лица: ходьба, бег, прыжок, обзор мышью.
- Три вида оружия — пистолет, винтовка и дробовик: прицеливание, перезарядка, боезапас,
  отдача, частицы и звук выстрела.
- Враги-шары, которые преследуют игрока и наносят контактный урон.
- Раунд с паузой (`Escape` / `M`), экранами победы и поражения, HUD со здоровьем, патронами и задачами.
- Главное меню и настройки звука.
- Механики арены: рычаги, дверь с безопасной зоной, сигнальная панель с флагом, клеть с шарами,
  приёмник шаров, плита-мишень и зона присутствия игрока.

| Арена | Бой |
|---|---|
| ![Арена](docs/screenshots/03-arena-view.png) | ![Враги](docs/screenshots/07-arena-enemies.png) |

## Технологии

| | |
|---|---|
| Движок | Unity 6000.6.12f1 (Unity 6.6) |
| Рендеринг | Universal Render Pipeline 17.6.0 |
| Ввод | Input System 1.20.1 |
| Камера | Cinemachine 6.6.0 |
| Интерфейс | uGUI 2.6.0 + TextMesh Pro |
| Платформа | Windows x64 |
| Сцены | `Assets/_Project/Scenes/MainMenu.unity`, `Arena_02.unity` |

## Управление

| Действие | Клавиша / кнопка |
|---|---|
| Перемещение | W, A, S, D |
| Бег | Left Shift |
| Прыжок | Space |
| Осмотр | Мышь |
| Освободить курсор | Escape |
| Захватить курсор | Левая кнопка мыши |
| Пауза / продолжить | Escape или M |
| Стрельба | Левая кнопка мыши |
| Прицеливание | Правая кнопка мыши |
| Смена оружия | 1, 2, 3 |
| Перезарядка | R |
| Рычаг (взаимодействие) | E |
| Сигнальная панель | F |

## Как запустить

1. Открыть папку проекта в Unity 6000.6.12f1.
2. Открыть сцену `Assets/_Project/Scenes/MainMenu.unity` и нажать **Play**.

Сборка под Windows x64: меню **Tools → Arena Build → Build Windows x64** (или метод
`ArenaBuild.BuildWindows` из `Assets/Editor/ArenaBuild.cs`). Готовый `ArenaSurvival.exe` появится
в папке `Build/` внутри проекта. Сама сборка в репозиторий не входит — она занимает около 470 МБ.

## Структура проекта

```
Assets/
  _Project/
    Scenes/      MainMenu, Arena_02
    Scripts/     Player, Gameplay, Lab9, Spawning
    Prefabs/     Characters, Enemies, Environment, FX, Gameplay, Interactive, Weapons
    Art/         модели, текстуры, материалы
    Audio/       музыка и звуки
    Animations/  анимации оружия и флага
    Settings/    настройки оружия (ScriptableObject) и рендера
    Tests/       PlayMode-тесты
  Editor/        ArenaBuild.cs — сборка Windows x64
  ...            сторонние ассеты из Asset Store
Packages/        manifest.json
ProjectSettings/
Tools/Sculta/    исходники процедурных моделей (рычаг, сигнальная панель)
docs/            отчёты и скриншоты
```

## Лабораторные работы

Каждый этап зафиксирован в истории Git отдельными коммитами; в папке
[`docs/otchet-po-laboratornym-rabotam`](docs/otchet-po-laboratornym-rabotam) лежат отдельные отчёты
по каждому этапу со скриншотами.

| № | Этап | Коммиты | Отчёт |
|---|---|---|---|
| 1 | Инициализация проекта и управление персонажем | `0fa16ca`–`59c0ebb` | [VDBI-302rki_Kharitonov_LR1.docx](docs/otchet-po-laboratornym-rabotam/VDBI-302rki_Kharitonov_LR1.docx) |
| 2 | Подготовка сцены арены | `c7c8cb0`–`91f8e90` | [VDBI-302rki_Kharitonov_LR2.docx](docs/otchet-po-laboratornym-rabotam/VDBI-302rki_Kharitonov_LR2.docx) |
| 3 | Окружение арены, материалы и префабы с конечными автоматами | `af3995e`–`04b7a3f` | [VDBI-302rki_Kharitonov_LR3.docx](docs/otchet-po-laboratornym-rabotam/VDBI-302rki_Kharitonov_LR3.docx) |
| 4 | Рычаги, дверь, движение механизмов и объёмный свет | `5af0e91`–`1eef9cf` | [VDBI-302rki_Kharitonov_LR4.docx](docs/otchet-po-laboratornym-rabotam/VDBI-302rki_Kharitonov_LR4.docx) |
| 5 | Физика: клеть с шарами | `e26ff27`, `cdb672a` | [VDBI-302rki_Kharitonov_LR5.docx](docs/otchet-po-laboratornym-rabotam/VDBI-302rki_Kharitonov_LR5.docx) |
| 6 | Контакты и триггеры | `2ca4c6c` | [VDBI-302rki_Kharitonov_LR6.docx](docs/otchet-po-laboratornym-rabotam/VDBI-302rki_Kharitonov_LR6.docx) |
| 7 | Сигнальная панель, навигация и интерфейс | `45724b6`–`c364e96` | [VDBI-302rki_Kharitonov_LR7.docx](docs/otchet-po-laboratornym-rabotam/VDBI-302rki_Kharitonov_LR7.docx) |
| 8 | Боевая система и игровой цикл (модуль Lab9) | `544da9a`–`d8ba8ed` | [VDBI-302rki_Kharitonov_LR8.docx](docs/otchet-po-laboratornym-rabotam/VDBI-302rki_Kharitonov_LR8.docx) |
| 9 | Финальная полировка: оружие, звук, анимации, частицы, рычаги | `5f3da21`–`7477c53` | [VDBI-302rki_Kharitonov_LR9.docx](docs/otchet-po-laboratornym-rabotam/VDBI-302rki_Kharitonov_LR9.docx) |

## Отчёты и скриншоты

- Общий отчёт по всем лабораторным работам — [docs/otchet-arena-survival.docx](docs/otchet-arena-survival.docx)
- Отдельные отчёты по этапам — [docs/otchet-po-laboratornym-rabotam](docs/otchet-po-laboratornym-rabotam)
- Скриншоты — [docs/screenshots](docs/screenshots)

## Автор

Харитонов Даниил Дмитриевич, группа VДБИ-302рки, 2026
