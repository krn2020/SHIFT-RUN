# SHIFT RUN — Architecture Notes

## 1. Цель архитектуры

Создать небольшой, расширяемый каркас, который позволяет реализовать MVP без преждевременного построения сложной RPG/онлайн-платформы. Архитектура должна разделять ввод, движение, измерения, сегменты трассы, препятствия, UI и сохранения.

## 2. Рекомендуемая структура папок Unity

```text
Assets/
  _Project/
    Art/
      Characters/
      Environments/
      Materials/
      VFX/
    Audio/
    Prefabs/
      Characters/
      TrackSegments/
      Obstacles/
      Collectibles/
      UI/
    Scenes/
      Bootstrap.unity
      MainMenu.unity
      NeonDistrict_Prototype.unity
    Scripts/
      Core/
      Input/
      Player/
      Camera/
      Dimensions/
      Track/
      Obstacles/
      Collectibles/
      Scoring/
      UI/
      Save/
    Settings/
      Input/
      Rendering/
    Data/
      Movement/
      Track/
      Scoring/
    Tests/
      EditMode/
      PlayMode/
```

Не создавать все папки заранее пустыми, если они не нужны для текущей задачи. Использовать одну корневую папку `_Project`, чтобы отделить продуктовые файлы от сторонних пакетов.

## 3. Системы и ответственность

### 3.1. GameFlow / GameState

Отвечает за состояния: `MainMenu`, `Countdown`, `Running`, `Paused`, `GameOver`. Не управляет напрямую движением и коллизиями.

Предлагаемый контракт:
- событие смены состояния;
- команды StartRun, PauseRun, ResumeRun, EndRun, RestartRun;
- блокировка ввода, не относящегося к паузе, в состоянии Paused/GameOver.

### 3.2. Input Layer

`InputManager` / `RunnerInputReader` преобразует физические события (touch, UI button, gyro) в игровые команды:
- `MoveLane(-1|+1)`;
- `Jump`;
- `Slide`;
- `Shift`;
- `Balance(-1..+1)`.

Игровые компоненты не должны знать, поступила команда из свайпа, кнопки или тестового ввода.

Для Balance-секции наклон считается не по угловой скорости, а по ориентации: `AttitudeSensor` (основной) или `Accelerometer` (fallback) → `TiltBalanceMath` → `NormalizeTilt` (dead zone/full scale/sensitivity/inversion в градусах). Touch-fallback приоритетнее датчика; сенсор включается только по `RequestGyro(true)` и выключается вне баланса/на паузе/при потере фокуса, а нейтраль перекалибруется при каждом включении/возобновлении.

### 3.3. RunnerController

Отвечает за состояние игрока и применение игровых команд. Не отвечает за распознавание свайпа, создание сегментов и расчёт счёта.

Возможные состояния:
- Running;
- Jumping;
- Sliding;
- WallRunning (позже);
- Grinding (позже);
- Balancing;
- Falling/Dead.

Для MVP достаточно Running, Jumping, Sliding, Balancing и одного специализированного паркур-состояния.

### 3.4. LaneMovement

Обрабатывает смещение между тремя полосами и сглаживание. Индекс полосы ограничен диапазоном 0..2. Повторные команды не должны приводить к выходу за край трассы. Значения X и скорость перехода задаются конфигурацией.

### 3.5. DimensionController

Хранит текущий слой `Reality` или `Echo`, проверяет возможность перехода, инициирует визуальный переход и сообщает системам мира об изменении слоя.

Не должен содержать ссылки на конкретные препятствия. Объекты реализуют общий контракт видимости/активности по слоям.

Пример интерфейса:

```csharp
public interface IDimensionObject
{
    void SetDimensionState(DimensionId activeDimension);
}
```

Если интерфейс усложняет MVP, допустима простая компонентная реализация, но контракт должен быть единым.

### 3.6. EchoTrailController

Управляет специальными Echo Trail anchors:
- принимает запрос на активацию;
- запускает VFX;
- включает временные платформы/коллайдеры;
- выключает их по таймеру или завершению сегмента;
- безопасно очищает состояние при смерти/пауze/restart.

В MVP маршрут заранее размещён в сегменте. Не генерировать mesh коллайдеры каждый кадр.

### 3.7. TrackSegment / TrackSequence

Каждый сегмент — prefab с:
- `SegmentDefinition` (ScriptableObject или компонент метаданных);
- входным/выходным соединением;
- длиной;
- списком допустимых измерений;
- флагом разрешения SHIFT;
- точками спавна препятствий и collectibles;
- тегами типа и сложности.

Сначала использовать авторскую последовательность сегментов. Генератор должен выбирать только совместимые сегменты.

### 3.8. Obstacle / Collectible

Препятствия отвечают за коллизии и локальное поведение. Препятствия слоя должны корректно отключать визуал и коллайдер при неактивном измерении.

Collectible при подборе вызывает событие, передаёт тип/значение и возвращается в pool.

### 3.9. ScoreManager

Слушает события дистанции, collectibles, Perfect Shift и комбо. Не должен напрямую модифицировать UI.

### 3.10. UI

UI отображает состояние систем и посылает пользовательские команды. UI не содержит логику физики и не изменяет Transform персонажа напрямую.

### 3.11. SaveService

Сохраняет локальные настройки и рекорд. Для MVP можно использовать PlayerPrefs за простым интерфейсом `ISaveService`, чтобы позднее заменить реализацию без переработки gameplay.

## 4. Поток данных

```text
Touch / UI / Gyroscope
          |
          v
      Input Layer
          |
          v
   RunnerController <---- GameFlow
      |       |
      |       +------> DimensionController ----> IDimensionObject
      |                         |
      |                         +--------------> EchoTrailController
      |
      +------> Track / Collision / Collectibles
                         |
                         v
                    Game Events
                         |
              +----------+----------+
              v                     v
         ScoreManager              UI
              |
              v
          SaveService
```

## 5. Параметры конфигурации

Вынести в ScriptableObjects или централизованные serializable settings:
- скорость бега и рост скорости;
- координаты полос;
- длительность lane change;
- сила/длительность прыжка;
- длительность подката;
- cooldown SHIFT или количество зарядов;
- время/окно Perfect Shift;
- длительность Echo Trail;
- чувствительность и dead zone гироскопа;
- значения очков и бонусов.

Избегать разброса магических чисел по коду.

## 6. Сегменты и безопасность генерации

Для каждого сегмента задать:
- `entryType` и `exitType`;
- доступные измерения;
- обязательный/необязательный переход SHIFT;
- минимальные требования к движению;
- безопасные lane/route варианты.

На MVP тестировать вручную заданную последовательность. Перед включением random generation создать валидатор, который подтверждает хотя бы один достижимый маршрут для каждой комбинации сегментов.

## 7. Технические решения

- Render Pipeline: URP.
- Input: Unity Input System.
- UI: uGUI + TextMeshPro допустимы для быстрого MVP; не смешивать с UI Toolkit без необходимости.
- Camera: простая собственная камера или Cinemachine; для MVP выбирать вариант с меньшим количеством зависимостей.
- Tests: Unity Test Framework.
- Addressables не обязательны в MVP.
- Сеть/мультиплеер не входят в MVP.

## 8. Запрещённые архитектурные антипаттерны

- Один MonoBehaviour на всю игру.
- Обращение к объектам сцены через поиск каждый кадр.
- Логика движения внутри UI Button callbacks.
- Генерация всего уровня одним случайным алгоритмом без проверки достижимости.
- Изменение измерения только через цвет постобработки.
- Создание/удаление сотен объектов каждый кадр.
- Зависимость core gameplay от рекламы, аналитики или онлайн-сервиса.

## 9. Реализация MVP (as-built, 2026-12-23)

Проект собран как рабочий Unity-проект (`Assets/_Project`, `Packages`, `ProjectSettings`), а не только комплект документов. Фактическая структура и отличия от первоначального плана:

### 9.1. Структура

```text
Assets/_Project/
  Art/            материалы URP/Lit, сгенерированный UI-спрайт circle.png
  Data/           ScriptableObject-конфиги (Movement, Input, Dimensions, Scoring, Track, Art/ArtConfig.asset, PostFx/NeonDistrictPostFx.asset)
  Editor/         ProjectBuilder.BuildAll, BuilderBuild.BuildAndroidApk, ArtCapture (look-dev), BuilderMaterials/Configs/Prefabs/Track/Scenes/Ui
  Prefabs/        Runner.prefab, TrackSegments/Segment_S01..S07.prefab
  Scenes/         Bootstrap.unity, MainMenu.unity, NeonDistrict_Prototype.unity, ArtPreview.unity (look-dev, не в Build Settings)
  Scripts/
    Core/         GameFlow, GameServices, GameEvents, GameBootstrap, AudioService, SettingsService, QualityService, ISaveService, SaveKeys ...
    Input/        InputManager, SwipeGestureDetector, TiltBalanceMath, InputConfig, RunnerCommand
    Player/       RunnerController, RunnerConfig
    CameraSystem/ FollowCamera
    Dimensions/   DimensionController, DimensionObject, DimensionObjectRegistry, DimensionConfig, DimensionTypes,
                  EchoTrailAnchor, EchoTrailConfig, PerfectShiftGate, WorldThemeController
    Track/        TrackDirector, TrackSequence, TrackSegment, SegmentDefinition, ParkourRailModule, BalanceBeamModule,
                  FinishLine, PursuerDrone
    Obstacles/    Obstacle, OscillatingObstacle, KillZone
    Collectibles/ Collectible
    Scoring/      ScoreManager, ScoreLedger, ScoreConfig, ScoreSnapshot
    UI/           MainMenuController, HUDController, PauseMenuController, ResultsPanel, SettingsPanel, SafeAreaFitter,
                  BalanceHoldButton, UIRefs
    Save/         GameSettings, SettingsService, PlayerPrefsSaveService, ISaveService
    Art/          ArtConfig, ObstacleTelegraph, RunnerShiftAccent, ShiftTransitionController, EchoTrailVisuals
  Tests/
    EditMode/     7 файлов, 58 тестов
    PlayMode/     PlayModeHarness + 9 файлов, 37 тестов
```

Всего: 61 runtime-скрипт (включая `Input/TiltBalanceMath.cs` и `Scripts/Art/*`), 11 editor-скриптов, 17 файлов тестов. Пространства имён: `ShiftRun.Core`, `ShiftRun.Input`, `ShiftRun.Player`, `ShiftRun.CameraSystem`, `ShiftRun.Dimensions`, `ShiftRun.Track`, `ShiftRun.Obstacles`, `ShiftRun.Collectibles`, `ShiftRun.Scoring`, `ShiftRun.UI`, `ShiftRun.Save`, `ShiftRun.Art`, `ShiftRun.EditorTools`, `ShiftRun.Tests.*`.

### 9.2. Отличия от исходных имён / плана

- `EchoTrailController` из §3.6 реализован как `EchoTrailAnchor` (anchor-компонент на сцене + `EchoTrailConfig`); отдельного контроллера-синглтона нет — anchor сам слушает `DimensionController.DimensionChanged` и `RunnerController.Instance`.
- `LaneMovement` из §3.4 не выделен в отдельный компонент: смещение по полосам с клэмпом 0..2 и плавным X-сглаживанием находится в `RunnerController` и конфигурируется `RunnerConfig` (`LaneCount`, `GetLaneX`, `laneChangeDuration`).
- `IDimensionObject` заменён компонентным `DimensionObject` (активен в Reality/Echo/Both, кэширует `Renderer`, `Collider`, `Light` и подписан на `DimensionController`).
- Сервисы (`Save`, `Settings`, `Audio`, `Haptics`) собраны в `GameServices` (`DontDestroyOnLoad`), создаваемом `RuntimeInitializeOnLoadMethod`; `GameFlow` перезагружает сцены при Restart/ReturnToMenu.
- Object pooling из §14.4 ТЗ пока не реализован: сегменты — авторские prefab'ы, создаваемые один раз при загрузке сцены; `Collectible` деактивируется и защищён от повторного сбора, но не возвращается в пул.
- Профили качества: `QualityService` в `GameServices` при старте выбирает Low/Medium/High (десктоп/редактор — High; Android — по ядрам/ОЗУ) и меняет только рантайм-копию URP-ассета (`renderScale`, MSAA, тени/shadowmap) и `QualitySettings`; исходные ассеты на диск не сохраняются. `targetFrameRate = 60` и `NeverSleep` заданы в `GameServices`.
- Ввод: `InputManager` — единая точка команд и состояния гироскопа/баланса; `SwipeGestureDetector` масштабирует порог по DPI; наклон считается `TiltBalanceMath` по `AttitudeSensor`/`Accelerometer` с градусными `gyroDeadZoneDegrees`/`gyroFullScaleDegrees`; клавиатурный dev-fallback обрабатывается в `PauseMenuController` (только для отладки в редакторе).
- Рендеринг: URP + один глобальный `Volume` (`NeonDistrictPostFx.asset`: ACES Tonemapping, Bloom 0.5/1.0/0.6, ColorAdjustments postExposure 0.5 / contrast 5 / saturation 8), один направленный свет; `FollowCamera` без Cinemachine — раздельное горизонтальное/продольное (`smoothTime = 0.12`) и вертикальное (`verticalSmoothTime = 0.38`) сглаживание, снэп при старте.
- Арт-слой (Sprint Review 02): `ArtConfig` (SO) — палитры Яви/Эха, акценты, окно телеграфа, параметры SHIFT-VFX/Echo Trail/частиц; `ObstacleTelegraph`, `RunnerShiftAccent`, `ShiftTransitionController`, `EchoTrailVisuals` используют `ArtConfig` и `MaterialPropertyBlock` (без мутации общих материалов). Материалы (`Assets/_Project/Art/Materials`, 51 шт., 33 эмиссивных с `_EMISSION`) и вся геометрия генерируются Editor Builder'ом (`BuilderMaterials/Prefabs/Track/Scenes`); `ArtCapture` — editor-only утилита реального GPU-рендера look-dev кадров в `Logs/art_capture/` (вне player build).

### 9.3. Поток выполнения

`GameBootstrap` (Bootstrap) → `MainMenuController` (Start/Settings, рекорды из `PlayerPrefs`) → загрузка `NeonDistrict_Prototype` → `GameFlow` (Countdown 1.4 c → Running; Paused с `timeScale = 0`; GameOver при `RunnerKilled`) → `TrackDirector` строит 7 сегментов, `RunnerController` бежит по `RunnerConfig`, `DimensionController` переключает `DimensionObject`/Echo Trail/тему, `ScoreManager` копит очки и финализирует забег (запись рекордов, `RunFinalized`) → `ResultsPanel` (Retry = `RestartRun`, выход в меню = `ReturnToMenu`).

### 9.4. Верификация

Autotests и сборка: см. `TEST_PLAN.md` §8 (Sprint Review 02, 2026-12-26: EditMode 58/58 PASS, PlayMode 37/37 PASS, `BuildAll` PASS, Android APK build PASS — 29 518 517 байт, SHA-256 `B979A5A53D77DBDE…E93ABA6D`; Sprint Review 01, 2026-12-25: EditMode 53/53 PASS, PlayMode 37/37 PASS, APK 28 358 666 байт, SHA-256 `F2B8B2B2…A268939A`). На Samsung `SM-S901N` (Android 16/API 36) 2026-12-24 выполнен частичный smoke предыдущей сборки APK (холодный старт, portrait/меню, сохранение настроек, Retry, рекорд — PASS; полный маршрут, гироскоп и сворачивание — NOT RUN); новый APK на устройстве не проверялся (ADB-устройство в финале недоступно). Android-приёмка и визуальная полировка остаются открытыми (`BACKLOG.md`).
