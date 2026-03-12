using System;
using System.IO;
using UnityEngine;

namespace QFG10.Persistence
{
    public class FileSaveStorage : ISaveStorage
    {
        private readonly string _directory;

        public FileSaveStorage(string directory)
        {
            _directory = directory;
            Directory.CreateDirectory(_directory);
        }

        public void Write(string key, string data)
        {
            File.WriteAllText(GetPath(key), data);
        }

        public string Read(string key)
        {
            return File.ReadAllText(GetPath(key));
        }

        public bool Exists(string key)
        {
            return File.Exists(GetPath(key));
        }

        public void Delete(string key)
        {
            File.Delete(GetPath(key));
        }

        public string[] List()
        {
            var files = Directory.GetFiles(_directory, "save_*.json");
            Array.Sort(files);
            return files;
        }

        private string GetPath(string key)
        {
            return Path.Combine(_directory, key);
        }
    }
}