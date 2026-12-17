# 大濠公园数据与许可

© OpenStreetMap contributors · [版权和署名](https://www.openstreetmap.org/copyright) · [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/)

地图数据取自 [OSM 地图 API](https://api.openstreetmap.org/api/0.6/map?bbox=130.373,33.581,130.38,33.59)，2026-12-17 提取。大濠公园边界取自 way 23344558，大濠池使用 relation 111091 的外环 33041300 与四个岛屿内环 493424051、23303818、507524049、493424054。另选取与园区相交的 139 条步行、自行车及台阶等路径片段。

Assets/Harbor/Resources/Ohori.json 是可独立读取的衍生地理数据库，其中的 OSM 衍生数据依 ODbL 1.0 提供。使用本包中的 Tools/BuildPark.py 可从同区域 XML 重建，依赖 Python、NumPy、Shapely 和 mapbox-earcut。以 XML 路径为唯一参数，从工程根目录运行。上游地图会变化，更新后要重新验收。上述依赖只用于离线准备地图。

原点东经 130.376°、北纬 33.585°。局部东、北方向每度约 92840、110918 米。坐标以米存储，渲染到街区以北 900 米的独立区域。land、lake、road 使用交错的平面坐标和三角面索引。步道为中心线向两边各加宽约 1.75 米的设计宽度。walk 是 700 × 900 格的可行走区域，西南角为 (-270,-320)，逐行小端位序，每格约一米。stops 是四个游戏集章点。树木按固定种子生成。

湖岸、岛屿、园界与步道保留近似实际尺度。路径宽度、可通行限制、桥面、树木、标识和天气经过玩法处理，无实测海拔或 PLATEAU 建筑。住宅街区与房源是虚构场景，通过旅行切换，不能用于现实导航。当前地图不代表完整福冈市。
