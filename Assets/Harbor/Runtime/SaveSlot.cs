using System;
using System.IO;
using UnityEngine;

namespace Harbor
{
    public sealed class SaveSlot
    {
        readonly string path;
        public SaveSlot(string folder) => path = Path.Combine(folder,"harbor-v1.json");
        public bool Exists => File.Exists(path) || File.Exists(path+".bak");

        public void Save(Life life)
        {
            if (!life.State.Valid(life.Area)) throw new InvalidDataException();
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path+".tmp",JsonUtility.ToJson(life.State,true));
            if (File.Exists(path)) File.Replace(path+".tmp",path,path+".bak");
            else File.Move(path+".tmp",path);
        }

        public Life Load(District area, out bool fromBackup)
        {
            foreach (var candidate in new[] { path, path+".bak" })
            {
                if (!File.Exists(candidate)) continue;
                try
                {
                    var data = JsonUtility.FromJson<Resident>(File.ReadAllText(candidate));
                    fromBackup = candidate != path;
                    return new Life(area,data);
                }
                catch (ArgumentException) { continue; }
                catch (IOException) { continue; }
            }
            throw new InvalidDataException("没有有效存档");
        }
    }
}
