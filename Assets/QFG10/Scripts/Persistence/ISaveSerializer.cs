using Newtonsoft.Json.Linq;

namespace QFG10.Persistence
{
    public interface ISaveSerializer
    {
        string Serialize(JArray snapshot);
        JArray Deserialize(string data);
    }
}