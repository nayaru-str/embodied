# Start 场景页面跳转 · Unity 绑定步骤

> 对应脚本：
> - `Assets/Scripts/UI/StartFlowController.cs`
> - `Assets/Scripts/UI/SelectPanel.cs`
> - `Assets/Scripts/UI/LoadingBar.cs`
>
> 流程：Start Icon → IntroVideo → IntroPanel → IntroPanel2(假加载) → SelectScene

---

## 第一步：建 Panel 结构

在 `Start` 场景的 Hierarchy 中，新建一个空物体 `Panels`（统一收纳），其下建 5 个子 Panel：

| 序号 | Panel 名称          | 初始 Active | 包含内容                              |
|------|---------------------|-------------|---------------------------------------|
| 1    | `StartIconPanel`     | ✅          | 一个 Image/Button（start icon）        |
| 2    | `IntroVideoPanel`    | ❌          | RawImage + VideoPlayer                |
| 3    | `IntroPanel`        | ❌          | 文字介绍 + Button（Start Journey）     |
| 4    | `IntroPanel2`        | ❌          | Slider + LoadingBar 脚本挂在此          |
| 5    | `SelectPanel`        | ❌          | Button（Level1）/ Button（Level2）     |

> 每个 Panel 的子物体自己命名，比如：
> `StartIconPanel/StartIconButton`，`IntroVideoPanel/RawImage`，`IntroPanel2/LoadingSlider`

---

## 第二步：创建控制器空物体

在 Hierarchy 根目录（或 `Panels` 旁）新建空物体：

```
StartFlowController  ← 挂 StartFlowController.cs
```

---

## 第三步：挂载脚本并拖入引用（StartFlowController）

选中 `StartFlowController` 对象，在 Inspector 中找到 `StartFlowController` 组件，逐个拖入：

| 字段                       | 拖入对象                        |
|----------------------------|---------------------------------|
| Start Icon Panel           | `StartIconPanel`                |
| Intro Video Panel          | `IntroVideoPanel`               |
| Intro Panel                | `IntroPanel`                    |
| Intro Panel2               | `IntroPanel2`                   |
| Select Panel               | `SelectPanel`                   |
| Video Player               | `IntroVideoPanel` 上的 VideoPlayer |
| Loading Slider             | `IntroPanel2` 下的 Slider        |
| Select Scene Name          | `"SelectScene"`（字符串）        |
| Loading Duration           | `3`（秒，可调）                  |

---

## 第四步：绑定按钮 OnClick 回调

### 4.1 StartIconPanel 上的按钮
1. 选中 `StartIconButton`
2. Inspector → Button 组件 → On Click()
3. `+` → Object 栏拖入 `StartFlowController` 对象
4. Function 选：`StartFlowController` → `OnStartIconClicked()`

### 4.2 IntroPanel 上的 Start Journey 按钮
1. 选中 `StartJourneyButton`
2. Inspector → Button 组件 → On Click()
3. `+` → Object 栏拖入 `StartFlowController` 对象
4. Function 选：`StartFlowController` → `OnStartJourneyClicked()`

---

## 第五步：设置 VideoPlayer

1. 选中 `IntroVideoPanel` 对象
2. Add Component → `Video Player`
3. 配置：

| 属性              | 值                                   |
|-------------------|--------------------------------------|
| Video Clip        | 拖入你的 mp4/avi 视频文件             |
| Play On Awake     | ❌ 取消勾选（我们代码控制播放）         |
| Wait For First Frame | ✅                                   |
| Render Mode       | `Render Texture`                     |
| Target Texture    | 新建一个 RenderTexture（100×100 或更高）|

4. 选中 `IntroVideoPanel/RawImage`
5. RawImage 的 Texture 拖入上面新建的 RenderTexture

---

## 第六步：IntroPanel2 上添加 Slider

1. `IntroPanel2` 内新建 `UI → Slider`
2. Slider 设置：
   - `Fill Area`：显示填充进度
   - `Navigation`：建议改为 `None`（避免键盘误触）
   - `Interactable`：可取消勾选（假加载不需要交互）

> 脚本 `StartFlowController` 和 `LoadingBar` 都会操作这个 Slider，
> 只需保证对象引用正确即可。

---

## 第七步：挂载 LoadingBar（可选）

如果希望 `IntroPanel2` 上的 Slider 由独立脚本控制（而不是由 `StartFlowController` 控制），则在 `IntroPanel2` 上再挂一个 `LoadingBar.cs`：

| 字段             | 拖入对象/值                       |
|------------------|-----------------------------------|
| Slider           | `IntroPanel2` 下的 Slider          |
| Loading Duration | `3`                               |
| Next Scene Name  | `"SelectScene"`                   |
| Auto Transition  | ✅（自动跳转）/ ❌（显示按钮手动点） |
| Enter Button     | （可选）进入按钮对象                |

---

## 第八步：挂载 SelectPanel（关卡选择）

1. 选中 `SelectPanel` 对象
2. Add Component → `SelectPanel.cs`
3. 配置：

| 字段              | 值              |
|-------------------|-----------------|
| Level1 Scene Name | `"Level1Scene"` |
| Level2 Scene Name | `"Level2Scene"` |
| Level1 Button     | `SelectPanel/Level1Button` |
| Level2 Button     | `SelectPanel/Level2Button`   |

> 按钮的 OnClick 不需要在 Inspector 绑定（脚本 Start() 中已动态绑定）。

---

## 第九步：把 Scene 加入 Build Settings

`File → Build Settings → Scenes In Build`

1. 把 `Start` 场景拖进去（已有就跳过）
2. 把 `SelectScene`、`Level1Scene`、`Level2Scene` 都拖进去
3. 确保 `Start` 场景在第一位（Index = 0）

---

## 第十步：Play 测试顺序

| 步骤 | 操作            | 预期结果                          |
|------|-----------------|-----------------------------------|
| 1    | 点击 Start Icon | 进入 IntroVideoPanel，视频播放     |
| 2    | 视频播完        | 自动进入 IntroPanel                |
| 3    | 点击 Start Journey | 进入 IntroPanel2，Slider 增长  |
| 4    | Slider 走完     | 自动进入 SelectPanel               |
| 5    | 点击 Level2     | 加载 Level2Scene                   |

---

## 注意事项

- 所有 Panel 初始除了 `StartIconPanel` 都要 **取消勾选 Active**，脚本启动时会自动隐藏
- 视频文件建议放在 `Assets/Video/` 下，支持 mp4（推荐 H.264）、webm
- 如果视频不播，先检查 `Project Settings → Player → Other Settings → API Compatibility Level`（建议 .NET Standard 2.1 或以上）
- `SelectScene`、`Level1Scene`、`Level2Scene` 替换成你实际的场景文件名
