using System.Collections.Generic;
using System.Linq;
using QFG10.Persistence;

namespace QFG10.Tests
{
    public class InMemorySaveStorage : ISaveStorage
    {
        private readonly Dictionary<string, string> _store = new();

        public void Write(string key, string data) => _store[key] = data;
        public string Read(string key) => _store[key];
        public bool Exists(string key) => _store.ContainsKey(key);
        public void Delete(string key) => _store.Remove(key);
        public string[] List() => _store.Keys.OrderBy(k => k).ToArray();
    }
}