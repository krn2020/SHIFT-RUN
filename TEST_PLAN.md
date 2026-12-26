# SHIFT RUN — Test Plan MVP

## 1. Общие правила

- Unit/EditMode tests использовать для чистой логики: lane bounds, score, config validation, dimension state rules.
- PlayMode tests использовать для взаимодействия компонентов, коллизий, смены измерения и lifecycle временных платформ.
- Ручной тест на Android обязателен перед отметкой Android задачи как DONE.
- При отсутствии Unity Editor/устройства у агента статус — PARTIAL, а не DONE.

## 2. EditMode tests

1. Lane index не выходит за диапазон 0..2.
2. Команда движения за край игнорируется или ограничивается корректно.
3. Score за событие начисляется ровно один раз.
4. Best score обновляется только при новом максимуме.
5. Конфигурация сегмента содержит валидную длину и типы входа/выхода.
6. Переключение измерения отклоняется, если сегмент запрещает SHIFT.
7. Cooldown/charges не уходят в отрицательное значение.

## 3. PlayMode tests

1. Runner автоматически перемещается вперёд во время Running.
2. Runner не двигается во время Paused.
3. Lane change достигает заданной полосы без выхода за ширину трассы.
4. Jump возвращает персонажа в состояние Running после приземления.
5. Slide завершается и восстанавливает коллайдер/состояние.
6. Столкновение вызывает GameOver один раз.
7. Restart очищает состояние забега и возвращает игрока на старт.
8. Переключение Reality/Echo меняет активность dimension-specific collider.
9. Небезопасный Shift не активирует невозможное/заблокированное состояние.
10. Echo Trail включает платформы, затем отключает их по таймеру.
11. Echo Trail cleanup работает после Restart и Pause.
12. Collectible нельзя собрать повторно после возврата объекта в pool.

## 4. Ручные сценарии

### 4.1. Первый запуск

- Установить APK.
- Запустить игру.
- Проверить portrait orientation, safe area и главный экран.
- Начать забег.

### 4.2. Основное управление

- Выполнить свайп влево и вправо несколько раз.
- Проверить ограничения на крайних полосах.
- Выполнить прыжок и подкат.
- Проверить, что быстрые последовательные вводы не вызывают зависание анимации.

### 4.3. SHIFT

- Переключиться из Яви в Эхо и обратно.
- Убедиться, что изменились геометрия/коллизии, а не только оттенок.
- Попробовать переключение в запрещённой зоне.
- Убедиться, что персонаж не появляется внутри препятствия.

### 4.4. Echo Trail

- Достичь anchor.
- Активировать маршрут.
- Пройти по временной платформе.
- Дождаться выключения платформ.
- Повторить с паузой и restart.

### 4.5. Гироскоп

- Пройти Balance сегмент с включённым гироскопом.
- Проверить левый/правый наклон.
- Изменить чувствительность.
- Отключить gyro и пройти альтернативным сенсорным способом.
- Свернуть и восстановить приложение.

### 4.6. Завершение забега

- Столкнуться с препятствием.
- Проверить Game Over и итоговые значения.
- Запустить Retry.
- Перезапустить приложение и проверить сохранение best score/settings.

### 4.7. Визуальный проход Sprint Review 02 (устройство/Game view)

- На старте S01 различить 6 типов препятствий по силуэту, символу и цвету (не только по цвету): LowHurdle, FullBlocker, OverheadBeam, OscillatingBarrier, Reality-barrier, Echo-barrier.
- Убедиться, что телеграф (пульсация шевронов/лучей, сигнальные огни) заметен заранее и не сливается с фоном; фоновые башни не перекрывают линию движения.
- Выполнить SHIFT на S02: видны кольца, занавесь, вспышка и искры, послесвечение гаснет, эффекты полностью исчезают после завершения; при Perfect Shift кольца усилены.
- Проверить смену палитры Явь→Эхо: холодный графит/бирюза/янтарь → фиолет/лиловый/циан/золото; отличия не только по оттенку.
- Активировать Echo Trail: лента светится, пульсирует, мигает перед исчезновением, искры не просаживают FPS; после таймаута/паузы/рестарта визуал и коллайдеры выключены.
- Оценить читаемость персонажа (графитовый костюм, янтарный акцент, светящийся визор/модуль) на тёмном фоне.
- Проверить отсутствие выгорания ярких поверхностей в белый и избыточного bloom; при необходимости — подстроить `ArtConfig`/постобработку.

## 5. Тесты трассы / невозможные комбинации

До включения случайной генерации:
- прогнать не менее 100 различных последовательностей сегментов или 1000 seeds (если генератор готов);
- проверить наличие минимум одного достижимого маршрута;
- проверить, что переключение слоя не ведёт в обязательную коллизию;
- проверить отсутствие обязательных действий без достаточного времени реакции;
- проверять варианты без gyro.

## 6. Производительность

Измерить на реальном Android-устройстве:
- средний FPS и просадки на Echo Trail;
- время загрузки первой сцены;
- память после 5 последовательных забегов;
- рост количества GameObjects/коллайдеров;
- GC allocations в обычном забеге;
- нагрев и расход батареи на короткой сессии.

Целевые ориентиры — 60 FPS на выбранном среднем устройстве и возможность 30 FPS profile для более слабых моделей. Не заявлять достижение до реального измерения.

## 7. Отчёт тестирования

Каждый отчёт должен содержать:
- дату;
- commit/hash (если есть);
- Unity editor version;
- устройство и Android version;
- build configuration;
- тестовые сценарии и PASS/FAIL/NOT RUN;
- известные дефекты;
- видео/скриншоты при наличии.

## 8. Фактические прогоны MVP (2026-12-23; Sprint Review 01 — 2026-12-25)

Окружение: Windows, PowerShell, Git-репозиторий (ветка `sprint-review-01`, ответвлена от `main` `d0671c0`). Unity Editor `6000.7.1f1 (d6f3d73be958)`, URP `17.7.0`, Android SDK build-tools `36.0.0` из `PlaybackEngines/AndroidPlayer`.

### 8.1. Сводка (Sprint Review 01, 2026-12-25)

| Проверка | Команда / артефакт | Результат |
|---|---|---|
| Импорт/компиляция | `Unity.exe -batchmode -projectPath <repo> -quit -logFile <log>` | PASS (без ошибок компиляции) |
| EditMode tests | `-batchmode -projectPath <repo> -runTests -testPlatform EditMode -testResults <xml> -logFile <log>` | PASS — 53/53, 0 failed, 0 skipped (2026-12-24: 36/36) |
| PlayMode tests | `-batchmode -projectPath <repo> -runTests -testPlatform PlayMode -testResults <xml> -logFile <log>` | PASS — 37/37, 0 failed, 0 skipped (2026-12-24: 25/25) |
| Android APK build | `-batchmode -quit -buildTarget Android -executeMethod ShiftRun.EditorTools.BuilderBuild.BuildAndroidApk` | PASS; `Builds/ShiftRun-Prototype.apk` — 28 358 666 байт (2026-12-25 23:33), SHA-256 `F2B8B2B285780F7C4AAD6804D6F99B8396361A45F220CA337DD16C26A268939A` |
| APK metadata / подпись | `aapt2 dump badging`, `apksigner verify --verbose --print-certs` | `package='com.shiftrun.prototype'`, versionName `0.1.0` (code 1), minSdk `26`, targetSdk `36`, `native-code='arm64-v8a'`, portrait feature, подпись `Android Debug` (APK Signature Scheme v2) — проверено 2026-12-24 для предыдущей сборки, конфигурация сборки не менялась |
| Smoke на Android-устройстве | Samsung `SM-S901N` (Android 16/API 36), предыдущая сборка APK, 2026-12-24 | ЧАСТИЧНО PASS — холодный старт, portrait/меню, настройки и их сохранение после перезапуска, Retry, сохранение рекорда; повторный запуск — смерть на `LowHurdle` ~27 м; новая сборка Sprint Review 01 на устройстве не проверялась (ADB-устройство в финале недоступно) |
| Ручной полный забег / реальный гироскоп / сворачивание | `TEST_PLAN.md` §4.1–4.6 | NOT RUN (см. §8.4) |

Примечание по APK: Unity по умолчанию добавил разрешения `android.permission.INTERNET` (стандартное поведение плеера) и `android.permission.VIBRATE` (используется `Haptics`). Рекламных, аналитических и сетевых SDK/кода в проекте нет; вопрос удаления `INTERNET` перед релизом открыт. APK подписан debug-ключом, для публикации потребуется собственная подпись вне репозитория. Предыдущие сборки: 2026-12-23 — 28 355 166 байт, SHA-256 `CD9AB6DC7B35F030CFC88839B288A1F05365BDCEF4FCAF5AA4790F78C9A6B203`.

### 8.2. Соответствие PlayMode-тестам (§3)

| Пункт §3 | Тест(ы) | Результат |
|---|---|---|
| 1–2. Движение в Running / остановка в Paused | `RunnerPlayModeTests.Running_MovesRunnerForwardAutomatically`, `Paused_StopsRunnerAndResumeContinues` | PASS |
| 3. Смена полосы и клэмп | `RunnerPlayModeTests.LaneChange_ReachesTargetLaneAndClampsAtTrackEdges` | PASS |
| 4. Прыжок и приземление | `RunnerPlayModeTests.Jump_ReturnsToRunningAfterLanding` | PASS |
| 5. Подкат и восстановление капсулы | `RunnerPlayModeTests.Slide_ShrinksCapsuleAndRestoresAfterDuration` | PASS |
| 6. Столкновение → GameOver один раз | `RunnerPlayModeTests.Collision_WithLethalObstacle_EndsRunExactlyOnce`, `Collision_WithNonLethalObstacle_DoesNotEndRun`, `FallBelowDeathHeight_EndsRunAsFell` | PASS |
| 7. Restart очищает состояние | `SceneFlowPlayModeTests.GameplayScene_RunnerKilled_ShowsResults_AndRestartReloadsFreshRun` | PASS |
| 8. Reality/Echo меняет коллайдеры | `DimensionPlayModeTests.Shift_TogglesDimensionCollidersAndEnforcesCooldown` | PASS |
| 9. Небезопасный/запрещённый SHIFT отклоняется | `DimensionPlayModeTests.Shift_UnsafeTargetOverlappingRunner_IsRejectedWithoutSideEffects`, `Shift_RespectsSegmentAllowShiftAndAllowedDimensions`, `PerfectShiftGate_GrantsPerfectOutcomeShorterCooldownAndBonusEvent` | PASS |
| 10–11. Echo Trail: включение, таймер, пауза, смерть, рестарт | `EchoTrailPlayModeTests` (4 теста), `SceneFlowPlayModeTests` (проверка неактивных anchor после Restart) | PASS |
| 12. Collectible нельзя собрать повторно | `CollectibleAndScorePlayModeTests.Collectible_GrantsOnce_AndCannotBeCollectedAgainAfterReactivation` | PASS |
| Дополнительно: сохранение рекордов | `CollectibleAndScorePlayModeTests.RunEnd_PersistsBestScoreAndDistance_WhenNewRecord`, `RunEnd_DoesNotOverwriteHigherStoredBest` | PASS |
| Дополнительно: rail-grind, Balance + touch fallback, падение с балки | `ParkourAndBalancePlayModeTests` (3 теста) | PASS |
| Смоук реальных сцен | `SceneFlowPlayModeTests.BootstrapScene_LoadsMainMenu_AndStartButtonLaunchesGameplay`, `GameplayScene_BootsWithAuthoredTrackHudAndPauseOverlay` | PASS |
| Sprint Review 01: камера (portrait, плавность, паркур) | `FollowCameraPlayModeTests` (композиция и видимость бегуна/трассы/полос, прыжок/смена полосы без рывков и выхода из кадра, плавный подъём на высоту рельса) | PASS |
| Sprint Review 01: гироскоп/наклон (AttitudeSensor, Accelerometer fallback, нейтраль, пауза, OnDisable, touch fallback) | `GyroBalancePlayModeTests`, `TiltBalanceMathTests`, `ConfigValidationTests` | PASS |
| Sprint Review 01: полный маршрут S01–S07 | `FullRunPlayModeTests` (порядок/длины/теги сегментов, координаты ключевых объектов, SHIFT-ворота и барьеры S02/S07, финальный Echo Trail, финиш `FinishLine` → `Completed`, Retry) | PASS |

EditMode-покрытие (53/53 PASS): валидация конфигов (`RunnerConfig`, `InputConfig` вместе с `gyroDeadZoneDegrees`/`gyroFullScaleDegrees`/`gyroSensitivityScale`, `DimensionConfig`, `EchoTrailConfig`, `ScoreConfig`), `ScoreLedger` (множитель, комбо, рекорд), `SettingsService` (сохранение/загрузка/сброс), `SwipeGestureDetector` (порог, длительность, одно действие на жест), `QualityService.ResolveAutoTier` (десктоп/редактор → High; Android по ядрам/ОЗУ → Low/Medium/High), `TiltBalanceMath` (roll из AttitudeSensor/Accelerometer, dead zone/full scale/sensitivity/invert, нормализация, некорректные входы).

### 8.3. Sprint Review 01: что исправлено и как проверено (2026-12-25)

- **Наклон для гироскопа/баланса.** `TiltBalanceMath` в `ShiftRun.Input`: относительный roll из `AttitudeSensor` (`Inverse(neutral) * current`, проекция правой оси, `-Atan2(right.y, right.x)`) и fallback по `Accelerometer` (`Atan2(g.x, -g.y)`); `NormalizeTilt` с dead zone/full scale/sensitivity/invert. Положительный `BalanceInput` = верх устройства вправо. `InputConfig`: `gyroDeadZoneDegrees = 4`, `gyroFullScaleDegrees = 30`, `gyroSensitivityScale = 1`, инверсия сохранена. `InputManager`: датчик включается только по `RequestGyro(true)` при разрешённой настройке, выключается на `RequestGyro(false)`/паузе/потере фокуса/`OnDisable`; нейтраль калибруется по первому свежему валидному отсчёту (`wasUpdatedThisFrame`) и перекалибруется при возобновлении; touch fallback имеет приоритет над датчиком. Проверено: `TiltBalanceMathTests`, `ConfigValidationTests`, `GyroBalancePlayModeTests` (нейтраль, наклон ±, смещённая нейтраль, accelerometer fallback, отсутствие датчика/touch, пауза/возобновление, OnDisable).
- **Камера.** `FollowCamera`: горизонтальное/продольное сглаживание `smoothTime = 0.12`, отдельное вертикальное `verticalSmoothTime = 0.38`, `snapOnStart = true`; параметры записаны в `NeonDistrict_Prototype.unity` и `BuilderScenes`. Проверено: `FollowCameraPlayModeTests` (композиция portrait, видимость бегуна/трассы/полос, отсутствие рывков в прыжке/смене полосы, плавный подъём на высоту паркур-рельса). Визуальный проход в Game view — NOT RUN.
- **Полный маршрут S01–S07.** `FullRunPlayModeTests` на реальной сцене `NeonDistrict_Prototype`: 7 сегментов общей длиной 1000 м (`S01_Rooftop` 150, `S02_FirstShift` 160, `S03_ParkourRail` 140, `S04_BalanceBeam` 90, `S05_EchoBridge` 150, `S06_Hunter` 140, `S07_TheBreach` 170), теги/границы, координаты гейтов, барьеров, рельса, балки, anchor'ов Echo Trail, kill-зон и `FinishLine` (z = 993); прохождение SHIFT-ворот и барьеров S02/S07 и активация финального Echo Trail; пересечение финиша завершает забег как `Completed` без смерти, Retry перезагружает чистый маршрут. Непрерывный ручной забег игроком — NOT RUN.
- **Сборка.** `BuilderBuild.BuildAndroidApk` — PASS, `Builds/ShiftRun-Prototype.apk` 28 358 666 байт, SHA-256 `F2B8B2B2…A268939A`; установка/проверка этой сборки на устройстве — NOT RUN.
- **Smoke на устройстве (2026-12-24, предыдущая сборка APK).** Samsung `SM-S901N`, Android 16/API 36, ADB `192.168.0.11:38209`, артефакты в `C:\Users\Public\smoke\`: холодный старт, portrait/меню, настройки и сохранение после перезапуска (после проверки возвращены `gyro=1.00`, `vibration=on`, `invert=off`), Retry и сохранение рекорда — PASS. При повторном запуске без ручного управления бегун погиб на `LowHurdle` ~27 м. Полный маршрут, свайпы/SHIFT/Echo Trail, реальный гироскоп, touch-fallback на Balance, сворачивание/возврат и новая сборка Sprint Review 01 на устройстве — NOT RUN.

### 8.4. Что НЕ проверено

- **§4.1–4.6 (ручные сценарии на Android):** частично выполнен smoke предыдущей сборки (см. §8.3); NOT RUN для новой сборки: реальный portrait/safe area на cutout-экране, тактильность свайпов, чтение/запись `PlayerPrefs` после перезапуска приложения в новой сборке, реальный гироскоп и его поведение после сворачивания/возврата, отображение UI/шрифтов на реальном экране.
- **§5 (генерация):** NOT RUN — процедурная генерация в MVP не реализована; используется авторская последовательность из 7 сегментов, валидируемая `SegmentDefinition.Validate`/`TrackSequence.Validate`. Координаты и функциональные переходы S01–S07 покрыты `FullRunPlayModeTests`; непрерывное ручное прохождение игроком — NOT RUN.
- **§6 (производительность):** замеры FPS, памяти, GC и нагрева на устройстве — NOT RUN. Профили качества Low/Medium/High реализованы (`QualityService`, проверено EditMode-тестами и применением при старте в PlayMode), object pooling не реализован; временные коллайдеры Echo Trail гарантированно отключаются (подтверждено PlayMode-тестами).
- Визуальная оценка камеры, Echo Trail VFX, читаемости препятствий и safe area в Game view — NOT RUN (требуется интерактивный редактор/устройство).

### 8.5. Sprint Review 02: визуальная переработка Neon District (2026-12-26)

Окружение: Windows, ветка `sprint-review-02` (ответвлена от `origin/sprint-review-01` `1702182`), Unity Editor `6000.7.1f1`, URP `17.7.0`, захват кадров — GPU Direct3D12 (RTX 3080), `-batchmode` без `-nographics`.

| Проверка | Команда / артефакт | Результат |
|---|---|---|
| Компиляция и пересборка контента | `Unity.exe -batchmode -nographics -projectPath <repo> -executeMethod ShiftRun.EditorTools.ProjectBuilder.BuildAll -quit -logFile Logs/buildall.log` | PASS, exit 0, `[ProjectBuilder] BuildAll finished successfully.` |
| EditMode tests | `-batchmode -nographics -runTests -testPlatform EditMode -testResults Logs/editmode_final.xml` | PASS — 58/58, 0 failed, 0 skipped (включая 5 новых `ArtConfigTests`) |
| PlayMode tests | `-batchmode -nographics -runTests -testPlatform PlayMode -testResults Logs/playmode_final.xml` | PASS — 37/37, 0 failed, 0 skipped |
| Look-dev: ArtPreview | `-batchmode -executeMethod ShiftRun.EditorTools.ArtCapture.CaptureArtPreview` | PASS — `Logs/art_capture/01_art_preview.png` (1920×1080, читаемые подписи 01–06, 6 препятствий, палитры Яви/Эха) |
| Look-dev: MainMenu | `-executeMethod ShiftRun.EditorTools.ArtCapture.CaptureMainMenuDiorama` | PASS — `Logs/art_capture/02_main_menu.png` (1080×1920, диорама + реальный UI) |
| Look-dev: реальный геймплей в Play Mode | `-executeMethod ShiftRun.EditorTools.ArtCapture.CaptureGameplayPlayMode` | PASS — `03_gameplay_reality.png`, `04_shift_gate_approach.png`, `05_shift_transition.png`, `06_shift_afterglow.png`, `07_gameplay_echo.png` (1080×1920); `TryShift()` на гейте S02 → `Perfect`, `Reality → Echo` |
| Android APK build | `-batchmode -nographics -quit -buildTarget Android -executeMethod ShiftRun.EditorTools.BuilderBuild.BuildAndroidApk -logFile Logs/build_apk.log` | PASS, exit 0, 122.8 s, 3 сцены; `Builds/ShiftRun-Prototype.apk` — 29 518 517 байт, SHA-256 `B979A5A53D77DBDE8025021E809E519F36206902A2D4C3DA7C3C1819E93ABA6D` |
| APK metadata / подпись | `aapt2 dump badging`, `apksigner verify --verbose --print-certs` (OpenJDK из Unity AndroidPlayer) | `package='com.shiftrun.prototype'`, versionCode `1`, versionName `0.1.0`, compileSdk/targetSdk `36`, `native-code='arm64-v8a'`; подпись `Android Debug`, APK Signature Scheme v2 — `Verifies` (2026-12-26, новая сборка) |
| Материалы | статическая проверка `Assets/_Project/Art/Materials/*.mat` | 51 материал, 33 эмиссивных, у всех эмиссивных присутствует ключевое слово `_EMISSION` |
| Smoke на Android-устройстве | `TEST_PLAN.md` §4.1–4.7 | NOT RUN — ADB-устройство в окружении отсутствует; предыдущий частичный smoke относится к сборке 2026-12-24 |
| Замеры FPS/памяти/GC, видео | `TEST_PLAN.md` §6 | NOT RUN |

Что сделано в Sprint Review 02 (подробно — `ART_GUIDE.md`):
- `ArtConfig` (SO) — централизованные палитры Яви/Эха, опасностей, collectibles, персонажа, окна телеграфа, параметры SHIFT-VFX, Echo Trail, бюджета частиц; 5 EditMode-тестов.
- Emission-фикс: `MaterialGlobalIlluminationFlags.RealtimeDirectEmission | RealtimeIndirectEmission` + `_EMISSION` + `_EmissionColor`, интенсивности 33 материалов сбалансированы; постобработка — ACES Tonemapping, Bloom 0.5/1.0/0.6, ColorAdjustments (postExposure 0.5, contrast 5, saturation 8); ambient/fog/background подняты и синхронизированы в `BuilderScenes`, `BuilderConfigs`, `DimensionConfig`.
- Детализированное процедурное окружение S01–S07, диорама MainMenu, сцена `ArtPreview.unity`; 6 типов препятствий с различимыми силуэтами/символами; `ObstacleTelegraph`; `ShiftTransitionController`; `RunnerShiftAccent`; `EchoTrailVisuals`; обновлённый `RunnerVisualController`/`Runner.prefab`; удалены legacy-материалы (`M_BuildingDark/Mid`, `M_NeonCyan/Magenta/Violet/White`, `M_TrackConcrete/Edge`).
- Editor-only `ArtCapture` (в player build не входит) и временная правка edit-mode захвата (двойной `camera.Render()` из-за нестабильного первого post-processed кадра после открытия сцены).

Ограничения и что НЕ проверено:
- Проверка на реальном Android-устройстве (включая §4.7), замеры производительности после утяжеления геометрии, непрерывное ручное прохождение — NOT RUN (нет ADB-устройства).
- Видео SHIFT-перехода не записывалось; предоставлены только PNG из реального рендера Unity.
- `ArtCapture` — служебная look-dev утилита; в релизную сборку не входит.

Статусы задач и следующий шаг — в `BACKLOG.md`; принятые решения — в `DECISIONS.md` (D-013…D-035).


## 9. Sprint Review 03 — visual readability checks (manual, required)

After running the Editor Builder to regenerate assets:

1. Open NeonDistrict_Prototype in Portrait Game View at 1080x1920 and 360x640.
2. Verify the runner is the strongest foreground silhouette; deck edges and three lanes remain visible.
3. Verify the metro train and Reality city occupy the LEFT side only and do not enter the gameplay collider corridor.
4. Verify Echo platforms, portals and citadel occupy the RIGHT side and are scenery-only (no unintended colliders).
5. Verify the rift seam remains outside the outer curb and does not appear to be a lethal wall.
6. Confirm six obstacle classes are recognizable by silhouette: jump hurdle, overhead slide beam, full lane blocker, mechanical sweep arm, dimension gate and open gap.
7. Check that warning telegraphs do not hide the obstacle or obscure collectibles.
8. Check Reality and Echo lighting on OLED and LCD displays; ensure windows and energy materials do not bloom into white.
9. Run S01-S07 and confirm no decorative object intercepts the runner.
10. Record FPS, memory and GC allocation on Low/Medium/High profiles.

Editor compilation or PlayMode tests alone do not prove visual acceptance. Attach actual Unity Game View / device screenshots to the sprint report.


## 10. Art Overhaul 01 — reference-driven visual acceptance

After checking out art-overhaul-01 and running SHIFT RUN > 1. Build Project Content:

1. Capture gameplay at 1080x1920 and inspect at 360x640.
2. Verify lifted midtones still read as night and cyan/amber emissives are not clipped.
3. Verify runner, lane boundaries, collectible trail and six obstacle silhouettes remain legible.
4. Verify metro cab/headlamps are visible LEFT and outside the collision corridor.
5. Verify facade windows add scale without becoming a distracting grid.
6. Verify Echo castle, floating islands and portals remain visible RIGHT.
7. Compare Low/Medium/High quality tiers.
8. Run EditMode/PlayMode tests and build Android ARM64 APK.
9. On device, record average/min FPS, memory, GC allocations and thermal behaviour over a 5-minute run.

Automated tests and static code checks do not replace GPU and Android visual acceptance.
