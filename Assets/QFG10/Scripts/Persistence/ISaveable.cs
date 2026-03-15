using Newtonsoft.Json.Linq;

namespace QFG10.Persistence
{
    public interface ISaveable
    {
        string SaveKey { get; }
        string PrefabKey { get; }
        JObject Save();
        void Load(JObject data);
    }
}