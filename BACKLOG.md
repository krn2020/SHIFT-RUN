# SHIFT RUN — Backlog MVP

Статусы: `TODO`, `IN PROGRESS`, `DONE`, `BLOCKED`. Агент обязан отмечать статус и оставлять ссылку на тест/результат.

**Правило отметок (обновлено 2026-12-25):** `DONE` ставится, когда функция реализована и подтверждена автотестами/сборкой в текущем окружении. Проверка на реальном Android-устройстве, визуальный проход в Game view и замеры производительности фиксируются отдельно в `SR-071`/`SR-072` и `TEST_PLAN.md` §8; Android-задачи не считаются полностью принятыми до ручного теста. Частичный smoke на устройстве выполнен 2026-12-24 для предыдущей сборки APK; сборка Sprint Review 01 на устройстве не проверялась (ADB-устройство в финале недоступно).

Фактические прогоны 2026-12-23 (Unity `6000.7.1f1`): EditMode `27/27 PASS`, PlayMode `25/25 PASS`, `ProjectBuilder.BuildAll` PASS, сборка APK PASS (`Builds/ShiftRun-Prototype.apk`). Ручные сценарии на устройстве — `NOT RUN`.
Повторные прогоны 2026-12-24 после добавления `QualityService`: EditMode `36/36 PASS`, PlayMode `25/25 PASS`.
Sprint Review 01 (2026-12-25): EditMode `53/53 PASS`, PlayMode `37/37 PASS`, Android APK build PASS (`28 358 666` байт, SHA-256 `F2B8B2B285780F7C4AAD6804D6F99B8396361A45F220CA337DD16C26A268939A`). На Samsung `SM-S901N` (Android 16/API 36) 2026-12-24 выполнен частичный smoke предыдущей сборки APK: холодный старт, portrait/меню, сохранение настроек, Retry и рекорд — PASS; полный маршрут, гироскоп и сворачивание — NOT RUN; новая сборка на устройстве не проверялась.

## EPIC 0 — Аудит и каркас

- [x] **SR-001 [P0] Аудит репозитория.** Определить, пустой ли проект, зафиксировать Unity version, проверить Git status и существующие сцены.
  - Статус: **DONE**. Репозиторий не под Git; на входе только комплект документов. Решение и версия зафиксированы в `DECISIONS.md` (D-013).
- [x] **SR-002 [P0] Unity project setup.** Создать/проверить Unity 6.7 LTS, URP, Android Build Support, Input System, Test Framework.
  - Статус: **DONE**. Unity `6000.7.1f1 (d6f3d73be958)`, URP `17.7.0` (каркас из встроенного URP-шаблона), Input System `6.7.0`, uGUI `2.7.0`, Test Framework `1.9.0`; Android SDK/NDK/OpenJDK/IL2CPP установлены. Пакеты зафиксированы в `Packages/manifest.json` и `packages-lock.json`; сторонних/сетевых/рекламных SDK нет.
- [x] **SR-003 [P0] Сцены и bootstrap.** Создать Bootstrap/MainMenu/NeonDistrict_Prototype или минимальный эквивалент.
  - Статус: **DONE**. `ProjectBuilder.BuildAll` создаёт `Bootstrap.unity` → `MainMenu.unity` → `NeonDistrict_Prototype.unity`, порядок задан в Build Settings. Проверено: `SceneFlowPlayModeTests.BootstrapScene_LoadsMainMenu_AndStartButtonLaunchesGameplay` — PASS.

## EPIC 1 — Core Runner

- [x] **SR-010 [P0] Greybox track.** Прямая тестовая трасса с тремя полосами, простыми стенками и метками сегментов.
  - Статус: **DONE**. 7 авторских prefab-сегментов (`Segment_S01..S07`) с `SegmentDefinition`, `TrackDirector`/`TrackSequence`, 3 полосы X = −2 / 0 / +2 из `RunnerConfig`; визуальные метки и парапеты из примитивов/материалов.
- [x] **SR-011 [P0] Runner movement.** Автоматический бег, lane switching, прыжок, подкат.
  - Статус: **DONE**. `RunnerController` (CharacterController): Running/Jumping/Sliding, клэмп полос 0..2. Проверено: `RunnerPlayModeTests` (`Running_MovesRunnerForwardAutomatically`, `LaneChange_ReachesTargetLaneAndClampsAtTrackEdges`, `Jump_ReturnsToRunningAfterLanding`, `Slide_ShrinksCapsuleAndRestoresAfterDuration`) — PASS.
- [x] **SR-012 [P0] Collision/death/restart.** Столкновение, GameOver, перезапуск.
  - Статус: **DONE**. `Obstacle.IsLethal` + `RunnerController.Kill(DeathCause)` идемпотентен, `GameFlow` → `GameOver`, `RestartRun()` перезагружает сцену. Проверено: `RunnerPlayModeTests.Collision_WithLethalObstacle_EndsRunExactlyOnce`, `Collision_WithNonLethalObstacle_DoesNotEndRun`, `FallBelowDeathHeight_EndsRunAsFell`; `SceneFlowPlayModeTests.GameplayScene_RunnerKilled_ShowsResults_AndRestartReloadsFreshRun` — PASS.
- [x] **SR-013 [P0] Camera.** Камера третьего лица, follow smoothing, portrait framing.
  - Статус: **DONE**. `FollowCamera` (позиция/взгляд со сглаживанием, снэп при старте) установлена в `NeonDistrict_Prototype`; URP-постобработка `NeonDistrictPostFx`. Sprint Review 01: добавлено раздельное вертикальное сглаживание `verticalSmoothTime = 0.38` (против `smoothTime = 0.12`), чтобы прыжки не вызывали «боб» кадра; параметры записаны в сцену и `BuilderScenes`. Проверено: `FollowCameraPlayModeTests` (portrait-композиция и видимость бегуна/трассы/полос, прыжок и смена полосы без рывков и выхода из кадра, плавный подъём на высоту рельса) — PASS. Визуальная оценка в Game view/на устройстве — NOT RUN (SR-071).

## EPIC 2 — Dimensions / SHIFT

- [x] **SR-020 [P0] Dimension model.** Reality/Echo enum/state and common dimension object behaviour.
  - Статус: **DONE**. `DimensionId{Reality,Echo}`, `DimensionMask`, `DimensionObject` (Renderer/Collider/Light, общий реестр `DimensionObjectRegistry`), `DimensionController`. Проверено: `DimensionPlayModeTests.Shift_TogglesDimensionCollidersAndEnforcesCooldown` — PASS.
- [x] **SR-021 [P0] Shift input and transition.** Кнопка SHIFT, безопасная проверка перехода, визуальная обратная связь.
  - Статус: **DONE**. `DimensionController.TryShift()` возвращает `Success/Perfect/RejectedCooldown/RejectedSegment/RejectedUnsafe/RejectedNotRunning`; safety-проверка перекрытия цель-объектов (расширение 0.08 м); HUD-кнопка SHIFT, вспышка/подсказки. Проверено: `Shift_UnsafeTargetOverlappingRunner_IsRejectedWithoutSideEffects`, `Shift_RespectsSegmentAllowShiftAndAllowedDimensions` — PASS.
- [x] **SR-022 [P1] Paired route segment.** Один сегмент, где Явь и Эхо имеют различающиеся платформы и препятствия.
  - Статус: **DONE**. `S02_FirstShift`, `S05_EchoBridge`, `S07_TheBreach` содержат Reality/Echo-барьеры, Echo Trail и разные маршруты; переключение collider/renderer проверено в PlayMode, смена темы мира — `WorldThemeController`. Визуальная оценка в Game view — NOT RUN (см. SR-071).
- [x] **SR-023 [P1] Perfect Shift.** Тайминг-окно на специальном gate.
  - Статус: **DONE**. `PerfectShiftGate` + окно в `DimensionController`, cooldown ×0.5, бонус `PerfectShiftBonus = 100` и событие `GameEvents.PerfectShift`. Проверено: `DimensionPlayModeTests.PerfectShiftGate_GrantsPerfectOutcomeShorterCooldownAndBonusEvent` — PASS. Гейты размещены в S02, S05, S07.

## EPIC 3 — Echo Trail

- [x] **SR-030 [P1] EchoTrailAnchor.** Компонент запускает заранее подготовленный Echo Trail prefab/маршрут.
  - Статус: **DONE**. `EchoTrailAnchor`: активация в Echo в зоне якоря, заранее размещённые платформы, таймер `TrailDuration = 9 c`, предупреждение `BlinkHz = 7 Гц`, удержание пока бегун над маршрутом. Проверено: `EchoTrailPlayModeTests` (активация/таймаут, удержание, пауза/возобновление, смерть) — PASS. Два anchor размещены в S05 и S07.
- [x] **SR-031 [P1] Temporary collision lifecycle.** Надёжное включение/выключение временных платформ и очистка при restart/pause.
  - Статус: **DONE**. `trailRoot.SetActive(false)` + отключение рендереров; таймер замирает в Paused (timeScale 0); при смерти/рестарте коллайдеры не остаются включёнными. Проверено: `EchoTrailPlayModeTests.EchoTrail_TimerIsFrozenDuringPause_ThenCleanupCompletesAfterResume`, `EchoTrail_DeactivatesWhenRunnerDies`; `SceneFlowPlayModeTests` проверяет неактивность всех anchor после Restart — PASS.
- [ ] **SR-032 [P2] Echo Trail visual pass.** Лента, частицы, звук, цветовая обратная связь.
  - Статус: **IN PROGRESS**. Есть emission-материалы, blink-предупреждение, звук `SfxId.TrailActivate` и idle/active визуал якоря; частиц/VFX-ленты нет. Визуальная оценка на мобильном экране — NOT RUN.

## EPIC 4 — Parkour / Gyroscope

- [x] **SR-040 [P1] One parkour module.** Реализовать один модуль wall-run или rail-grind; выбрать менее рискованный для текущей трассы.
  - Статус: **DONE**. Выбран rail-grind: `ParkourRailModule` в `S03_ParkourRail` (вход в триггер из Running на земле → `Grinding` → snap к рельсу → `Running` на конце). Проверено: `ParkourAndBalancePlayModeTests.ParkourRail_AttachesRunnerAndReleasesAtRailEnd` — PASS.
- [ ] **SR-041 [P2] Balance segment.** Гироскоп для балансирования на узком участке.
  - Статус: **IN PROGRESS** (код и автотесты готовы; ожидает проверки реального датчика в SR-071). `BalanceBeamModule` в `S04_BalanceBeam`: drift, `maxOffset = 1.3`, падение → `Kill(Fell)`; гироскоп запрашивается только на сегменте (`InputManager.RequestGyro`). Sprint Review 01: измерение наклона заменено на `TiltBalanceMath` по `AttitudeSensor` (основной) и `Accelerometer` (fallback) с калибровкой нейтрали; `InputConfig` переведён на `gyroDeadZoneDegrees = 4`, `gyroFullScaleDegrees = 30`, `gyroSensitivityScale = 1`; сохранены чувствительность/инверсия и touch fallback (`BalanceHoldButton`, touch приоритетнее). Проверено: `TiltBalanceMathTests`, `ConfigValidationTests`, `GyroBalancePlayModeTests` (нейтраль, наклон в обе стороны, смещённая нейтраль, accelerometer, отсутствие датчика/touch), `ParkourAndBalancePlayModeTests` — PASS. Реальный гироскоп на устройстве — NOT RUN.
- [ ] **SR-042 [P2] Pause/resume sensor handling.** Корректная работа gyro/input после сворачивания приложения.
  - Статус: **IN PROGRESS** (автотесты lifecycle готовы; поведение после сворачивания на реальном устройстве — NOT RUN). `InputManager` отпускает гироскоп при выходе из Balancing/смерти, паузе, потере фокуса и `OnDisable`; при возобновлении Running с активным запросом перевключает датчик и перекалибрует нейтраль (`wasUpdatedThisFrame`). `GameFlow` ставит автопаузу при потере фокуса. Проверено: `GyroBalancePlayModeTests.PauseAndResume_DisablesSensorAndRecalibratesNeutral`, `OnDisable_ReleasesSensorAndClearsRequest` — PASS.

## EPIC 5 — Gameplay content

- [x] **SR-050 [P1] Obstacles set.** Минимум 6 типов препятствий, включая dimension-specific.
  - Статус: **DONE** (визуал — placeholder-примитивы, ручная оценка читаемости — NOT RUN). В сегментах размещены 6 типов: `LowHurdle` (прыжок), `OverheadBeam` (подкат), `FullBlocker`, `OscillatingBarrier`, Reality-барьер, Echo-барьер; плюс `KillZone`/провалы. PlayMode покрывает lethal/non-lethal и dimension-объекты — PASS.
- [ ] **SR-051 [P1] Collectibles.** Echo Shards/credits, pickup effect, counter.
  - Статус: **IN PROGRESS**. `Collectible` собирается один раз, скрывается, шлёт `GameEvents.CollectibleCollected`, увеличивает счётчик и комбо; проверено `CollectibleAndScorePlayModeTests.Collectible_GrantsOnce_AndCannotBeCollectedAgainAfterReactivation` — PASS. Object pool и отдельный pickup-VFX не реализованы (объект просто деактивируется).
- [x] **SR-052 [P1] Segment sequence.** Собрать Rooftop → First Shift → Parkour → Echo Bridge → Hunter → Breach.
  - Статус: **DONE** (автоаудит полного маршрута; непрерывное ручное прохождение игроком — NOT RUN, SR-071). Собраны 7 сегментов (1000 м): S01 Rooftop 150, S02 First Shift 160, S03 ParkourRail 140, S04 BalanceBeam 90, S05 EchoBridge 150, S06 Hunter 140, S07 TheBreach 170; `FinishLine` в S07; валидатор `SegmentDefinition.Validate`/`TrackSequence.Validate`. Sprint Review 01: `FullRunPlayModeTests` проверяет порядок/длины/границы S01–S07, точки входа/выхода, размещение всех препятствий, gate/barrier/anchor/rail/balance/finish, переходы измерений в S02 и S07, активацию финального Echo Trail, завершение на `FinishLine` → `Completed`, Retry и чистый перезапуск — PASS.
- [ ] **SR-053 [P2] Simple pursuer.** Дрон/преследователь как scripted pressure section.
  - Статус: **IN PROGRESS**. `PursuerDrone` (визуальный дрон без урона) размещён в `S06_Hunter`; `FullRunPlayModeTests` подтверждает наличие дрона в S06; сцена загружается без ошибок. Визуальная оценка давления/завершения секции в реальном забеге — NOT RUN (см. SR-052, SR-071).

## EPIC 6 — UI / Progress

- [x] **SR-060 [P1] Main menu and gameplay HUD.**
  - Статус: **DONE**. MainMenu (Start, Settings, рекорды), HUD (пауза, счёт, дистанция, shards, combo, индикатор измерения, SHIFT, подсказки, countdown), `SafeAreaFitter`, Canvas 1080×1920, uGUI + TMP (динамический LiberationSans SDF с кириллицей). Проверено: `SceneFlowPlayModeTests` (запуск из меню, HUD-счёт/дистанция «М», открытие/закрытие Pause) — PASS. Визуальная проверка safe area на устройстве — NOT RUN (SR-071).
- [x] **SR-061 [P1] Results and restart.**
  - Статус: **DONE**. `ResultsPanel` показывает заголовок по причине (`СТОЛКНОВЕНИЕ`/`ПАДЕНИЕ`/`ЗАБЕГ ЗАВЕРШЁН`), счёт, дистанцию, shards, best, бейдж нового рекорда, Retry; `GameFlow.RestartRun()` и `ReturnToMenu()` перезагружают сцену. Проверено: `SceneFlowPlayModeTests.GameplayScene_RunnerKilled_ShowsResults_AndRestartReloadsFreshRun` — PASS.
- [x] **SR-062 [P1] Local save.** Лучший score/distance и настройки.
  - Статус: **DONE**. `ISaveService`/`PlayerPrefsSaveService` (`SaveKeys` = `shift_run.*`), `SettingsService`/`GameSettings`; `ScoreManager` финализирует забег один раз, пишет только новый максимум. Проверено: `CollectibleAndScorePlayModeTests.RunEnd_PersistsBestScoreAndDistance_WhenNewRecord`, `RunEnd_DoesNotOverwriteHigherStoredBest`, `SettingsServiceTests` (EditMode) — PASS. Перезапуск приложения на устройстве — NOT RUN.
- [x] **SR-063 [P2] Settings.** Звук, музыка, вибрация, управление, gyro sensitivity.
  - Статус: **DONE** (кроме ручного UI-прохода). `SettingsPanel`: музыка, SFX, вибрация, вкл/выкл гироскопа, инверсия оси, чувствительность 0.25–2.5; сохраняется через `SettingsService` и применяется к `AudioService`/`Haptics`/`InputManager`; EditMode-тесты настроек — PASS. Ручное взаимодействие с UI на устройстве — NOT RUN.

## EPIC 7 — Android / Quality

- [ ] **SR-070 [P1] Android profile.** Portrait, ARM64, icon/splash placeholders, package ID placeholder.
  - Статус: **IN PROGRESS** (осталось подтвердить финальную сборку на устройстве). Профиль применён: package `com.shiftrun.prototype`, version 0.1.0 (code 1), portrait, ARM64, IL2CPP, minSdk 26, targetSdk 36, default Unity icon. APK пересобран 2026-12-25: `Builds/ShiftRun-Prototype.apk`, 28 358 666 байт, SHA-256 `F2B8B2B285780F7C4AAD6804D6F99B8396361A45F220CA337DD16C26A268939A`, подпись Android Debug (v2). Предыдущая сборка устанавливалась и запускалась на Samsung `SM-S901N` 2026-12-24; новая сборка на устройстве не проверялась.
- [ ] **SR-071 [P1] Device smoke test.** Проверить запуск, ввод, паузу, resume, restart на Android устройстве.
  - Статус: **IN PROGRESS** (частичный smoke выполнен 2026-12-24 на предыдущей сборке APK). Устройство: Samsung `SM-S901N`, Android 16/API 36, экран 1080×2340, ADB `192.168.0.11:38209`; артефакты — `C:\Users\Public\smoke\`. PASS: холодный старт, portrait/меню, открытие настроек, изменение и сохранение настроек после перезапуска (после проверки возвращены `gyro=1.00`, `vibration=on`, `invert=off`), Retry и сохранение рекорда. При повторном запуске бегун погиб на `LowHurdle` примерно на 27 м (полный маршрут без ручного управления не пройден). NOT RUN: свайпы/SHIFT/Echo Trail, реальный гироскоп и touch-fallback на Balance, сворачивание/возврат приложения, финальная сборка Sprint Review 01 (ADB-устройство в финале недоступно), замеры производительности. Без этих проверок Android-задачи не переводятся в DONE.
- [ ] **SR-072 [P1] Performance pass.** Pooling, VFX budget, lights, profiler notes.
  - Статус: **IN PROGRESS**. `QualityService` в `GameServices` применяет профиль Low/Medium/High при старте (Auto: редактор/десктоп — High; Android — по числу ядер и ОЗУ: ≥8 ядер/≥6 ГБ — High, ≥6/≥4 ГБ — Medium, иначе Low): renderScale 0.70/0.85/1.0, MSAA 1/1/2, тени 16/30/48 м, shadowmap 512/1024/2048, ShadowQuality Disable/HardOnly/All; меняется только рантайм-копия URP-ассета, без записи на диск. Проверено: `QualityServiceTests` (9 тестов на `ResolveAutoTier`) — PASS, EditMode 53/53 (2026-12-25); применение профиля при старте проверяется в `SceneFlowPlayModeTests`. Статически: сегменты — авторские prefab-модули без рантайм-спавна каждый кадр, трасса строится один раз, Echo Trail не аллоцирует объекты в Update; жизненный цикл временных коллайдеров покрыт PlayMode-тестами. Не сделано: object pooling для collectibles/повторяемых объектов, реальные замеры FPS/памяти/GC на устройстве — NOT RUN.
- [x] **SR-073 [P1] Documentation update.** Поддержать актуальность README/architecture/test plan.
  - Статус: **DONE**. Обновлены `README.md`, `DECISIONS.md` (D-013…), `ARCHITECTURE.md` (§9 as-built), `TEST_PLAN.md` (§8 фактические прогоны), этот backlog.

## Рекомендуемый порядок

SR-001 → SR-002 → SR-003 → SR-010 → SR-013 → SR-011 → SR-012 → SR-020 → SR-021 → SR-022 → SR-030 → SR-031 → SR-040 → SR-050 → SR-051 → SR-052 → SR-060 → SR-061 → SR-062 → SR-070 → SR-071 → SR-072.

Не начинать с SR-032, SR-041 или SR-053, если core runner и переключение измерений ещё не работают.

## Следующие шаги

1. **SR-071/SR-070 (нужно устройство):** установить `Builds/ShiftRun-Prototype.apk` на Android ARM64 (minSdk 26), пройти `TEST_PLAN.md` §4, записать модель/версию Android/результаты, проверить гироскоп и touch fallback, сворачивание/возврат, сохранение рекорда после перезапуска приложения.
2. **SR-051/SR-072:** добавить пул для collectibles (и при необходимости сегментов), замерить FPS/память/GC на устройстве; профили качества Low/Medium/High уже реализованы (`QualityService`).
3. **SR-052/SR-053:** пройти Prototype Run до `FinishLine` целиком, проверить достижимость маршрутов без gyro и с gyro, при необходимости подстроить расстановку препятствий.
4. **SR-032/SR-013:** визуальный проход Echo Trail и камеры в Game view/на устройстве, добавить простые VFX (лента/частицы) и проверить читаемость сигналов препятствий.
5. Перед релизом: решить вопрос стандартного Android-разрешения `INTERNET`, добавляемого Unity по умолчанию (сетевых SDK/кода в проекте нет), и заменить debug-подпись на собственную вне репозитория.
