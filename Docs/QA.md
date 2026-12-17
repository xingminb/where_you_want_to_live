# 0.1.0 验收记录

## 已执行的检查

- Mono 独立运行 28 项旧规则回归、35 项新版检查。新版含租买冲突、配送结算、赠礼、离线冻结、十人限制、世界隔离与九个 TCP 回环连接双向收发。回环测试只覆盖传输层。
- TrailTests 对打包地图运行了三段网格路线测试。北岸到树影 351 步，树影到岛心 190 步，岛心到南岸 698 步。网格步数不代表实测步行距离。
- 用 UnityEngine.Modules 2021.3.33 参考程序集做了旧输入分支下的 C# 编译检查，范围为 Core 和 Runtime。没有随包附带旧引擎 DLL。编辑器插件、新输入分支和目标版本的实际运行需要 Unity 6.7 核验。

在工程根目录可用 Mono 复核。

~~~sh
mcs -out:Rules.exe Assets/Harbor/Core/*.cs Tests/Rules.cs
mono Rules.exe
mcs -out:TownTests.exe Assets/Harbor/Core/*.cs Tests/TownTests.cs
mono TownTests.exe
mcs -out:TrailTests.exe Assets/Harbor/Core/Trail.cs Tests/TrailTests.cs
mono TrailTests.exe Assets/Harbor/Resources/Ohori.json
~~~

## Unity 6.7 待实测

- [ ] WIWTL → Validate Demo。验证场景、四个集章点、10 人房间状态序列化、临时世界存档及备份恢复。Console 应显示 Harbor validation passed。
- [ ] WIWTL → Play 0.1。检查三套人物、中文、右键和 Tab 镜头，测试 1280×720 与 2560×1440。
- [ ] 买或租房后进入公寓、配送、赠礼、去公园集章、次日到账、退出再进入，核对各项进度。
- [ ] 在两台 Windows 电脑试运行，再扩到 10 人。检查第 11 人拒绝、房源冲突、离线重进、全员睡觉、正常关房与意外掉线。
- [ ] Windows 构建后断网验证单人模式，实测帧率、输入、渲染材质、碰撞、安装大小和网络流量。
