# 怎么改这个游戏

菜单栏有一个 **鸟儿还在唱**：可以直接从任何一章开始玩，打开文字文件，检查文字，清除存档，打包。

## 改什么，去哪里

| 想改 | 去哪里 |
|---|---|
| 任何一句话（中文、英文） | `Data/content.json`，按章节排好了 |
| 用手指玩的时候的说法（“点屏幕”那几句） | 同一个文件里的 `touch`，没写的就用上面原来的那句 |
| 旋律、背景音乐 | 同一个文件里的 `songs` 和 `music`（教室里的合唱是 `music` → `class` 里名叫 `class` 的那一层） |
| 前五章剧情播放时的哼歌 | 多响在同一个文件的 `num` → `hum`，0 就是关掉。谁听见、怎么反应，在 `Ch1Home.cs` 到 `Ch5Call.cs`：`Noticed` 是每哼一个音，`Answer` 是哼完停下来以后，等多久在 `AnswerAfter`。哪一章不让哼，去掉那一章 `Build()` 里的 `soft = true` |
| 哼歌时飞机上亮的两句、派对翻译器的回答 | 同一个文件里的 `f_no`、`f_no2`、`p23` |
| 机舱广播 | 同一个文件里的 `fa0` 到 `fa5`。两种语言会一起显示：英文念出来，中文在下面 |
| 派对上递来的那杯东西 | 同一个文件里的 `p13` 到 `p22`；大家起哄喊的是 `cheer` |
| 第十章你能选的路，和家里人的回答 | 同一个文件里的 `ways`，1 到 5 个都行：`t` 你说的，`by` 谁回答（`mum` `dad` `gran`），`r` 怎么回答 |
| 最后留给下一只鸟的话 | 同一个文件里的 `leave`，想加几句加几句；玩家自己写的那句最长几个字，是 `num` 里的 `leaveLong`。它会在第八章的井下出现。打字的部分在 `Scripts/Core/Typing.cs`，中文输入法也能用 |
| 投出去的职位、井壁上的职业、拒信 | 同一个文件里的 `jobs`、`strata`、`slips`，想加几个加几个 |
| 井壁上最后那个“你”有多大、停多久 | 字在 `strata` 的最后一句；大小是 `Ch7Shaft.cs` 里的 `64`，停几秒是“here the lift stops”下面的 `2.9f` |
| 难度（纸涨多快、交作业几秒、飞多快……） | 同一个文件里的 `num`，每个数字上面有说明 |
| 第八章多久给一次指引 | `num` 里的 `hintCall`（该去的地方叫一声）、`hintLight`（一点光飞去带路）、`hintLine`（才出一句话），单位是秒，要一个比一个大；往哪儿指在 `Ch8Mine.cs` 的 `Way()` |
| 某一章的剧情、先后、停顿 | `Scripts/Chapters/Ch1Home.cs` 到 `Ch10Back.cs` 里的 `Run()` |
| 某一章的灯光、天空、云、雾、镜头 | 同一个文件里的 `Build()` |
| 场景里的东西（阳台、机舱、教室、派对的客厅、书桌、海湾、纸海、井口、矿道、悬崖、饭桌） | `Tools~/sets.py`，一个地方一个函数，看下面“改场景” |
| 木头、布、金属、搪瓷、石头看起来什么样 | `Data/Shaders/Set.shader`，一种材料一行 |
| 岩石的样子和发光的线 | `Data/Shaders/Rock.shader` |
| 金丝雀、笼子、学舌、屋顶上那群鸽子 | `Scripts/Actors/` |
| 声音 | 换掉 `Data/Sounds/` 里的 wav，名字别变 |
| 标题、暂停、设置、台词回看 | `Scripts/Core/HudMenus.cs`；字幕、气泡、提示、乐谱在 `Hud.cs` |
| 默认按键 | `Scripts/Core/GameInput.cs` 里的 `Usual`（玩家自己改的键在设置里，存在存档里） |
| 字体 | 换掉 `Data/` 里的 `kai.ttf`（手写）、`song.ttf`（标题）、`hei.ttf`（按键和机器） |
| 光、泛光、颗粒、暗角 | `Scripts/Core/Stage.cs`；着色器在 `Data/Shaders/` |

`content.json` 改完保存，按 Play 就生效。写错了 Console 会说是第几行。
第五章那几句实话有个规矩：`[ ]` 里的字留下来，合起来要正好是“挺好的”和 “I'm fine”。

鸟、场景和所有声音是三个 Python 脚本算出来的，在 `Tools~/` 里（`models.py`、`sets.py`、`sounds.py`）。名字带 ~ 的文件夹在 Unity 里看不到，要在资源管理器里打开。会 Python 的话改数字再跑一遍就行；不会也没关系，声音直接换文件，场景直接往里摆自己的东西。

## 改场景

最简单的办法：在 Unity 里往场景里放自己的模型，放在哪儿都行，记得给它一盏灯（看下面 `World` 那一段）。

想改现成的：打开 `Tools~/sets.py`，找到那个地方的函数，比如 `home()` 是阳台，`party()` 是派对的客厅。里面一行就是一样东西：

```python
s.box(1.5, 0.5, 0.75, '#f2ede2', GLAZE, x=-3.7, y=0.18, z=-3.5)   # 宽、高、深、颜色、材料、位置
```

材料有 `WOODX`（木头，纹路顺着 x）、`CLOTH`、`METAL`、`GLAZE`（搪瓷、陶瓷）、`PAPER`、`LEAF`、`STONE`、`LAMP`（自己会亮）这些，全部写在 `kit.py` 的开头。改完在这个文件夹里跑 `python sets.py home`，回到 Unity 按 Play 就能看到。
要先装 `pip install numpy scikit-image fonttools`。角落里的阴影要一个 C 编译器（gcc 或 clang）才算得出来，没有的话一样能跑，只是角落不会变暗。

## 剧情是怎么写的

`Run()` 从上往下就是这一章发生的事。`yield return` 的意思是“等这件事做完”：

```csharp
yield return ui.Say("h1");                      // 旁白说一句（字在 content.json 里）
yield return 1.5f;                              // 等 1.5 秒
bird.Hop();                                     // 鸟跳一下，不等
yield return Until(() => notes.Count > 2);      // 等玩家唱满三个音
yield return ui.Talk(px, "c4", "m", par.Talk);  // 学舌说话："b" 鸟，"m" 机器，"mum" 家里人
yield return ui.Pa("fa1");                      // 机舱广播，说完用 ui.PaOff() 收起来
yield return Press("p14");                      // 出一句提示，等玩家按空格
```

代码后面的中文注释只是给你看的，真正显示的字在 `content.json`。

左下角的小字（“正在播放”“到你唱了”……）是自动的：`canSing` 为真是到你唱，`G.free` 为真是到你操作，其余时候是正在播放。
前五章正在播放的时候按 1–5，小鸟会小声哼（`soft` 为真），小字会变成“正在播放，随便哼”。
想自己定，就写 `busy = "s_play"`（这个名字在 `content.json` 里），用完写 `busy = null`。

常用的几样：

| | |
|---|---|
| `S.Cut(...)` / `S.To(...)` | 镜头切过去 / 慢慢移过去：位置 x y z，看向 x y z，视角 |
| `S.Sun` `S.Sky` `S.Clouds` `S.Amb` `S.Fog` `S.lamp[0..5].Set(...)` | 太阳、天空、云、环境光、雾、六盏灯 |
| `S.Set(R, "home")` | 把 `sets.py` 里做好的一个地方摆出来 |
| `au.Play("clang")` / `au.Note("bird", 0)` | 放一个声音 / 唱一个音（0–4） |
| `fx.Pulse(...)` / `fx.Burst(...)` / `fx.AddHalo(...)` | 一圈光 / 一把火花 / 一团光晕（最后一个数写 3 到 4 之间就是烟） |
| `S.swayT = 1` | 镜头开始晃，0 停下 |
| `Ease(2, k => ...)` | 两秒里 k 从 0 到 1，同时继续往下走 |
| `bird.fadeT = .5f` | 鸟褪色，0 是原来的金色，1 是灰 |
| `bird.armL = 1` | 左边的翅膀搂住旁边的鸟，`armR` 是右边 |

所有东西都放在 `World` 下面，它的 z 是反过来的：**z 越大离镜头越近**。你自己加的模型可以放在场景里任何地方，用普通的 URP 材质；记得自己放一盏灯，因为游戏里的光只照它自己的东西。

## 加一章

照着 `Ch1Home.cs` 写一个新的 `Chapter`。然后在 `Scripts/Core/Game.cs` 的 `Chapters` 列表里、你想让它出现的位置加一行，再在 `content.json` 的 `chapters` 里同样的位置加上名字。

## 打包

**鸟儿还在唱 → 打包 Windows 版 / 打包网页版**，做好会自动打开文件夹（在工程的 `Build` 里）。网页版可以整个传到 itch.io。
还没装打包模块的话：Unity Hub → 安装 → 6000.6.9f1 旁边的齿轮 → 添加模块。

工程里还有别的游戏的话，它们 `Resources` 文件夹里的东西也会一起打进去，包会大一些；想要小的，用单独的工程打。反过来不会：这个游戏的文件特意没有放在 `Resources` 里，不会混进别的游戏的包。

## 放进别的工程

把整个 `Assets/BirdsStillSing` 文件夹拷过去（旁边的 `BirdsStillSing.meta` 也带上），打开 `BirdsStillSing.unity`。它只看自己的文件夹，不改工程设置，也不碰别的游戏。需要新的 Input System 和 uGUI（URP 模板里都有）。
