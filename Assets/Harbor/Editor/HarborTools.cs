using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Harbor.Editor
{
    public static class HarborTools
    {
        const string Scene = "Assets/Harbor/Scenes/Lakeside.unity";
        const string Settings = "Assets/Harbor/Settings";
        const string Pipeline = Settings + "/HarborURP.asset";
        const string Renderer = Settings + "/HarborRenderer.asset";

        [MenuItem("WIWTL/Play 0.1")]
        public static void QuickPlay()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Configure();
            EditorSceneManager.OpenScene(Scene);
            EditorApplication.isPlaying=true;
        }

        [MenuItem("WIWTL/Open Demo")]
        public static void Open()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Configure();
            EditorSceneManager.OpenScene(Scene);
        }

        [MenuItem("WIWTL/Configure URP")]
        public static void Configure()
        {
            if (!AssetDatabase.IsValidFolder(Settings))
                AssetDatabase.CreateFolder("Assets/Harbor","Settings");
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Pipeline);
            if (pipeline == null)
            {
                var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Renderer);
                if (renderer == null)
                {
                    renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                    AssetDatabase.CreateAsset(renderer,Renderer);
                }
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline,Pipeline);
            }
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            PlayerSettings.productName = "Where You Want To Live";
            PlayerSettings.companyName = "HarborPrototype";
            PlayerSettings.bundleVersion = "0.1.0";
            const string matPath="Assets/Harbor/Resources/WalkLit.mat";
            if (!AssetDatabase.LoadAssetAtPath<Material>(matPath))
            {
                var lit=Shader.Find("Universal Render Pipeline/Lit");
                if(!lit) throw new InvalidOperationException("Missing URP Lit shader");
                AssetDatabase.CreateAsset(new Material(lit),matPath);
            }
            AssetDatabase.SaveAssets();
            Validate();
        }

        [MenuItem("WIWTL/Validate Demo")]
        public static void Validate()
        {
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene))
                throw new InvalidDataException(Scene);
            var district = JsonUtility.FromJson<District>(Resources.Load<TextAsset>("Lakeside").text);
            if (district == null || !district.Valid) throw new InvalidDataException("Lakeside.json");
            string temp = Path.Combine(Application.temporaryCachePath,"test-"+Guid.NewGuid());
            try
            {
                var park=JsonUtility.FromJson<ParkData>(Resources.Load<TextAsset>("Ohori").text);
                if(park==null||park.stops.Length!=8)throw new InvalidDataException("Ohori");
                for(int i=0;i<8;i+=2)if(!park.Walkable(park.stops[i],park.stops[i+1]))throw new InvalidDataException("Park stamp location");
                var sample=new Simulation(new Record(),park.Walkable,park.stops);
                var owner=sample.Join("owner",new Profile());
                for(int i=0;i<9;i++)sample.Join("guest"+i,new Profile());
                if(sample.T.Count!=10 || sample.Join("extra",new Profile())!=null)throw new InvalidDataException("Occupancy");
                var copy=JsonUtility.FromJson<Packet>(JsonUtility.ToJson(new Packet{state=sample.T,id=1}));
                if(copy.state.Count!=10||copy.state.Find(copy.id).money!=300000)throw new InvalidDataException("Room snapshot");
                var file=Path.Combine(temp,"world.json");
                Room.WriteRecord(file,sample.file);
                sample.Act(owner,"rent",1);
                Room.WriteRecord(file,sample.file);
                if(Room.Restore(file).town.Find(1).money!=232000)throw new InvalidDataException("World persistence");
                File.WriteAllText(file,"{}");
                if(Room.Restore(file).town.Find(1).money!=300000)throw new InvalidDataException("World backup");
                var slot = new SaveSlot(temp);
                var life = Life.Begin(district,"测试",60,district.monthlyRent + district.fruitPrice);
                life.Interact(Place.Home);
                slot.Save(life);
                life.Interact(Place.Market);
                slot.Save(life);
                var fresh = slot.Load(district,out bool backup);
                if (backup || fresh.State.yen != 0 || fresh.State.fruit != 1)
                    throw new InvalidDataException("Save roundtrip failed");
                File.WriteAllText(Path.Combine(temp,"harbor-v1.json"),"{}");
                var previous = slot.Load(district,out backup);
                if (!backup || previous.State.yen != district.fruitPrice)
                    throw new InvalidDataException("Backup recovery failed");
            }
            finally { if (Directory.Exists(temp)) Directory.Delete(temp,true); }
            Debug.Log("Harbor validation passed");
        }

        [MenuItem("WIWTL/Build Windows")]
        public static void BuildWindows()
        {
            Configure();
            Directory.CreateDirectory("Builds/Windows");
            var report = BuildPipeline.BuildPlayer(new[] {Scene},"Builds/Windows/Harbor.exe",
                BuildTarget.StandaloneWindows64,BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Windows build failed. See Editor.log.");
        }
    }
}
