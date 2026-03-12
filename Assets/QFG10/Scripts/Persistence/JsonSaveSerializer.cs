using Newtonsoft.Json.Linq;

namespace QFG10.Persistence
{
    public class JsonSaveSerializer : ISaveSerializer
    {
        public string Serialize(JArray snapshot)
        {
            return snapshot.ToString();
        }

        public JArray Deserialize(string data)
        {
            return JArray.Parse(data);
        }
    }
}