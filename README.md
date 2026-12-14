# UIDynamicEffect

> **关于本仓库**
> 本仓库是 `UIDynamicEffect` 的公开版本，由私有开发仓库导出，仅包含 `Assets/`、`ProjectSettings/`、`Packages/` 三个目录；
> 开发期的编辑器本地缓存（`Library/`、`Temp/`、`Logs/`、`UserSettings/`）、工具链私有配置与协作/版本控制面板插件均未纳入。
>
> - 引擎版本：团结引擎 **1.11.2**（Tuanjie `2022.3.62t19`），用团结引擎 Hub 添加本目录打开即可；首次打开会自动解析依赖并重建 `Library/`。
> - 核心依赖：`com.unity.ugui`、`com.unity.textmeshpro`（含 `Examples & Extras` 示例）、`com.messagepack-csharp.unity`（4.1.1 源码已内置于 `Packages/com.messagepack-csharp.unity`，导入与构建均不需联网拉取）。
> - 编辑器集成：`com.unity.ide.visualstudio`（IDE 集成，按需再自行添加 Rider / VS Code 集成）。
> - Unity 模块依赖：仅保留 `com.unity.modules.ui`、`uielements`、`imgui`、`audio`、`physics`、`unitywebrequest`；其余默认模块已从 `manifest.json` 移除，需要时可在 Package Manager 中自行加回。
> - 已移除：`com.unity.collab-proxy`（协作面板）、`com.unity.visualscripting`（项目零引用）、`com.unity.feature.development`（开发功能集，改为按需单装 IDE 集成）。
> - `ProjectSettings/` 使用引擎默认的编辑器偏好，不含任何个人环境配置（Cache Server、协作账号、云端项目 ID 等均已清空）。
>
> 下文为项目本身的架构与实现说明。

---


## 一、项目定位

是一套面向 UGUI 的"时间轴式 UI 动态效果"制作与播放框架，由三部分构成：

1. 运行时播放引擎（`Runtime/`）：以 `DataEntity → DataMember → DataComponent → DataBehaviour` 四级数据模型描述一个 UI 动态效果配置，运行时将其构建为同构的逻辑树（Entity / Member / Component / Behaviour），由 `Manager` 统一驱动 `Update`、播放控制与回收。
2. 编辑器可视化制作台（`Editor/`）：以自定义 `EditorWindow`（IMGUI 手绘布局）提供"预制体选择 → 成员列表 → 组件列表 → 行为时间条"的一体化编辑界面，编辑结果直接写回 `DataEntity` 配置资产。
3. 代码生成器（`Editor/Generator`）：为新增的 Behaviour / Component / Entity / Member 类型生成模板代码、`UnionConfig.cs`、`BehaviourPopup.cs`、`CopyFromExtensions.cs` 等配套代码，降低"新增一种效果"的接入成本。

序列化采用内嵌的 **MessagePack-CSharp**（含 Unity 类型 Formatter 扩展），配置文件以二进制字节流方式加载，通过 `ConfigCache` 做引用计数式缓存与自动卸载。

## 二、技术环境与依赖

1. 语言/ 运行时 : C#, Unity 编辑器与运行时
2. 编辑器UI : IMGUI ( `EditorWindow.OnGUI` + 手绘 `Rect`布局), 非 UIElements
3. 序列化 : MessagePack_CSharp (内嵌于 Plugins/MessagePack/'), 通过 `MessagePackInitializer` 注册 `UnityResolver`
4. IO : `UnityWebRequest` (`Runtime/Tools/Load/Loader.cs`)
5. 驱动方式 : 运行时 `Manager.Update(deltaTime)` 由外部调用; 编辑器 `UpdateDriveEditor` 挂接 `EditorApplication.update`
6. 第三方代码 : MessagePack 及其 Unity Formatter 共 5 个文件, 属于外部依赖

## 三、目录结构与职责

### 3.1 目录

`Editor\Generator` 代码生成器 : 模板生成、Union 配置生成、 Popup 生成、 CopyFrom 生成
`Editor\Update` 编辑器帧驱动 : `UpdateDriveEditor`
`Editor\Window` 主编辑器窗口 : `UIDynamicEffectWindow`
`Editor\Window\BehaviourWindow` 单个行为参数编辑子窗口
`Editor\Window\Config` 编辑器常量、委托、编辑器文案
`Editor\Window\Curve` 曲线配置窗口与曲线信息
`Editor\Window\Draw` 绘制区 : 预制体列表 / 时间条 / 成员 / 实体 /  组件
`Editor\Window\Info` 绘制用视图模型 : `ComponentInfo` / `MemberItemInfo` / `PrefabInfo`
`Editor\Window\Utility` 拖动、缩放、绘制工具、时间换算
`Editor\Window\Utility\ScrollView` 通用滚动列表组件 : 支持搜索、重命名
`Plugins\MessagePack\...` MessagePack Unity 解析器与 Formatter
`Runtime` 全局入口 `Manager.cs`、单目标播放器 `Player.cs`
`Runtime\Core\Data` (`CopyFromExtensions.cs` 代码生成的 partial `Clone` 实现；数据根接口 `IData` 位于 `Core\Interface\IData.cs`)
`Runtime\Core\Data\AttributeTag` 编辑器标签/序列化标注特性
`Runtime\Core\Data\Behaviour` 行为节点数据定义
`Runtime\Core\Data\Comopnent` 组件数据
`Runtime\Core\Data\Entity` 实体数据 (配置根)
`Runtime\Core\Data\Member` 成员数据
`Runtime\Core\Interface` 接口
`Runtime\Core\Logic\Base\Behaviour` 行为逻辑基类 (Instant / Tween / Generic / Updata / Build)
`Runtime\Core\Logic\Base\Component` 组件逻辑基类
`Runtime\Core\Logic\Base\Entity` 实体逻辑基类
`Runtime\Core\Logic\Base\Member` 成员逻辑基类 (最小播放单元, 时间轴推进核心)
`Runtime\Core\Logic\Behaviour` 行为的运行时实现
`Runtime\Core\Logic\Builder` 构建器、解析上下文/报告、工厂与解析器抽象
`Runtime\Core\Logic\Utils` 插值、时间工具
`Runtime\Core\Registry` 类型 ID 注册表与语言标签
`Runtime\Core\Union` Union 序列化配置与对象工厂
`Runtime\Curve` 曲线数据
`Runtime\Debug` 日志门面
`Runtime\Define` 常量、日志开关、语言、循环模式
`Runtime\Tools` 缓存池、查找工具
`Runtime\Tools\Dispatcher` 事件总线实现与事件 ID
`Runtime\Tools\File` 编辑器文件读写
`Runtime\Tools\Load` 加载器、加载调度、配置加载
`Runtime\Tools\Load\Cache` 缓存信息、缓存表、配置缓存入口
`Runtime\Tools\Serialization\MessagePack` MessagePack 自定义特性与序列化门面
`Runtime\Tools\Serialization\MessagePack\Resolver` MessagePack 自定义 Resolver
`Runtime\Update` 运行时时间驱动

### 3.2 目录职责要点
- **`Runtime/Core/Data` 与 `Runtime/Core/Logic` 严格同构**: 每个 `DataXxx` 对应一个 `Xxx` 逻辑类 (`DataEntity↔Entity`、`DataBehaviourAlpha↔BehaviourAlpha`), 数据负责"存", 逻辑负责"算与作用"。
- **`*.Build.cs` 采用分布类 (partial) 按职责拆分** : `Entity.cs` + `Entity.Build.cs`、 `Member.cs` + `Member.Build.cs`, 构建/校验逻辑集中在 `*.Build.cs`。
- **`Runtime/Core/Logic/Builder` 是唯一的"装配层"**: `LogicGraphBuilder` 通过 `ILogicFactory` 与 `ITransformResolver` 两个抽象获取对象与 Transform, 不直接依赖 `UnionFactory` 与 `FindTool` (适配器 `UnionFactoryAdapter`、`FindToolTransformResolver` 承担桥接)

## 四、整体架构

### 4.1 分层视图
```
┌──────────────────────────── Editor 层（编辑期，IMGUI） ────────────────────────────┐
│ UIDynamicEffectWindow（主窗口）                                                    │
│   ├─ DrawPrefabList   预制体列表    ├─ DrawMember   成员列表                        │
│   ├─ DrawTimeBar      时间条/播放   ├─ DrawEntity   实体区                          │
│   ├─ DrawComponent    组件+行为区   └─ BehaviourWindow（参数编辑子窗口）             │
│   └─ 视图模型：PrefabInfo / MemberItemInfo / ComponentInfo                         │
│ 事件总线 EventDispatcher（EditorUpdate / EditorMemberPlayStateChange / ...）       │
│ 帧驱动 UpdateDriveEditor（EditorApplication.update）                               │
└───────────────┬───────────────────────────────────────────────────────────────────┘
                │ 编辑配置资产（DataEntity）、触发播放控制
┌───────────────▼────────────────── Runtime 层（运行期） ───────────────────────────┐
│ Manager（单例，组合根）                                                           │
│   ├─ Player（每 Transform 一个）：LoadAsync / Update / Recycle / Cancel           │
│   ├─ LogicGraphBuilder ← ILogicFactory(UnionFactoryAdapter)                      │
│   │                    ← ITransformResolver(FindToolTransformResolver)           │
│   ├─ ConfigCache（引用计数 + 版本号 + 重试 + 自动卸载）                             │
│   └─ LoadDispatcher（分帧回调泵）                                                  │
│ 逻辑树：Entity → Member → Component → Behaviour（各自 Build / Update / Release）   │
│ 数据模型：DataEntity → DataMember → DataComponent → DataBehaviour（MessagePack）   │
│ 基础设施：Pool（对象池） / FindTool（路径→Transform） / UnionFactory（注册与克隆）    │
└───────────────────────────────────────────────────────────────────────────────────┘
```

### 4.2 依赖方向

- `Runtime` 不依赖 `Editor`; `Editor` 正向依赖 `Runtime` (读取/写入 `DataEntity`、调用 `Manager` 与 `Pool`)
- `Runtime` 内部存在 `#if UNITY_EDITOR` 分支 (`Manager.Load(GameObject, DataEntity)`、`Player.Recycle` 的编辑器分支、`ConfigCache`的编辑器同步加载), 属于"运行时代码内置编辑期特例"的现状

## 五、核心类型索引

### 5.1 运行时入口与调度

| 类型 | 文件 | 职责 |
| --- | --- | --- |
| `Manager` | `Runtime\Manager.cs` | 单例入口：持有 `_players` 字典与快照；`LoadAsync(Transform)` 创建/复用 `Player`；`Update(deltaTime)` 分两阶段（快照刷新 + 泵/检查）；对外提供 `Play/Pause/Resume/Stop/Unload/ResetTime` 及 `*All` 批量版本；`Init()` 中调用 `UnionRegister.RegisterAll()` |
| `Player` | `Runtime\Player.cs` | 单目标播放器：`LoadAsync()` 经 `ConfigCache` 加载 `DataEntity`，`BindEntity` 用 `LogicGraphBuilder.TryBuild` 生成 `Entity`；`Update(deltaTime)` 驱动实体；`Recycle()` 回收整棵逻辑树并释放 `FindTool` 资源 |
| `Pool` / `PoolConfig` | `Runtime\Tools\Pool.cs` | 按 `Type` 建池（`Stack<IPoolElement>`），`Recycle` 先调元素自身 `Recycle()` 再入栈，超过上限丢弃；`PoolConfig.MaxCount` 记录各类型的池容量 |
| `FindTool` | `Runtime\Tools\FindTool.cs` | 以 `Transform.GetInstanceID()` 作为 runtimeId，维护 `Dictionary<int, FindInfo>`，按相对路径解析子节点并缓存 |
| `EventDispatcher` | `Runtime\Tools\Dispatcher.cs\EventDispatcher.cs` | 泛型事件总线：强类型订阅、快照派发、异常兜底、编辑器下签名冲突检测 |
| `ConfigCache` | `Runtime\Tools\Load\Cache\ConfigCache.cs` | 按类型管理 `CacheInfoTable`；`LoadAsync<T>` 规范化名称后复用/新建缓存项；失败按错误类型决定是否重试；`AutoUnload` 由 `Manager` 周期调用 |
| `LoadDispatcher` | `Runtime\Tools\Load\LoadDispatcher.cs` | 双队列（`_toRun` / `_staged`）

### 5.2 数据模型（Runtime/Core/Data）

| 数据类 | 关键成员（实读） | 说明 |
| --- | --- | --- |
| `CopyFrom(DataBase source)` | 所有数据的根**接口**（`Runtime\Core\Interface\IData.cs:14`），继承 `IData`、`IPoolElement`；其下 `IEntityData` / `IMemberData` / `IComponentData` / `IBehaviourData` 由 `DataEntity` / `DataMember` / `DataComponent` / `DataBehaviour` 实现 |
| `DataEntity` / `DataEntityNormal` | `Path`、`DataMembers` | 配置根：指向目标 UI 节点路径，持有成员集合 |
| `DataMember` / `DataMemberNormal` | `Name`、`Time`、`Loop`、`DataComponents` | 一个成员的完整时间轴；`Loop` 为 `LoopMode`（None/Passive/…） |
| `DataComponent` / `DataComponentNormal` | `Path`、`DataBehaviours` | 组件对应某个子节点路径 |
| `DataBehaviour`（9 个派生） | `EnterTime`、`Duration`、`Loop`、`CurveName` | 单个效果：进入时间、持续时长、循环方式、曲线资源名 |
| `DataCurve` | 曲线序列化数据 | 曲线资源（`Runtime\Curve\DataCurve.cs`） |

具体行为数据（`Runtime\Core\Data\Behaviour`）与对应运行时实现（`Runtime\Core\Logic\Behaviour`）：

| 数据类 | 运行时类 | 作用对象 / 效果（依据实现体） |
| --- | --- | --- |
| `DataBehaviourActive` | `BehaviourActive` | `GameObject.SetActive` |
| `DataBehaviourAlpha` | `BehaviourAlpha` | `Graphic.color.a` |
| `DataBehaviourColor` | `BehaviourColor` | `Graphic.color` |
| `DataBehaviourPosition` | `BehaviourPosition` | `RectTransform.anchoredPosition` |
| `DataBehaviourScale` | `BehaviourScale` | `Transform.localScale` |
| `DataBehaviourPlayMember` | `BehaviourMemberTrigger` | 触发/停止其它成员播放（调用 `Manager.Instance.Play/Stop`） |
| `DataBehaviourTextInit` | `BehaviourTextInit` | `TMP_Text.text` 初始化赋值 |
| `DataBehaviourTextWriter` | `BehaviourTextWriter` | `TMP_Text.maxVisibleCharacters` 打字机 |

### 5.3 逻辑层基类（Runtime/Core/Logic/Base）

| 类型 | 文件 | 关键实现 |
| --- | --- | --- |
| `LiveBase` | `Runtime\Core\Interface\ILive.cs` | 实现 `ILive` + `ILogic`，提供 `Enter/Update/Exit/Recycle` 模板方法骨架 |
| `Entity` | `Entity.cs` + `Entity.Build.cs` | `Update` 只驱动 `IsRunning` 的成员；持有成员名索引字典 `_dicMemberNames` |
| `Member` | `Member.cs` + `Member.Build.cs` | 时间推进核心：`_lastTime + deltaTime`，按 `LoopMode` 处理循环边界；`ResetTime/NotifyTime/GetLoopTime/IsActiveAtTime` |
| `Component` | `Component.cs` + `Component.Build.cs` | 按 `DataComponent.Path` 解析 `Transform`，逐条构建 `Behaviour`；`Release` 逆序回收 |
| `Behaviour` | `Behaviour.cs` / `.Update.cs`/ `.Build.cs` / `.Generic.cs` / `.Instant.cs` / `.Tween.cs` | 时间→进度计算：`EvaluateRate`、`QueryPingpongOffset`、`QueryLoopOffset`、`QueryDefaultOffset`、`IsForward`；泛型基类 `Behaviour<TData>` 校验 `TData` 与 `[MessagePackBindLogic]` 一致 |

### 5.4 构建层（Runtime/Core/Logic/Builder）

| 类型 | 文件 | 说明 |
| --- | --- | --- |
| `LogicGraphBuilder` | `LogicGraphBuilder.cs` | `TryBuild(DataEntity, Transform, out Entity, out ParseReport)`：`Reset` 报告 → 参数校验 → `FindTool.GetRuntimeId(root)` 建立 `ParseContext` → 工厂创建 `Entity` → `TryBuild` 逻辑树 → 失败回收 |
| `ParseContext` | `ParseContext.cs` | 承载 `root`、`rootId`、`factory`、`resolver` 等构建期依赖；`Setup` 全量覆盖；`Resolve` 对空路径返回 `null` |
| `ParseReport` / `ParseIssue` | `ParseReport.cs`/ `ParseIssue.cs` | 构建期问题汇总；`ParseIssueKind` 含 `NullArgument/DirtyTarget/FactoryNotRegistered/FactoryDegraded/DuplicateName/DuplicateChild/TransformMissing/TypeMismatch` |
| `ILogicFactory` / `ITransformResolver` | 构建所需的最小抽象：创建逻辑对象 / 路径解析 |
| `UnionFactoryAdapter` / `FindToolTransformResolver` | 上述抽象的默认实现，无状态转发 |

### 5.5 编辑器层

| 类型 | 文件 | 职责 |
| --- | --- | --- |
| `UIDynamicEffectWindow` | `Editor\Window\UIDynamicEffectWindow.cs` | 主窗口：`OnEnable` 订阅事件、创建并初始化 5 个 Draw 模块；`OnGUI` 划分区域；`OnDisable` 统一清理（日志、订阅、Draw、`Manager.Instance.Destroy`、池/FindTool/ConfigCache） |
| `DrawPrefabList` | `Draw\DrawPrefabList.cs` | 扫描预制体目录、列表展示与选择；`_prefabInfos`、`_scrollView` 为静态字段 |
| `DrawTimeBar` | `Draw\DrawTimeBar.cs` | 播放控制（播放/暂停/恢复/停止/循环/倍速/时长倍率）与成员属性（循环样式）编辑；`EditorRunState` |
| `DrawMember` | `Draw\DrawMember.cs` | 成员列表：新增（内联输入框）、重命名、删除、选中切换 |
| `DrawEntity` / `DrawComponent` || 实体区绘制；组件区绘制（时间刻度、行为条、组件增删、拖拽） |
| `ComponentInfo` | `Info\ComponentInfo.cs` | 组件视图模型：管理行为列表、时间合并（`CanInsert` 冲突检测）、`Recycle` 入池 |
| `ScrollView` / `ScrollViewItem` / `ScrollViewParams` / `ScrollViewStyle` | `Utility\ScrollView\` | 可搜索、可重命名、可删除的通用列表组件 |
| `UpdateDriveEditor` | `Editor\Update\UpdateDriveEditor.cs` | 静态单回调帧驱动：`Init(handler)` 订阅 `EditorApplication.update`，按 `CONST_EDITOR_TARGET_INTERNAL` 限制最小帧间隔 |

## 六、核心调用链

### 6.1 加载与构建链（运行时）

外部调用 Manager.Instance.LoadAsync(transform)
  └─ Manager.GetPlayer(transform)                       // FindTool.GetRuntimeId(transform) 作为 key
       ├─ 命中 → 复用 Player
       └─ 未命中 → new Player(transform, _logicFactory, _transformResolver)
                    └─ 构造内 new LogicGraphBuilder(factory, resolver)
  └─ Player.LoadAsync()
       └─ ConfigCache.Instance.LoadAsync<DataEntity>(_dataGuid)
            ├─ CacheInfo 命中 → 立即回调
            └─ 未命中 → LoadManager.Instance.LoadBytes(路径)
                         └─ Loader.LoadBytesAsync（UnityWebRequest + TaskCompletionSource + 超时）
                              → ConfigLoad.LoadDataAsync → MessagePack 反序列化
            → 回调进入 Player：记录 _dataEntity
  └─ Player.BindEntity()
       └─ LogicGraphBuilder.TryBuild(_dataEntity, _target, out Entity entity, out ParseReport report)
            ├─ Report.Reset → 参数校验（NullArgument）
            ├─ FindTool.GetRuntimeId(root) → ParseContext.Setup(...)
            ├─ ILogicFactory.GetEntity(data) → 失败：FactoryNotRegistered
            ├─ entity.TryBuild(...)：
            │    Entity.Build → Member.Build（TryAddMember 重名检查）
            │                 → Component.Build（Resolve 路径；Transform 缺失则告警跳过）
            │                 → Behaviour.Build（创建、注册校验、构建）
            └─ 失败 → entity.Release() 并置空

### 6.2 播放与更新链（运行时）

Manager.Update(dt)
  ├─ UpdateFirst(dt)：_playerSnapshot 脏标记 → 重建快照
  │                   → 遍历快照 player.Update(dt)
  │                        └─ Entity.Update → 仅 IsRunning 的 Member
  │                             └─ Member.Update：_lastTime += dt（区分 LoopMode）
  │                                  └─ Component.Update → Behaviour.Update（进度→属性写入）
  └─ UpdateSecond(dt)：
       ├─ LoadDispatcher.Pump()                    // 每帧最多 64 个延迟回调
       ├─ CheckExpireSourceData(dt) → ConfigCache.AutoUnload()   // 按 CONFIGCACHE_CHECK_INTERVAL
       └─ CheckPlayerValid(dt) → ClearInvalidPlayer()            // 目标被销毁的 Player 记录并清理

### 6.3 回收链（运行时）

Player.Recycle()
  ├─ 编辑器分支：直接返回（不回收数据，避免编辑态资产失效）
  ├─ StopAll() → 停止各成员时间推进
  ├─ UnionFactory.RecycleDataEntity(_dataEntity) / RecycleData(成员/组件/行为)
  ├─ Entity.Release() → Member.Release() → Component.Release()（逆序）→ Behaviour.Release()
  │      └─ 各自调用 UnionFactory.RecycleXxx(this) → Pool.Recycle<T>(element)（先 Recycle 再入栈）
  └─ FindTool.Recycle(_id)

### 6.4 编辑器工作流链

UIDynamicEffectWindow.OnEnable()
  ├─ CheckRootTransform() / InitTempVariable()
  ├─ EventDispatcher.Subscribe：Manager.Update、EditorUpdate、EditorMemberPlayStateChange、
  │                            OnMemberChange、EditorCurveChange、DataMemberChange 等
  ├─ new DrawPrefabList / DrawTimeBar / DrawMember / DrawEntity / DrawComponent → 依次 Init()
  └─ DrawTimeBar.Init() → UpdateDriveEditor.Init(EditorUpdate)   // 挂接 EditorApplication.update

每帧：EditorApplication.update → UpdateDriveEditor.OnUpdate → DrawTimeBar.EditorUpdate(dt)
        └─ _editorRunState == Play → _playTime += dt * _playSpeed
             └─ EventDispatcher.Publish(EventID.EditorUpdate, _playTime)
                  └─ 各 Draw 模块按 playTime 重绘时间条/行为条

编辑动作（例：新增组件）
  DrawComponent 点击 "+" → Pool.Instance.Get<DataComponentNormal>()
   → _dataComponents.Add(...) → AddComponentInfo(...) → 触发 DataMemberChange 事件

窗口关闭：OnDisable()
  ├─ 取消 6 个具名订阅 + UnsubscribeAll(this)
  ├─ 各 Draw 模块 Clear() 并置空
  ├─ DestroyImmediate(_root.gameObject)、Manager.Instance.Destroy()
  └─ LogAllInfo / Pool / FindTool / ConfigCache 清理

## 七、关键机制详解

### 7.1 Union 序列化与对象工厂（`Runtime/Core/Union`）

- `UnionConfig.cs` （工具生成）以 MessagePack 的 Union 标注把 4 个抽象基类映射到具体子类型，并在 `UnionRegister.RegisterAll()` 中注册。
- `UnionFactory.cs` 维护 4 组静态字典 (`_getLogicFactories` / `_getDataFactories` 等), `Register<TBase, TLogic>()` 注册"数据->逻辑"配对，`GetEntity/GetMember/GetComponent/GetBehaviour` 与 `CloneDataXxx` 通过泛型 + `is` 判断取对象； `RecycleXxx` 反向回收。
- `UnionFactoryAdapter` 把 `UnionFactory` 的"创建"能力包装为 `ILogicFactory`, 使 `LogicGraphBuilder` 不直接依赖静态工厂。

### 7.2 类型 ID 体系 （`Runtime/Core/Registry/RegistryIds.cs`）

`RegistryId` 为静态嵌套类结构，按类型段位分配常量：`_Entity` 100 起、`_Member` 1000 起、`_Component` 2000 起、 `_Behaviour` 3000 起。数据类通过 `[MessagePackId(RegistryId._Behaviour.Xxx, typeof(DataBehaviour))]` 把 ID 写入序列化流，用于运行时按 ID 还原具体类型。

### 7.3 构建校验与报告（`ParseReport` / `ParseIssue`）

- `ParseReport.Reset()` 每次构建前晴空；`Error/Warning` 立即写入 `Log`；`ToSummary()` 用于失败时的单条日志输出。
- `ParseIssueKind` 问题类型枚举

### 7.4 对象池（`Runtime/Tools/Pool.cs`）

- `Pool` 为单例，内部 `Dictionary<Type, PoolElement>`; `Get<T>` 未命中则 `new T()` 并注册；`Recycle<T>(element)` 先调用 `element.Recycle()` 重置，再按 `maxCount` 决定入栈或丢弃。
- 参与池化的类型需实现 `IPoolElement.Recycle()`。

### 7.5 路径解析（`FindTool`）

`FindTool.Find(target, path)`: `path` 为 `Const.COMPONENT_TARGET_ROOT` 时返回 `target` 自身，否则 `_target.Find(path)`，结果按 runtimeId 缓存于 `Dictionary<int, FindInfo>`； `Recycle(id)` 清空目标与缓存。runtimeId 取自 `transform.GetInstanceID()`。

### 7.6 配置缓存（`Runtime/Tools/Load/Cache`）

| 机制 | 实现要点 |
| --- | --- |
| 引用计数 | `CacheInfo.AddAction` 累加回调与引用计数；`Recycle` 递减；归零后进入可卸载候选 |
| 版本号 | `Unload` 递增版本并延迟以 `null` 回调旧回调，避免旧回调拿到已释放数据 |
| 失败重试 | `LoadRetry` 重试次数；`ShouldRetry` 仅对 `Timeout`、`Network` 重试，`NotFound` 等不重试 |
| 超时卸载 | `IsExpired` 依据 `_lastTimeStamp` 与 `Const` 中的检查间隔判定闲置超时 |
| 名称规范化 | `ConfigCache.GetName` 去除 `(Clone)`、`Trim`、`ToLower`，保证同一资源不同写法命中同一缓存项 |
| 分帧回调 | `CacheInfo.RequestComplete` 经 `LoadDispatcher.Enqueue`，避免在加载线程/回调栈深时同步递归 |

### 7.7 时间总线（`Runtime/Tools/Dispatcher`）

`EventDispatcher` 以 `EventKey` （含泛型参数签名）区分订阅者，`Subscribe<T>(EventID, handler)` 返回 `ISubscriptionToken`；派发时取快照遍历，单个处理异常被捕获不影响其余订阅者。

### 7.8 代码生成器（`Editor/Generator`）

| 生成器 | 产物 | 触发方式 |
| --- | --- | --- |
| `GeneratorNewType` | 新增 Behaviour/DataBehaviour/Component/DataComponent/Entity/Member 的模板文件 | 菜单 `动效编辑器/添加新行为` |
| `GeneratorNewType.Template` | 各类模板文本 | 被 `GeneratorNewType` 调用 |
| `GeneratorUnionAttribute` | `UnionConfig.cs`、`BehaviourPopup.cs`、`CopyFromExtensions.cs` 的驱动入口 | 收集带 Union/BehaviourPopup 标注的类型 |
| `GeneratorBehaviourPopup` | `BehaviourPopup.cs`（下拉列表与描述映射） | 扫描 `BehaviourPopupAttribute` |
| `GeneratorCopyFrom` | `CopyFromExtensions.cs`（深拷贝/克隆） | 按类型名约定生成 `UnionFactory.Get{类型名}` 调用 |
| `DataValidation` | 数据校验 | 预留校验入口 |

### 7.9 MessagePack 集成

- 构造 `Serialization` 内静态 `UnityOptions = DefaultAot.WithUnity()`, 在 `Serialier` 与 `Deserialize` 时作为参数传入
- 项目侧封装：`Runtime/Tools/Serialization/MessagePack/Serialization.cs` 统一入口，空值返回空结果并记录；`IdAttribute.cs` 定义 `MessagePackIdAttribute`、`MessagePackBindLogicAttribute`；

### 八、新增一种行为所需的改动点

新增类型入口： 菜单 `动销编辑器/添加新类型`，按提示依次添加
以添加 `Behaviour` 行为举例
1. `Runtime/Core/Registry/RegistryIds.cs` 在 `_Behaviour` 中分配新常量（3000+段位）。
2. `Runtime/Core/Registry/LanguageAttributeTag` 在 `_Behaviour` 中添加显示名称 (Editor 编辑器窗口使用)
3. 选择新增类型: `Behaviour`
4. 选择节点类型：`RegistryIds 中变量名 : LanguageAttributeTag 中文本内容 : RegistryIds 中编号` 如 `Scale : 缩放 : 3003`
5. 选择是否有插值变化 (区分继承自 `InstantBehaviour<TData>` 还是 `TweenBehaviour<TData>`)
6. 查看文件目录预览是否符合预期
7. 点击"生成"按钮
8. 生成完成后点击"更新配置文件"按钮