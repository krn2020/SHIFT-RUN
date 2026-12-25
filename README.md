# SHIFT RUN — Project Kit

Комплект документов для разработки первого играбельного прототипа SHIFT RUN на Unity под Android.

## С чего начать

1. Откройте этот комплект в корне репозитория или перенесите файлы в корень существующего Unity-проекта.
2. Прочитайте `AGENTS.md` — это основной контракт для coding-агента.
3. Прочитайте `TZ.md` и `DECISIONS.md` — что строим и какие решения уже зафиксированы.
4. Дайте агенту задачу из `BACKLOG.md` по порядку. Не просите реализовать всю игру одним запросом.
5. После каждой задачи агент должен обновлять `TASKS.md` (или `BACKLOG.md`), запускать доступные проверки и писать отчёт.

## Состав

| Файл | Назначение |
|---|---|
| `TZ.md` | Техническое задание и критерии приёмки MVP |
| `AGENTS.md` | Правила для автономного coding-агента |
| `AGENT.md` | Короткий алиас для систем, ожидающих имя в единственном числе |
| `ARCHITECTURE.md` | Архитектура Unity-проекта, компоненты и границы ответственности |
| `BACKLOG.md` | Очерёдность реализации, задачи и Definition of Done |
| `TEST_PLAN.md` | План тестирования и проверок качества |
| `ART_GUIDE.md` | Визуальное направление, UI, правила работы с ассетами |
| `DECISIONS.md` | Зафиксированные решения, допущения и открытые вопросы |
| `FIRST_AGENT_PROMPT.md` | Готовый первый запрос coding-агенту |
| `.gitignore` | Базовый ignore для Unity/Git |

## Статус проекта

На 2026-12-23 в репозитории находится **рабочий Unity-проект** с реализованным MVP-прототипом SHIFT RUN, а не только комплект документов:

- Unity `6000.7.1f1 (d6f3d73be958)`, URP `17.7.0`, Input System `6.7.0`, uGUI + TextMeshPro, Test Framework `1.9.0`; Android-модули (SDK/NDK/OpenJDK/IL2CPP) установлены в редактор.
- Три сцены: `Bootstrap` → `MainMenu` → `NeonDistrict_Prototype` (`Assets/_Project/Scenes`), зарегистрированы в Build Settings.
- Авторский Prototype Run на 7 сегментов (~1000 м): Rooftop, First Shift, ParkourRail, BalanceBeam, EchoBridge, Hunter, TheBreach.
- Реализованы: бег по 3 полосам, прыжок, подкат, столкновения/падение, SHIFT Явь↔Эхо с проверкой безопасности и cooldown, Perfect Shift, Echo Trail, rail-grind, Balance с гироскопом и touch fallback, Echo Shards, счёт/комбо/рекорды, сохранение настроек, MainMenu/HUD/Pause/Results/Settings, процедурные звук и музыка, профили качества Low/Medium/High (`QualityService`).
- 56 runtime-скриптов (включая `Input/TiltBalanceMath.cs`), 10 editor-скриптов (контент-билдер и сборка APK), 16 файлов тестов.
- Проверки Sprint Review 01 (2026-12-25): EditMode `53/53 PASS`, PlayMode `37/37 PASS`, Android APK build PASS — `Builds/ShiftRun-Prototype.apk` (28 358 666 байт, SHA-256 `F2B8B2B285780F7C4AAD6804D6F99B8396361A45F220CA337DD16C26A268939A`, ARM64, IL2CPP, portrait, `com.shiftrun.prototype`, debug-подпись). В Sprint Review 01 исправлен наклон для гироскопа/баланса (`AttitudeSensor` + `Accelerometer` fallback, калибровка нейтрали), добавлено вертикальное сглаживание камеры, проведён аудит маршрута S01–S07 и добавлены автотесты. Подробности — в `TEST_PLAN.md` §8.

**Не проверено на устройстве в сборке Sprint Review 01:** реальный гироскоп и сворачивание/возврат приложения, свайпы/SHIFT/Echo Trail, полный ручной забег, замеры FPS/памяти/GC, визуальная оценка в Game view. Частичный smoke предыдущей сборки на Samsung `SM-S901N` (2026-12-24): холодный старт, portrait/меню, настройки, Retry и рекорд — PASS. Поэтому Android-задачи (`SR-070`, `SR-071`) не отмечены как `DONE` — см. `BACKLOG.md`.

## Базовая версия Unity

Зафиксирована в `ProjectSettings/ProjectVersion.txt`: **Unity 6.7 LTS, `6000.7.1f1 (d6f3d73be958)`**. Не менять без отдельной задачи. Официальные сведения: https://unity.com/releases/unity-6

## Как открыть, проверить и пересобрать

1. Открыть папку проекта в Unity `6000.7.1f1` (Windows). При необходимости контент пересобирается из меню `SHIFT RUN` → `1. Build Project Content` или batchmode:
   ```powershell
   Unity.exe -batchmode -quit -projectPath <repo> -executeMethod ShiftRun.EditorTools.ProjectBuilder.BuildAll -logFile build-all.log
   ```
2. EditMode-тесты:
   ```powershell
   Unity.exe -batchmode -projectPath <repo> -runTests -testPlatform EditMode -testResults editmode.xml -logFile editmode.log
   ```
3. PlayMode-тесты:
   ```powershell
   Unity.exe -batchmode -projectPath <repo> -runTests -testPlatform PlayMode -testResults playmode.xml -logFile playmode.log
   ```
4. Сборка Android APK (ARM64, IL2CPP, portrait):
   ```powershell
   Unity.exe -batchmode -quit -projectPath <repo> -buildTarget Android -executeMethod ShiftRun.EditorTools.BuilderBuild.BuildAndroidApk -logFile apk.log
   ```
   Результат: `Builds/ShiftRun-Prototype.apk` (папка `Builds/` в `.gitignore`).
5. Управление в редакторе: A/D или ←/→ — полосы, W/↑/Space — прыжок, S/↓ — подкат, LeftShift или E — SHIFT, Esc — пауза. На устройстве: свайпы (влево/вправо/вверх/вниз), экранные кнопки SHIFT/Pause, `BalanceHoldButton` как сенсорный fallback на Balance-сегменте.

## Известные ограничения MVP

- Только один авторский Prototype Run; процедурной генерации, Endless Run и дополнительных режимов нет.
- Нет object pooling для collectibles/повторяемых объектов; профили качества Low/Medium/High реализованы (`QualityService`), но замеры производительности на устройстве не проводились.
- Echo Trail: emission/blink/SFX без частиц и VFX-ленты.
- Арт — placeholder-примитивы и собственные материалы; TMP-шрифт динамический (`LiberationSans SDF`), кириллица подгружается из системных шрифтов.
- APK подписан debug-ключом; Unity добавляет стандартное разрешение `android.permission.INTERNET` (сетевых SDK/кода нет) — убрать/пересмотреть перед релизом.
- Ручной тест на Android-устройстве и визуальная приёмка — NOT RUN (см. `TEST_PLAN.md` §8, `BACKLOG.md`).

## Как передать агенту дальше

Следующие итерации — из раздела «Следующие шаги» в `BACKLOG.md`: устройственный smoke-тест (`SR-071`), пулинг и производительность (`SR-072`), сквозное прохождение Prototype Run (`SR-052`), визуальный проход Echo Trail и камеры (`SR-032`, `SR-013`). Правила работы агента — в `AGENTS.md`.
