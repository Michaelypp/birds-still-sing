# 鸟儿还在唱

*The Birds Still Sing*

**一只金丝雀出国留学，坐的是家里买得起的、最好的笼子。**

[**点这里在浏览器里玩**](https://michaelypp.github.io/birds-still-sing/)，大约十五分钟，中文 / 英文，电脑和手机都行，不用安装，建议戴耳机。[预告片](https://michaelypp.github.io/portfolio/media/birds-still-sing-trailer.mp4)（93 秒，英文）。[English](README.md)

[![黑暗里一只金色的笼子，里头一只金丝雀，旁边是标题：鸟儿还在唱](docs/media/title-zh.jpg)](https://michaelypp.github.io/birds-still-sing/)

笼子前面的五根笼条就是五个音。按 1–5，或者用鼠标、手指拨。要学的就这么多，后面每件事都用它做：把妈妈哼的调子唱回去，交作业，听不懂的笑话跟着笑，投三百份简历。

再后来灯灭了，能照见路的只剩这五个音。**先唱，再看见。**

只有两分钟？可以直接从[给妈妈打电话](https://michaelypp.github.io/birds-still-sing/#5)、[投简历](https://michaelypp.github.io/birds-still-sing/#6)或者[矿井](https://michaelypp.github.io/birds-still-sing/#8)开始。

| | |
| --- | --- |
| ![第 14 周的教室：一只金丝雀，隔壁笼子里一台青绿色的机器，别的座位上全是带屏幕的蛋，到处是 A+](docs/media/class-zh.jpg) | ![紫色灯光里的派对，每只鸟都挂在自己的笼子里，有一只在讲笑话，一半的词是涂黑的](docs/media/party-zh.jpg) |
| ![夜里的视频电话。说出去的话，字一个个往下掉，只剩：挺好的](docs/media/call-zh.jpg) | ![纸淹到了笼子的一半，上面漂着一句句客气话](docs/media/sea-zh.jpg) |
| ![电梯往下走，路过一个个已经没有了的职业](docs/media/shaft-zh.jpg) | ![漆黑的矿井。一圈光从鸟身上散出去，把岩石画了出来](docs/media/mine-zh.jpg) |

## 十章

1. **望子成笼。** 妈妈哼一个音，你唱回去。唱对一个，他们就给你多做一根笼条。
2. **远走高飞。** 第一次飞。随便你怎么扑腾，反正你是坐在座位上、关在笼子里，飞过大海的。
3. **鹦鹉学舌。** 一句歌你要练一个星期。新同学学舌 1.0 请你再唱一遍，就会了。学舌 2.0 不等你唱完就替你唱了。到第十四周，键盘上多了个 Tab，教室里还会喘气的只剩你一个。
4. **人云亦云。** 他们笑，你按空格。等听懂了再笑，就慢了半拍。
5. **报喜不报忧。** 妈妈从明天打来电话。你说什么，字都会往下掉，掉到只剩“挺好的”。
6. **石沉大海。** 三百份简历，往四面八方撒出去。回信来了。
7. **鹏程万里。** 毕业了。电梯只有一个方向。
8. **坐井观天。** 每唱一声，就有一圈光跑到前面去，碰到哪里，哪里的岩石就亮出来。你忘了的那句歌，下面还有谁记得。
9. **不平则鸣。** 鸟都是在天亮之前开始唱的。
10. **倦鸟知还。** 这一章你自己看吧。

| | |
| --- | --- |
| 1 2 3 4 5，或者用鼠标拨笼条 | 五个音 |
| 空格，或者点一下别的地方 | 唱自己的歌，扑腾，一起笑 |
| 方向键 / WASD / 按住鼠标 | 飞 |
| Tab | 补全 |
| R | 再听一遍 |
| F（按住） | 快进，只在玩过的章节里 |
| Esc | 暂停、台词回看、设置 |

前五章里，剧情播放的时候也能按 1–5 小声哼。剧情照走，但每一章听见的人不一样。

手机上一根手指就够：拨笼条是唱，点别处是空格，按住是飞。横过来更好。

字幕大小、字幕停多久、要不要提示、用数字显示声音、每个按键，都能改。不会输。

## 两个版本

**浏览器版**就是这个文件夹，不用编译：`python3 -m http.server`，再打开 `localhost:8000`。

**Unity 版**在 [`unity/`](unity)，同一个游戏，C#，Unity 6（6000.6.9f1，URP）。Unity Hub 里选 *Add project from disk*，选那个文件夹，按 Play。菜单栏的“鸟儿还在唱”可以从任何一章开始玩、检查文字、打包 Windows 版和网页版。[想改什么去哪里改](unity/Assets/BirdsStillSing/README.md)。

两种语言的每一句话、每一段旋律、每一个管难度的数字，都在同一个文件里：[`content.json`](unity/Assets/BirdsStillSing/Data/content.json)。两个版本读的是同一份。

```sh
python3 -m http.server             # 在 localhost:8000 玩
python3 tools/web.py               # 在 Unity 里改了字以后，把它们搬到浏览器版
python3 tools/web.py --shapes      # 改了 models.py 或 sets.py 以后，把鸟和场景搬到浏览器版
node tools/play.mjs                # 自动玩家把十章从头玩到尾，中英文各一遍
node tools/play.mjs --touch        # 在手机大小的屏幕上只用一根手指，再玩一遍
node tools/play.mjs --random 10    # 十个乱按的玩家
node tools/film/film.mjs           # 游戏自己拍自己的预告片
```

后四个要有 Chrome 和 `npm i puppeteer-core`，拍预告片还要有 ffmpeg。

## 怎么做的

| 部分 | 做法 |
| --- | --- |
| 剧情 | 一章就是一段从上往下读的脚本：说这句，等一下，到你唱，字掉下来（[`ch5_call.js`](js/ch5_call.js)，[`Ch5Call.cs`](unity/Assets/BirdsStillSing/Scripts/Chapters/Ch5Call.cs)） |
| 光 | 唱出去的音是场景里真的一圈光：越扩越大，照到什么就给什么上色，把岩石的纹路画出来。到了矿井里，只有这一种光（[`engine.js`](js/engine.js)，[`Rock.shader`](unity/Assets/BirdsStillSing/Data/Shaders/Rock.shader)） |
| 声音 | 全部用 Python 合成，全在这五个音上，所以随便你唱什么都和正在放的合得上（[`sounds.py`](unity/Assets/BirdsStillSing/Tools~/sounds.py)）。人群也是鸟：教室里的合唱是九只小鸟同唱一个音，派对上的笑声是一串往下掉的啾啾。 |
| 模型 | 鸟是用 Python 拿距离场捏出来的（[`models.py`](unity/Assets/BirdsStillSing/Tools~/models.py)）。场景也是 Python 搭的，一个地方一个函数：家里的阳台、机舱、教室、纸海、矿井（[`sets.py`](unity/Assets/BirdsStillSing/Tools~/sets.py)）。每个零件都知道自己是什么做的，木头、搪瓷、布还是石头；角落里的阴影提前算好，剩下的交给一个着色器（[`Set.shader`](unity/Assets/BirdsStillSing/Data/Shaders/Set.shader)）。 |
| 你的歌 | 电话里你给妈妈随便唱一句，游戏会记住。黑暗里靠它把别的鸟叫醒，回家以后，她哼的就是它。 |
| 浏览器 | three.js 打底，上面是自己写的着色器。画得慢的时候会少画一些点，不会变卡。 |
| 预告片 | 游戏自己一帧一帧演，把每个声音出现的时间记下来；音乐也是用游戏里的乐器、同样的记谱法弹的（[`tools/film`](tools/film)） |

## 作者和许可

作者：Michaelyp。

代码、模型、声音和音乐用 [MIT 许可](LICENSE)。字体（霞鹜文楷、思源宋体、思源黑体）是 [SIL Open Font License](assets/licenses)，three.js 是 MIT。
