# SHIFT RUN — Decision Log

Фиксирует согласованные продуктовые и технические решения. Новые архитектурно значимые решения добавлять сюда с датой, контекстом и последствиями.

## Зафиксировано

| ID | Решение | Причина / последствия |
|---|---|---|
| D-001 | Название проекта — SHIFT RUN | Рабочее название продукта. |
| D-002 | Платформа первой версии — Android | Оптимизация и тестирование прежде всего под мобильные устройства. |
| D-003 | Движок — Unity 6.7 LTS, URP | Единая поддерживаемая LTS-линия; точный patch закрепить в проекте. |
| D-004 | Основной формат — 3D runner в portrait | Свайповое управление и мобильная сессия. |
| D-005 | Визуальный стиль D — гибридный полуреализм | Реалистичная основа + фантастические/магические эффекты. |
| D-006 | Первый мир — Neon District | Позволяет быстро проверить городскую трассу, поезд, стены и измерения. |
| D-007 | Два измерения — ЯВЬ и ЭХО | Главная игровая система; должны менять геометрию и коллизии. |
| D-008 | Фирменная механика — SHIFT FLOW + Echo Trail | Переключение мира и временные энергетические маршруты. |
| D-009 | Основное управление — свайпы; PRO добавляет gyro | Доступность для новичков и глубина для опытных игроков. |
| D-010 | MVP строится из авторских сегментов | Безопаснее и проще проверять, чем полностью случайная геометрия. |
| D-011 | Echo Trail MVP работает на специальных anchors | Не пытаться на первом этапе строить произвольную физическую трассу из любой траектории. |
| D-012 | В MVP нет рекламы, покупок, онлайн и аналитики | Сначала подтвердить core gameplay. |

## Допущения MVP

- Уровень — тестовая последовательность 90–150 секунд, не полная кампания.
- Переключение разрешено по правилам сегмента, а не абсолютно в любой точке.
- Эхо-платформы и временные мосты заранее подготовлены.
- На старте допускаются placeholder-модели и примитивы.
- Один паркур-модуль достаточен для первого вертикального среза.

## Открытые вопросы — не блокируют старт

1. Минимальная поддерживаемая версия Android и список эталонных устройств.
2. Точный способ оплаты/лицензирования финальных 3D-ассетов.
3. Нужен ли персонаж с выбором пола/внешности или один основной герой.
4. Будет ли SHIFT иметь энергию, cooldown или заряд от Echo Shards после плейтеста.
5. Окончательная структура кампании и сюжет.
6. Монетизация и публикация в Google Play.

Агент не должен самостоятельно превращать открытые вопросы в масштабные подсистемы. Для MVP выбирать простейшее обратимое решение и записывать его.

## Зафиксировано агентом при реализации MVP (2026-12-23)

| ID | Решение | Причина / последствия |
|---|---|---|
| D-013 | Unity `6000.7.1f1 (d6f3d73be958)`; URP `17.7.0` (каркас из встроенного шаблона `urp-blank-17.3.2`), Input System `6.7.0`, uGUI `2.7.0`, Test Framework `1.9.0`, TextMeshPro (TMP Essentials распакованы в `Assets/TextMesh Pro/`) | Единая зафиксированная версия; HDRP и сторонние/сетевые/рекламные SDK не используются. Android-модули (SDK/NDK/OpenJDK/IL2CPP) установлены в редактор. |
| D-014 | Сцены `Bootstrap` → `MainMenu` → `NeonDistrict_Prototype`, порядок 0/1/2 в Build Settings; `RestartRun()`/`ReturnToMenu()` перезагружают сцену | Минимальный предсказуемый flow без аддитивных сцен; сброс состояния забега гарантирован перезагрузкой. |
| D-015 | `GameServices` (`DontDestroyOnLoad`, `RuntimeInitializeOnLoadMethod(BeforeSceneLoad)`): `ISaveService`/`PlayerPrefsSaveService` (ключи `shift_run.*`), `SettingsService`/`GameSettings`, процедурный `AudioService` (`SfxId` + loop-музыка через `AudioClip.Create`), `Haptics`; `targetFrameRate = 60`, `NeverSleep` | Нет внешних аудио/сетевых зависимостей; сохранение и настройки доступны во всех сценах. |
| D-016 | Ввод только через Input System и `InputManager`: команды `RunnerCommand`, свайпы через `SwipeGestureDetector` (мин. 72 px @160 dpi, макс. длительность 0.7 c), клавиатурный dev-fallback (WASD/стрелки/Space/Shift/E/Esc) в `PauseMenuController`; гироскоп запрашивается только `RequestGyro(true)` на Balance-сегменте, touch fallback приоритетнее гироскопа | Изоляция геймплея от источника ввода; гироскоп не влияет на обычный бег; настройки чувствительности/инверсии/dead zone централизованы в `InputConfig`/`GameSettings`. |
| D-017 | `RunnerController` на `CharacterController`: 3 полосы X = −2/0/+2 (`RunnerConfig`), состояния Idle/Running/Jumping/Sliding/Grinding/Balancing/Dead, `Kill(DeathCause)` идемпотентен, `FallDeathY = −5`, коллизии — `Physics.OverlapCapsuleNonAlloc` с триггерами + `Obstacle.IsLethal` | Один физический контроллер без Rigidbody; конфиг в ScriptableObject; повторная смерть/события исключены. |
| D-018 | Измерения: `DimensionId{Reality,Echo}`, `DimensionMask`, `DimensionObject` (Renderer/Collider/Light, реестр `DimensionObjectRegistry`, проверка перекрытия по кэшированным `BoxCollider` с расширением 0.08 м), `DimensionController.TryShift()` с проверками Running/сегмента/cooldown/безопасности; `PerfectShiftGate` → cooldown ×0.5 и бонус | Смена слоя меняет и визуал, и коллизии; небезопасный SHIFT отклоняется без побочных эффектов; Perfect Shift поощряет тайминг, но не блокирует маршрут. |
| D-019 | Echo Trail: `EchoTrailAnchor` + заранее размещённые платформы; активация в Echo в зоне якоря; `TrailDuration = 9 c`, `WarningDuration = 1.8 c`, `BlinkHz = 7 Гц`; удержание, пока бегун в диапазоне z маршрута; деактивация по таймеру/смерти/рестарте; пауза замораживает таймер (timeScale 0) | Гарантированное выключение коллайдеров и рендереров, отсутствие падения из-за исчезновения платформы под игроком. Частиц/VFX-ленты в MVP нет — только emission, blink и SFX. |
| D-020 | Трасса: `TrackDirector` инстанцирует `TrackSequence`; 7 авторских сегментов общей длиной ~1000 м: `S01_Rooftop` 150, `S02_FirstShift` 160, `S03_ParkourRail` 140, `S04_BalanceBeam` 90, `S05_EchoBridge` 150, `S06_Hunter` 140, `S07_TheBreach` 170; `FinishLine` в S07; `SegmentDefinition` с `allowShift`/`allowedDimensions`/`tags`; процедурная генерация не входит в MVP | Предсказуемая композиция, валидируемые метаданные, возможность позже подключить генератор с проверкой достижимости. |
| D-021 | Parkour: `ParkourRailModule` (rail-grind, вход из Running на земле, snap к рельсу, выход по z); Balance: `BalanceBeamModule` (`centerX = 0`, `maxOffset = 1.3`, `driftSpeed = 1.4`, `driftFrequency = 1`, `driftPhase = π`, `correctionSpeed = 1.8`), выход за `maxOffset` → `Kill(Fell)` | Выбран менее рискованный rail-grind; Balance проверяет gyro-гипотезу и проходим сенсорным fallback. |
| D-022 | Скоринг: `ScoreLedger`/`ScoreManager`; множитель `min(5, 1 + combo × 0.1)`, комбо-таймаут 5 c, shard 25, Perfect Shift 100, 1 очко/м; `ScoreManager` финализирует забег один раз, пишет только новые максимумы `BestScore`/`BestDistance` и поднимает `RunFinalized` | Единый расчёт очков и сохранения; UI только отображает события. `Collectible` защищён от повторной выдачи (`IsCollected`), но object pool пока не реализован — объект деактивируется. |
| D-023 | UI: uGUI + TMP, Canvas 1080×1920 Scaler, `SafeAreaFitter`; экраны `MainMenuController`, `HUDController`, `PauseMenuController`, `ResultsPanel`, `SettingsPanel`, `BalanceHoldButton`; тексты на русском через динамический `LiberationSans SDF` | Покрывает экраны ТЗ §13; portrait safe area; UI только отправляет команды и слушает события. |
| D-024 | Арт и контент: только placeholder-примитивы и собственные материалы URP/Lit (`Assets/_Project/Art`), генерируемый `circle.png` для UI; внешние ассеты не скачивались | Соблюдение лицензионных ограничений и запрета на чужой контент. |
| D-025 | Editor-инструменты: `ShiftRun.EditorTools.ProjectBuilder.BuildAll()` детерминированно создаёт материалы, конфиги, префабы, сцены и применяет ProjectSettings; `ShiftRun.EditorTools.BuilderBuild.BuildAndroidApk()` собирает APK (`Builds/ShiftRun-Prototype.apk`) | Позволяет воспроизводимо пересобрать проект/контент и APK в batchmode. |
| D-026 | Проверки от 2026-12-23: EditMode 27/27 PASS, PlayMode 25/25 PASS, `BuildAll` PASS, APK PASS (28 355 166 байт, ARM64, IL2CPP, portrait, `com.shiftrun.prototype`, minSdk 26, targetSdk 36, подпись Android Debug). Ручной тест на устройстве и профилирование — NOT RUN | Android-задачи не считаются принятыми до проверки на устройстве (`BACKLOG.md` SR-070/SR-071, `TEST_PLAN.md` §8). APK содержит стандартное разрешение Unity `INTERNET` и `VIBRATE`; сетевых SDK/кода нет — вопрос удаления `INTERNET` решить перед релизом. |
| D-027 | Открытые вопросы исходного комплекта (мин. Android, ассеты, персонаж, энергия SHIFT, кампания, монетизация) остаются открытыми | MVP не расширяет scope: один Prototype Run, один мир, placeholder-графика, без рекламы/аналитики/онлайна. |
| D-028 | Профили качества: `QualityService` в `GameServices` (`ApplyAuto` при старте). Auto: десктоп/редактор → High; Android — ≥8 ядер и ≥6 ГБ → High, ≥6 ядер и ≥4 ГБ → Medium, иначе Low. Параметры: renderScale 0.70/0.85/1.0, MSAA 1/1/2, shadowDistance 16/30/48 м, shadowmap 512/1024/2048, `UnityEngine.ShadowQuality` Disable/HardOnly/All; изменяется только рантайм-копия URP-ассета (без сохранения на диск) | Простые профили производительности без изменения ассетов. Проверено 2026-12-24: EditMode 36/36 PASS (`QualityServiceTests` — 9 тестов), PlayMode 25/25 PASS (включая применение профиля при старте в `SceneFlowPlayModeTests`). Object pooling и замеры FPS/памяти/GC на устройстве остаются в SR-051/SR-072 (NOT RUN). |
| D-029 | Sprint Review 01 (2026-12-25): измерение наклона вынесено в `TiltBalanceMath` (`ShiftRun.Input`). Основной источник — `AttitudeSensor` (относительный roll от откалиброванного нейтрального кватерниона), fallback — `Accelerometer` (roll по проекции гравитации, относительный угол через `Mathf.DeltaAngle`). `InputConfig`: `gyroDeadZoneDegrees = 4`, `gyroFullScaleDegrees = 30`, `gyroSensitivityScale = 1`, валидация `fullScale > deadZone`. Положительный наклон = верх устройства вправо. Touch имеет приоритет над датчиком; датчик включается только на `RequestGyro(true)`, отключается при `RequestGyro(false)`/выходе из Running/паузе/потере фокуса/`OnDisable`; при возобновлении нейтраль перекалибруется по первому свежему валидному отсчёту (`wasUpdatedThisFrame`). | Исправлена семантическая ошибка использования `angularVelocity.z` как угла наклона; градусные пороги читаемы и тестируемы, fallback без гироскопа и без датчика сохранён. Проверено: EditMode `TiltBalanceMathTests` + `ConfigValidationTests`, PlayMode `GyroBalancePlayModeTests` (attitude ±, смещённая нейтраль, accelerometer fallback, без датчика/touch, пауза/возобновление, OnDisable). Реальный датчик на устройстве — NOT RUN (SR-071). |
| D-030 | Sprint Review 01 (2026-12-25): `FollowCamera` разделяет горизонтальное/продольное (`smoothTime = 0.12`) и вертикальное (`verticalSmoothTime = 0.38`) сглаживание, чтобы прыжки не создавали вертикальный «боб» кадра; параметры авторятся в `BuilderScenes` и сериализованы в `NeonDistrict_Prototype`. Portrait-композиция и плавность проверяются `FollowCameraPlayModeTests`. | Уменьшен вертикальный сдвиг камеры при прыжках с сохранением плавного подъёма на рельс; поведение в реальном Game view/на устройстве — NOT RUN (SR-013/SR-071). |
