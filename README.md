# NULLS Arena — 3D гра (лабораторні 10–17)

## Трейлер
▶ [NullsArena_Trailer.mp4](Media/NullsArena_Trailer.mp4)

## Скриншоти
<img src="Media/screenshots/lineup.jpg" width="49%">
<img src="Media/screenshots/arena_top.jpg" width="49%">
<img src="Media/screenshots/walk.png" width="49%">
<img src="Media/screenshots/combo.png" width="49%">
<img src="Media/screenshots/pause.png" width="49%">
<img src="Media/screenshots/ko.png" width="49%">

## Звіт
📄 [Звіт_3D_NULLS_Arena_Качинський_ПЗ-25.docx](Docs/Звіт_3D_NULLS_Arena_Качинський_ПЗ-25.docx)


3D-файтинг від третьої особи на Unity 6 (URP). Неонова арена, хвилі бійців, бос у фіналі.

## Мета гри
Вижити в 5 хвилях суперників. Кожна хвиля — більше бійців, вони міцніші та сильніші.
У 5-й хвилі виходить бос **Santa** (300 HP). Перемога — всі хвилі пройдено.
Програш — гравця нокаутовано (можна повторити хвилю з останнього збереження).

## Керування
| Клавіша | Дія |
|---|---|
| WASD | рух (відносно камери) |
| Shift | біг |
| Space | стрибок |
| Ctrl | перекат (невразливість) |
| Миша / колесо | камера / зум |
| ЛКМ ×3 | комбо: Jab 10 → Cross 15 → Side Kick 25 (відкидає) |
| ПКМ | важкий удар ногою 20 |
| Q | підсічка навколо себе 15 (перезарядка 4 с) |
| F (тримати) | блок — шкода ÷4 |
| 1–4 | використати предмет зі слота |
| G | викинути предмет |
| Esc | пауза: гайд, Save, Load, гучність |
| F3 | лічильник FPS |

## Предмети
| Предмет | Ефект |
|---|---|
| Potion | +40 HP |
| Power Glove | шкода ×2 на 10 с |
| Energy | швидкість ×1.5 на 8 с |

Предмети лежать на арені, випадають з ящиків, що ламаються, і з нокаутованих ворогів.

## Відповідність лабораторним
| № | Тема | Де в проєкті |
|---|---|---|
| 10 | 3D-проєкт, сцена, примітиви, оточення | сцена `Arena`: підлога, стіни, платформи, пандус, колони, світло, туман, пост-обробка |
| 11 | 3D-персонаж, керування, камера | `PlayerMovement`, `ThirdPersonCamera` |
| 12 | Фізика: Rigidbody/Collider, взаємодія | ящики (`ImpactSound`), `Breakable`, `JumpPad`, `KillZone`, поштовх від ударів |
| 13 | Анімації, Animator Controller, переходи | `Animation/Fighter.controller` (Blend Tree ходьби/бігу, удари, блок, KO, перемога) |
| 14 | NPC, ШІ, NavMesh | `EnemyAI` (Patrol → Chase → Attack), NavMeshSurface на арені |
| 15 | Бойова система та інвентар | `PlayerCombat` (комбо, шкода), `Health`, `Inventory` (додати / використати / викинути), `Pickup` |
| 16 | UI, аудіо, Save/Load, GameManager | `HUD`, `MainMenu`, меню паузи, `SoundFX`, `SaveSystem` (JSON), `GameManager` (стани гри) |
| 17 | Тестування, оптимізація, збірка, документація | `AutoTest`, `FPSCounter`, `Editor/BuildScript`, оптимізація ресурсів (див. нижче), цей README |

## Тестування (лаб. 17)
* **Автотест:** `NullsArena.exe -autotest` — гра сама відкриває арену, проходить усі 5 хвиль,
  перевіряє порядок хвиль, автозбереження, перемогу та Save/Load. Результат — рядки `AUTOTEST ...`
  у `%USERPROFILE%\AppData\LocalLow\NullsArena\NULLS Arena\Player.log`.
* **Знайдені й виправлені баги:** моделі ворогів рендерились у повітрі (неправильний масштаб скелета в аватарі);
  персонаж ковзав після нокауту; «зависання» тіла в повітрі при KO (Bake Into Pose Y);
  «застряглі» тригери аніматора давали зайвий удар; хвиля зараховувалась, поки вороги ще з'являлись;
  звуки були ледь чутні (повністю 3D-звук далеко від камери).

## Оптимізація (лаб. 17)
* Анімації винесено з 17 FBX (кожен з копією меша) у `.anim` — **164 МБ → 13 МБ**.
* Текстури персонажів — максимум 1024 px, стиснення; меші — Mesh Compression Medium.
* Статичні об'єкти арени — Static (static batching), GPU Instancing на матеріалах.
* Аніматори ворогів не рахуються поза кадром (Culling Mode), дальність тіней 30 м.
* Музика — Streaming, звуки — Vorbis mono.
* Видалено невикористані файли шаблону.

## Збірка
Меню **Build → Windows** (скрипт `Assets/_Project/Editor/BuildScript.cs`). Результат — папка `../Build`.

## Структура
```
Assets/_Project/
  Animation/   Fighter.controller + Clips/*.anim
  Audio/       музика та звуки
  Editor/      BuildScript.cs
  Materials/   матеріали арени
  Models/      персонажі (FBX), текстури
  Prefabs/     Player, Enemy_*, Boss_Santa, Pickup_*, Crate, BreakableBox
  Scenes/      MainMenu, Arena
  Scripts/     22 скрипти гри
  UI/          спрайти інтерфейсу, шрифт Orbitron (OFL)
```

## Ресурси
Моделі та анімації персонажів — з власного проєкту NULLS (анімації Mixamo).
Шрифт Orbitron — SIL Open Font License (`Assets/_Project/UI/Orbitron_OFL.txt`).
