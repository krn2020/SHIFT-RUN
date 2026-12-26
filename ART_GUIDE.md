# SHIFT RUN — Art & Asset Guide

## 1. Утверждённое направление

**Стиль D: гибридный полуреализм → «Cinematic Fantasy Sci-Fi».** Реалистично читаемое окружение + фантастические технологии/магия + выразительные эффекты. Киберпанк, дикая природа и тёмное фэнтези должны существовать в одной художественной вселенной.

Важнее читаемость и силуэт, чем максимальная детализация. Первый мир — **NEON DISTRICT** — переработан в этом направлении в Sprint Review 02 (2026-12-26): палитры Яви/Эха, детализированное процедурное окружение, 6 читаемых и разнообразных по силуэту типов препятствий, телеграфы, зрелищный SHIFT-переход, визуальный Echo Trail и обновлённый персонаж. Внешние ассеты не использовались — только Unity primitives и собственные материалы URP/Lit, генерируемые Editor Builder'ом.

## 2. Цветовая логика измерений

Палитры централизованы в `ArtConfig` (ScriptableObject `Assets/_Project/Data/Art/ArtConfig.asset`, создаётся `ProjectBuilder.BuildAll`). Runtime-компоненты читают цвета из `ArtConfig` и пишут их только через `MaterialPropertyBlock` — общие материалы не изменяются.

| Роль | ЯВЬ (Reality) | ЭХО (Echo) |
|---|---|---|
| Глубокий фон / тени | `RealityDeep` `#18232D` | `EchoVoid` `#29233F` |
| Средний тон | `RealitySlate` `#35444F` | `EchoMauve` `#55466F` |
| Светлый тон / контур | `RealityStone` `#77858B` | `EchoLilac` `#81749E` |
| Акцент | `RealityTeal` `#4FAFC1` | `EchoCyan` `#62CDE6` |
| Тёплый акцент | `RealityAmber` `#D39B53` | `EchoGold` `#E6B96C` |

Общие семантические цвета (`ArtConfig`):
- опасность: `HazardOrange` `#F26A32`, `HazardAmber` `#F2B94B`, `HazardRed` `#D94B45`;
- collectibles: `CollectibleGold` `#FFD166`;
- персонаж: `PlayerSuit` `#22323E`, `PlayerFabric` `#D39B53`, `PlayerGlow` `#62CDE6`.

### ЯВЬ
- графит, сталь, мокрый бетон; холодный синий/бирюзовый как акценты;
- янтарный/оранжевый для опасности, интерактива и collectibles;
- физические изношенные поверхности, плотная городская застройка.

### ЭХО
- глубокий фиолетовый, пурпурный, лиловый;
- электрический голубой/циан для платформ, барьеров и переходов, золото — как тёплый контраст;
- светящиеся контуры, парящие/фрагментированные монолиты, разломы, шпили, частицы;
- геометрия парит, ломается и собирается из фрагментов.

Измерения различаются по **силуэту, материалам и объектам**, а не только по hue shift: в Эхо появляются парящие платформы, Эхо-разломы, обелиски и золотые акценты; в Яви — бетонные парапеты, рубки, антенны, окна тёплого/холодного света.

## 3. Первый мир: Neon District

Ключевые мотивы (реализованы в `BuilderTrack`/`BuilderPrefabs` для S01–S07):
- мокрые крыши и индустриальные поверхности: парапеты, вентиляционные блоки, трубы, антенны, сигнальные огни;
- эстакады, поезд, рельсы: паркур-рельс в S03, балка баланса в S04, предупреждающие шевроны у разломов;
- плотные небоскрёбы и вертикальность: ярусы корпусов, окна полосами (3–5 рядов), выступающие балконы/карнизы, шпили;
- рекламные панели без чужих логотипов: абстрактные полосы/ромбы;
- летающий транспорт как фон: дроны-патрули и световые трассы;
- цифровой разлом и парящие Эхо-платформы: S05 EchoBridge и S07 TheBreach — провалы с Эхо-разломом, якоря и временные маршруты, Эхо-святилище в финале.

Не перегружать линию движения фоновой графикой. На телефоне препятствия и collectibles должны читаться на расстоянии: игровые объекты контрастнее и ярче фона, фоновые башни приглушены, окна мелкие.

## 4. Главный персонаж

Runner01 — оригинальный городской курьер/исследователь:
- тёмный графитовый технический костюм (`PlayerSuit`), броневые накладки, тканевый янтарный акцент (`PlayerFabric`);
- светящийся визор и циановый SHIFT-модуль на спине (`PlayerGlow`), читаемый с игровой камеры;
- обувь с контактными акцентами, раздельные руки/ноги с анимацией бега, прыжка, подката;
- SHIFT-акцент (`RunnerShiftAccent`): кольцо/подсветка модуля и визора пульсируют и меняют цвет при смене измерения и в момент Perfect Shift;
- один контрастный тканевый акцент, не копировать чужие костюмы и силуэты.

## 5. Препятствия и телеграфы

6 типов препятствий, различимых по силуэту, цвету и символу (не только по цвету):
1. **LowHurdle** — низкая перекладина с шевронами «вверх», прыжок; янтарные полосы.
2. **FullBlocker** — высокий блок с ромбом/крестом и боковыми шевронами, смена полосы; красные акценты.
3. **OverheadBeam** — верхняя балка на опорах с шевронами «вниз», подкат; оранжевые акценты.
4. **OscillatingBarrier** — движущаяся вбок рамка с ромбом, тайминг; янтарный.
5. **Reality-only barrier** — бирюзовое энергополе с сеткой и ромбом, проходимо только в Яви.
6. **Echo-only barrier** — лилово-циановое энергополе с иной сеткой/ромбом, проходимо только в Эхо.

Телеграф (`ObstacleTelegraph` + `ArtConfig`): за 1.2–1.6 c до контакта (номинал `telegraphLeadTime = 1.4 c`, ограничивается расстоянием и скоростью бегуна) пульсирующие шевроны/лучи и сигнальные огни препятствия разгоняются (3.2 Гц) и меняют яркость от `telegraphIdleEmission` к `telegraphAlertEmission`; опасные блокеры используют красный сигнал, прыжковые/подкатные — янтарно-оранжевый. Дополнительно к цвету — направление шевронов и форма символа.

## 6. VFX

Все эффекты короткие, читаемые и управляются из `ArtConfig`; частицы экономные и масштабируются профилем качества (`lowParticleCount = 8`, `mediumParticleCount = 18`, `highParticleCount = 32`:

- **SHIFT-переход** (`ShiftTransitionController`): два расходящихся кольца (радиус 0.9 → 7.2 м, задержка второго 0.07 c), вертикальная «занавесь» высотой 3.8 м, вспышка света (интенсивность 5), искры; длительность вспышки 0.55 c, при Perfect Shift кольца усиливаются (`perfectShiftRingBoost = 1.3`). Послесвечение плавно гаснет, все объекты выключаются по завершении.
- **Акцент бегуна** (`RunnerShiftAccent`): циановое свечение модуля/визора в Яви и лилово-золотое в Эхо, импульс при SHIFT.
- **Echo Trail** (`EchoTrailVisuals`): светящаяся лента-ядро платформ, пульсация 2.2 Гц, яркость idle 1.4 / active 2.4 / warning 3.2, мигание-предупреждение 7 Гц перед исчезновением, искры `ParticleSystem` (6/с в норме, 14/с в предупреждении), звук `SfxId.TrailActivate`; при деактивации/паузе/смерти/рестарте визуал и коллайдеры гарантированно отключаются.
- **Зоны разлома**: предупреждающие шевроны у края, Эхо-разлом с парящими фрагментами.

Избегать постоянного яркого bloom, который скрывает препятствия.

## 7. Свет, emission и постобработка

- **Emission**: `BuilderMaterials.Lit()` включает `MaterialGlobalIlluminationFlags.RealtimeDirectEmission | RealtimeIndirectEmission`, ключевое слово `_EMISSION` и `_EmissionColor = RGB(emission) × intensity`. Без флагов GI Unity отбрасывает `_EMISSION` при импорте, и свечения нет — не удалять. Интенсивности сбалансированы под реальную работу emission: поверхности ~0.4–0.7, неон/окна ~1.0–1.6, ядра/шарды/визор ~1.3–2.0 (ShardCore 2.0). Не поднимать обратно — выгорает в белый.
- **Постобработка** (`NeonDistrictPostFx.asset`, один глобальный `Volume` для всех сцен): Tonemapping **ACES**, Bloom `intensity 0.5`, `threshold 1.0`, `scatter 0.6`, ColorAdjustments `postExposure 0.5`, `contrast 5`, `saturation 8`.
- **Фон/атмосфера** (сцены и `DimensionConfig`/`BuilderConfigs` синхронизированы):

| Сцена / тема | Ambient | Fog | Background | Fog density |
|---|---|---|---|---|
| Gameplay / Явь | `(0.32, 0.38, 0.44)` | `(0.12, 0.17, 0.22)` | `(0.085, 0.12, 0.16)` | 0.0105 |
| Эхо (тема) | `(0.31, 0.30, 0.44)` | `(0.17, 0.15, 0.29)` | `(0.12, 0.11, 0.20)` | — |
| MainMenu | `(0.31, 0.33, 0.43)` | `(0.105, 0.11, 0.18)` | `(0.07, 0.08, 0.135)` | 0.0115 |
| ArtPreview | `(0.36, 0.41, 0.46)` | `(0.10, 0.14, 0.18)` | `(0.075, 0.105, 0.14)` | 0.0055 |

## 8. UI

- чистая техно-панель;
- крупные показатели иконками;
- большой touch target у SHIFT;
- разные символы для Яви/Эхо, не полагаться только на цвет;
- минимум элементов во время активного движения;
- учитывать safe area и разные aspect ratios.

## 9. Look-dev сцена и захват кадров

- `Assets/_Project/Scenes/ArtPreview.unity` (в Build Settings **не входит**, создаётся `BuilderScenes.BuildArtPreviewScene`): подиум с 6 типами препятствий, два ряда (ближний — LowHurdle/FullBlocker/OverheadBeam; дальний — RealityBarrier/OscillatingBarrier/EchoBarrier), подписи 01–06 на русском с английским дублем, бегунок и приглушённый фон-город.
- `ShiftRun.EditorTools.ArtCapture` (editor-only, в player build не попадает) — реальный рендер кадров в `Logs/art_capture/`:
  - `CaptureArtPreview` → `01_art_preview.png` (1920×1080);
  - `CaptureMainMenuDiorama` → `02_main_menu.png` (1080×1920, диорама + реальный UI);
  - `CaptureGameplayPlayMode` → `03_gameplay_reality.png`, `04_shift_gate_approach.png`, `05_shift_transition.png`, `06_shift_afterglow.png`, `07_gameplay_echo.png` (1080×1920; Play Mode, реальный `DimensionController.TryShift()` на туториал-гейте S02).
- Запуск: `Unity.exe -batchmode -projectPath <repo> -executeMethod ShiftRun.EditorTools.ArtCapture.<Entry> -logFile <log>` **без** `-quit` и **без** `-nographics` (нужен GPU). В edit-mode захвате `camera.Render()` вызывается дважды: первый кадр после открытия сцены может содержать неинициализированные overrides томов постобработки.
- Скриншоты/видео для отчётности — только из реального рендера Unity (Game View/билд); не выдавать концепты за рендер.

## 10. Правила ассетов и лицензий

- В проекте используются только Unity primitives и собственные процедурные материалы (`Assets/_Project/Art/Materials`, 51 материал, из них 33 эмиссивных); внешние ассеты не скачивались.
- Для внешних ассетов сохранять источник, лицензию, дату получения и ограничения использования в `ASSET_CREDITS.md`.
- Не использовать ассеты из пиратских архивов, извлечённые игровые модели или чужие игровые файлы.
- Не использовать логотипы/названия чужих франшиз (Subway Surfers, Temple Run, Cyberpunk 2077, Far Cry, The Witcher, The Elder Scrolls и др.) как внутриигровой контент.
- Если генеративный AI используется для концепт-арта, он не заменяет проверку лицензий/прав на финальные коммерческие ассеты.
- Не добавлять большой ассет-пак в MVP, пока не проверена производительность и лицензия.


## 11. Sprint Review 03 — approved split-world composition (2026-12-26)

The new look target is the user's uploaded SHIFT RUN gameplay reference:

- **LEFT / Reality:** elevated metro rail, a readable train carriage, wet graphite-and-steel city, warm windows and sparse signs.
- **CENTER:** uninterrupted three-lane metallic runner deck. Medium-value steel panels, subtle transverse seams and restrained lane guides keep the route legible.
- **RIGHT / Echo:** floating stone shelves, a large gothic citadel, two luminous portals, a stepped cyan route, sparse crystal debris and a jagged dimensional seam.
- The backdrop is intentionally asymmetric. Do not mirror the Reality city on both sides of the track.
- The Echo landmark backdrop is scenery-only and stays visible as a parallel world. Actual dimension barriers, gameplay routes and Echo Trail colliders continue to use their existing dimension logic.
- Bloom and emission are restrained. Cyan is reserved for dimensional architecture and energy routes; amber/red are reserved for warnings and hazards; gold is reserved for collectibles and rare Echo details.
- The oscillating obstacle is a mechanical sweep arm with a visible pivot, arm and beacon, not a floating rectangular block.

### Visual hierarchy
1. Runner silhouette.
2. Next obstacle and the action needed to pass it.
3. Running surface, lane boundaries and gap edges.
4. Landmark scenery (train / citadel / portals).
5. Distant skyline and particles.

The design must remain readable at 360x640 equivalent resolution. The split-world effect is built through environment geometry and lighting, not a static vertical UI overlay.


## 12. Art Overhaul 01 — reference-driven visual pass

The approved target is the uploaded SHIFT RUN gameplay reference: a cinematic runner on a wet elevated metro deck, Reality city/train on the LEFT, a bright dimensional rift near the CENTER-RIGHT, and a gothic floating kingdom with a stepped cyan route on the RIGHT.

This branch is a focused vertical-slice art pass, not a claim that procedural primitives can equal a finished AAA render.

- Increased midtone separation and reduced fog density so track, player, train and hazards remain visible on OLED phones.
- Increased ambient/key fill without adding many real-time point lights.
- Rebalanced graphite/steel, cool glass, warm amber, Echo violet stone and cyan energy.
- Added a recognisable metro cab face, windshield and paired headlamps.
- Added a restrained set of large facade window bays and metal ribs to improve building scale without generating a dense expensive window grid.
- Preserved the central three-lane gameplay corridor, obstacle colliders, dimension masks, segment lengths and input logic.

### Production asset pass still required
The supplied reference uses authored high-detail 3D assets and a cinematic wide composition. To move beyond the procedural prototype, import original/licensed assets for:
1. Modular elevated metro track, railings, sleepers and train carriages.
2. Cyberpunk modular building facades, roof props, billboards and distant skyline.
3. Gothic castle modular kit, floating rock islands, bridges, portal ring and crystal formations.
4. A rigged runner character with run/jump/slide/rail animations.

Prefer mobile-ready assets (LOD0–LOD2, baked/trim-sheet materials, 1–2K textures, URP/Lit). Keep source/license/version in ASSET_CREDITS.md; do not commit ripped game assets or franchise logos. Replace scenery-only groups behind stable prefab interfaces; do not alter gameplay collider geometry while swapping art.

### Acceptance gates
- Run ProjectBuilder.BuildAll in Unity 6000.7.1f1.
- Capture CaptureGameplayPlayMode and CaptureArtPreview at 1080x1920 and inspect at 360x640.
- Confirm obstacle silhouettes and lane edges remain readable after the brighter grade.
- Run EditMode and PlayMode tests; build an ARM64 Android APK.
- Perform on-device OLED/LCD checks and record FPS/memory before accepting this art pass.
