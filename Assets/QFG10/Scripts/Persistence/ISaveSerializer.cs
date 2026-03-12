namespace QFG10.Persistence
{
    public interface ISaveSerializer
    {
        string Serialize(Newtonsoft.Json.Linq.JArray snapshot);
        Newtonsoft.Json.Linq.JArray Deserialize(string data);
    }
}