# Crazy Pawns — план реализации

> Рабочий документ. Claude Code обновляет статусы по ходу работы.
> В начале каждой сессии — прочитать этот файл; в конце — обновить статусы и журнал.

**Стек:** Unity 2022.3.15f1, URP, Zenject (Extenject), UniRx, линейная алгебра.
**Статусы:** `[ ]` не начато · `[~]` в работе · `[x]` готово · `[!]` заблокировано/вопрос

---

## 0. Подготовка
- [x] Зависимости установлены и собираются: UniRx, Extenject (в `Assets/Plugins`, сборки `UniRx`/`Zenject`; добавлены в references `Template.asmdef`)
- [x] Архитектура согласована (план одобрен пользователем)
- [x] Структура папок и asmdef под скрипты решения (папки `Config/`, `Installers/`; references в `Template.asmdef`)

## 1. Каркас DI (Zenject)
- [x] `SceneContext` на сцене `PawnField` (+ объект `GameInstaller`, привязан в `_monoInstallers`)
- [x] `MonoInstaller` (`CrazyPawnInstaller`): бинд `CrazyPawnSettings` (+ `CrazyPawnExtraSettings`, камера сцены, префаб)
- [x] Фабрика фигур (`PawnFactory : PlaceholderFactory<Pawn>`, `FromComponentInNewPrefab`)
- [x] Сервисы как биндинги: спавнер, реестр, ввод (`InputService`), доска (`BoardModel`), драг (`PawnDragSystem`), соединения (`ConnectionService`)

## 2. Спавн фигур  *(обязательно)*
- [x] Спавн `InitialPawnCount` фигур
- [x] Равномерно по диску радиуса `InitialZoneRadius`: `r = R * sqrt(Random.value)` (`GeometryUtils.RandomPointInDisk`)
- [x] Плоскость Y=0, пересечения допустимы

## 3. Перемещение и удаление  *(обязательно)*
- [x] Драг ЛКМ за ТЕЛО (raycast по телу)
- [x] Перемещение в Y=0 через `Plane(Vector3.up,0).Raycast` (`InputService` + `GeometryUtils`)
- [x] Центр за пределами доски → перекраска всей фигуры в `DeleteMaterial` (`IBoard.Contains`)
- [x] Возврат на доску → перекраска снимается
- [x] Отпускание за доской → удаление фигуры и её связей

## 4. Система соединений  *(обязательно — ядро сложности)*
- [x] Линия: unlit, белая (1,1,1), непрозрачная, ширина 0.07, центр-коннектор → центр-коннектор
- [x] Запрет связи внутри одной фигуры; один коннектор → несколько связей; дедуп пары
- [x] Линии подстраиваются под движение фигур (`LateUpdate` в `ConnectionView`)
- [x] Стейт-машина (UniRx): idle → выбран 1-й коннектор → завершение
- [x] Способ A: последовательные клики ЛКМ
- [x] Способ B: драг с коннектора на коннектор (клик/драг — по порогу `DragThresholdPixels`)
- [x] Подсветка доступных коннекторов в `ActiveConnectorMaterial` на время процесса (без уже соединённых)
- [x] Завершение (повторный клик куда угодно / конец драга) снимает подсветку
- [x] Соединение НЕ блокирует перемещение; перемещение НЕ прерывает процесс соединения

## 5. Доска  *(опционально)*
- [x] Квадрат вдоль X/Z, центр 0, клетка 1.5×1.5, `CheckerboardSize` клеток (`BoardBuilder`, quad на Y=0)
- [x] Шахматная раскраска (`BlackCellColor` / `WhiteCellColor`) — процедурная `Texture2D`, `FilterMode.Point`
- [x] Границы доски используются логикой п.3 (размер quad = `IBoard.HalfExtent*2`, общий с `BoardModel`)

## 6. Камера  *(опционально)*
- [x] Драг ЛКМ по пустому месту — пан в Y=0 («тащим мир», 1:1)
- [x] Скролл — зум «на курсор» (вдоль вектора камера → точка под курсором), кламп высоты
- [x] Настройки на компоненте на камере (`CameraController`: `_zoomSpeed`, `_minHeight`, `_maxHeight`)

## 6b. ПКМ-действия  *(доп.)*
- [x] ПКМ по пустому месту доски — спавн фигуры в точке курсора (`RightClickSystem`)
- [x] ПКМ по коннектору — снять ВСЕ его связи
- [x] ПКМ-нажатие в `IInputService.RightPointerDown`; спавн вынесен в `IPawnSpawner.Spawn`

## 7. Финал
- [x] Чистка: разбивка ответственности, без god-объектов, без магических чисел
- [ ] Проверка всех критериев приёмки в Play mode (вручную пользователем)
- [x] README с инструкцией запуска (без упоминания ИИ-ассистента) — `SOLUTION.md`
- [ ] Финальный коммит + пуш

---

## Журнал сессий
> Каждую сессию — короткая запись: что сделано, что дальше, открытые вопросы.

- **Сессия 1.** Согласована архитектура (план в `effervescent-skipping-fox.md`).
  Этап 1 (каркас DI) выполнен: ссылки `Zenject`/`UniRx` в `Template.asmdef`;
  `CrazyPawnExtraSettings` (SO + asset `Templates/CrazyPawnExtraSettings.asset`);
  `GameInstaller` биндит оба SO и камеру; на сцене `PawnField` создан `SceneContext`
  с привязанным `GameInstaller`. Проверка: компиляция без ошибок, вход в Play чистый,
  контейнер собирается. *Дальше:* Этап 2 — фигура (`Pawn`/`Connector`) + спавн.
  *Открытых вопросов нет.*
- **Сессия 2 (Этап 2 — фигура и спавн).** `GeometryUtils.RandomPointInDisk`; компоненты
  `Pawn`/`Connector` (сериализованные ссылки, без `GetComponent`); `IPawnRegistry`/
  `PawnRegistry` (резолв по `GameObject`, не по `Collider`); `PawnFactory`; `PawnSpawner`
  (`IInitializable`). Инсталлер: биндинг фабрики (`FromComponentInNewPrefab`) + реестра +
  спавнера. Создан **вариант** префаба `PawnVariant.prefab` (через `PrefabUtility
  .SaveAsPrefabAsset` на связанном инстансе) с навешенными компонентами и привязками.
  Проверка: на старте 7 фигур, Console чист, контейнер собран. Правки пользователя:
  `_`-префикс полей, камера через сериализованную ссылку + `BindInstance`, `public` у
  членов интерфейсов. *Дальше:* Этап 3 — ввод (UniRx) + перемещение + удаление.
- **Сессия 3 (Этап 3 — ввод, перемещение, удаление).** Ввод на UniRx: `IInputService`/
  `InputService` (потоки `PointerDown/Up/Drag/Scroll` через `Observable.EveryUpdate().Share()`,
  один raycast на событие, резолв тела/коннектора через реестр по `GameObject`, проекция
  на Y=0 через `Plane.Raycast`). Границы: `IBoard`/`BoardModel` (полупролёт =
  `CheckerboardSize * CellSize / 2`; `CellSize` 1.5 вынесен в `CrazyPawnExtraSettings`).
  `PawnDragSystem`: драг тела (`PointerDrag.TakeUntil(PointerUp)`), перекраска за границей,
  удаление при отпускании за границей. Геометрия: `TryProjectToGround`, `PointInSquare`.
  Правки стиля пользователя: `var` для локальных, порядок членов (поля→свойства→
  конструкторы→методы), `BindInterfacesTo<BoardModel>`. Проверка: компиляция чистая, Play
  без ошибок, 7 фигур, драг/перекраска/удаление подтверждены вручную. *Дальше:* Этап 4 —
  соединения коннекторов (стейт-машина клик/драг, `LineRenderer`).
- **Сессия 4 (Этап 4 — соединения).** `IConnectionService`/`ConnectionService`: одна стейт-машина
  на UniRx (`Idle`→`Armed`), оба способа (клики ЛКМ и драг коннектор→коннектор) сведены через
  различение клик/драг по смещению курсора (`DragThresholdPixels`), финализация на `PointerUp`.
  Подсветка доступных коннекторов в `ActiveConnectorMaterial` (через новый
  `IPawnRegistry.ConnectorsExcept`), внутри своей фигуры и уже соединённые — не подсвечиваются;
  дедуп пары. `Connection` + `ConnectionView` (`LineRenderer`, unlit белый, ширина 0.07,
  обновление в `LateUpdate`); материал `ConnectionLineMaterial` (URP/Unlit) в
  `CrazyPawnExtraSettings`. Создание view через `ConnectionViewFactory`
  (`FromNewComponentOnNewGameObject`, группа `Connections`). При удалении фигуры
  `PawnDragSystem` зовёт `RemovePawnConnections` (снятие связей + сброс процесса, если удалена
  исходная фигура). Конфликт двух систем за материал коннектора решён слоями в `Connector`
  (delete → connection → базовый): drag-перекраска больше не затирает активную подсветку.
  Правки стиля пользователя: реализация по имени интерфейса (`ConnectionService`, не
  `...System`), фабрика отдельным top-level классом (`ConnectionViewFactory`) — см.
  [[naming-service-impl-and-factories]]. Проверка: компиляция чистая, Play без ошибок, фабрика
  и `ConnectorsExcept` проверены через `execute_code`, соединения/подсветка/удаление
  подтверждены вручную. *Дальше:* Этап 5 — визуал доски.
- **Сессия 5 (Этап 5 — визуал доски).** `BoardBuilder : IInitializable` строит доску процедурно
  на старте: один quad на Y=0 (сторона = `IBoard.HalfExtent*2`, единый источник размера с
  `BoardModel`), двусторонний (`_Cull=Off`); процедурная `Texture2D CheckerboardSize×CheckerboardSize`,
  `FilterMode.Point`, без мипов, шахматка `((x+y)&1)` цветами `WhiteCellColor`/`BlackCellColor`;
  материал — инстанс из `CrazyPawnExtraSettings.BoardMaterial` (URP/Unlit, белый) с процедурной
  текстурой. Создан `BoardMaterial.mat` и проставлен в `CrazyPawnExtraSettings` через Unity-API
  (`manage_scriptable_object`, без бага реимпорта из этапа 4); ассет пере-сериализован Unity в
  каноничный вид (underscore-ключи). Биндинг `BindInterfacesAndSelfTo<BoardBuilder>().AsSingle()`.
  Правка пользователя: имя без суффикса `View` (это сервис-конструктор, не MonoBehaviour) →
  `BoardBuilder`. Проверка: компиляция чистая, доска подтверждена вручную. *Дальше:* Этап 6 —
  камера (пан по пустому + зум на курсор).
- **Сессия 6 (Этап 6 — камера).** `CameraController` — MonoBehaviour на камере сцены, инжектится
  `IInputService` (авто-инъекция `SceneContext`). Пан «тащим мир» 1:1: `PointerDown(HitKind.None)`
  → `PointerDrag.TakeUntil(PointerUp)`, камера двигается на `grab − current` в Y=0 (без множителя
  скорости, чтобы схваченная точка держалась под курсором); пан переживает проход курсора над
  фигурами. Зум «на курсор»: `Scroll` → шаг вдоль вектора камера→`Sample().GroundPoint`, высота
  зажата в `[_minHeight, _maxHeight]`. Бесконфликтность — арбитражем по типу попадания (тело/
  коннектор/пусто), без блокировок. Компонент навешен на камеру через Unity-API
  (`_zoomSpeed=3`, `_minHeight=5`, `_maxHeight=45`); дрейф позиции камеры в сцене откатан до
  закоммиченной, в сцену вошло только добавление компонента. Проверка: компиляция чистая, пан/
  зум/бесконфликтность подтверждены вручную. *Дальше:* Этап 7 — README, финальная чистка и пуш.
- **Сессия 7 (доп. — ПКМ-действия).** Добавлен поток ПКМ `IInputService.RightPointerDown`
  (`GetMouseButtonDown(1)` → `Sample()`). Спавн вынесен из `PawnSpawner` в `IPawnSpawner.Spawn(position)`
  (create+register, y=0), initial-спавн зовёт его же. `IConnectionService.RemoveConnectorConnections`
  + `Connection.Involves(Connector)`. Координатор `RightClickSystem` (`IInitializable`): ПКМ по
  коннектору → срезать все его связи; ПКМ по пустому месту в пределах доски → спавн фигуры (по телу —
  no-op, чтобы не плодить наложение по клику на фигуру). Биндинг
  `BindInterfacesAndSelfTo<RightClickSystem>`. Проверка: компиляция чистая. *Дальше:* Этап 7 —
  README, финальная чистка и пуш.
- **Сессия 8 (Этап 7 — финал).** Финальная чистка: пройдены все 25 скриптов решения
  (`Assets/Templates/Scripts/**`, кроме исходного `CrazyPawnSettings` и двух заглушек
  художников). Разбивка ответственности — без god-объектов; параметры геймплея — только из
  `CrazyPawnSettings`/`CrazyPawnExtraSettings`/сериализованных полей `CameraController`, в коде
  лишь доменные константы (Y=0, `π·2`, `0.5`, `&1`) и конфигурация `LineRenderer`; комментариев
  нет; порядок членов (поля→свойства→конструкторы→методы) и `var` соблюдены; именование
  реализаций по интерфейсу без `I`, фабрики — отдельными top-level. Обоснованных правок кода не
  потребовалось. README: на регистронезависимой ФС `Readme.md` (спецификация) и `README.md` —
  один файл, поэтому инструкция вынесена в отдельный `SOLUTION.md` (версия Unity, запуск,
  управление ЛКМ/ПКМ/камера, расположение настроек, стек Zenject+UniRx). Спецификация `Readme.md`
  не тронута. *Дальше:* приёмка в Play mode пользователем; пуш — по отдельному «ок».

## Открытые вопросы / решения
- **Инъекция по интерфейсам — соразмерно:** потребляемые сервисы (`IInputService`,
  `IPawnRegistry`, `IConnectionService`, `IBoard`) — по интерфейсу; lifecycle-объекты
  (спавнер, драг, доска-вью) — через `BindInterfacesAndSelfTo` без доменного интерфейса.
- **Без `GetComponent`:** ссылки сериализуются в инспекторе варианта префаба; резолв
  «коллайдер→объект» через словарь в `IPawnRegistry`; материалы кешируются в `Awake`.
- **Резолв raycast по `GameObject`, а не по `Collider`:** `Connector` не хранит ссылку на
  коллайдер; реестр ключует словари по `gameObject` (коллайдер и логический компонент на
  одном GO, `hit.collider.gameObject == connector.gameObject`). Заодно убрало проблемную
  привязку и одно сериализованное поле.
- **Решение (этап 1):** в сцене висел лишний `ProjectContext` (Zenject), ломавший сборку
  контейнера (`Tried to create multiple instances of ProjectContext`). Удалён; рантайм
  создаёт `ProjectContext` сам. В обычной сцене держать его не нужно.
