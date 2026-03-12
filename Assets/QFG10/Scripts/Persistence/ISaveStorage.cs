namespace QFG10.Persistence
{
    public interface ISaveStorage
    {
        void Write(string key, string data);
        string Read(string key);
        bool Exists(string key);
        void Delete(string key);
        string[] List();
    }
}