using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using QFG10.Persistence;

namespace QFG10.Tests
{
    public class SaveManagerTests
    {
        private SaveManager _saveManager;
        private InMemorySaveStorage _storage;
        private JsonSaveSerializer _serializer;

        [SetUp]
        public void SetUp()
        {
            // reset singleton between tests
            SaveManager.ResetInstance();
            _saveManager = SaveManager.Instance;
            _storage = new InMemorySaveStorage();
            _serializer = new JsonSaveSerializer();
            _saveManager.Initialize(null, _serializer, _storage);
        }

        [Test]
        public void Register_AddsToSaveables()
        {
            var saveable = new StubSaveable("obj1:StubSaveable", null);
            _saveManager.Register(saveable);
            _saveManager.SaveGame("test.json");

            var saved = _serializer.Deserialize(_storage.Read("test.json"));
            Assert.AreEqual(1, saved.Count);
            Assert.AreEqual("obj1:StubSaveable", saved[0]["saveKey"].Value<string>());
        }

        [Test]
        public void Unregister_RemovesFromSaveables()
        {
            var saveable = new StubSaveable("obj1:StubSaveable", null);
            _saveManager.Register(saveable);
            _saveManager.Unregister(saveable);
            _saveManager.SaveGame("test.json");

            var saved = _serializer.Deserialize(_storage.Read("test.json"));
            Assert.AreEqual(0, saved.Count);
        }

        [Test]
        public void SaveGame_WritesStateCorrectly()
        {
            var saveable = new StubSaveable("obj1:StubSaveable", null);
            saveable.SetState("foo", "bar");
            _saveManager.Register(saveable);
            _saveManager.SaveGame("test.json");

            var saved = _serializer.Deserialize(_storage.Read("test.json"));
            Assert.AreEqual("bar", saved[0]["state"]["foo"].Value<string>());
        }

        [Test]
        public void RestoreState_LoadsStateCorrectly()
        {
            var saveable = new StubSaveable("obj1:StubSaveable", null);
            saveable.SetState("foo", "bar");
            _saveManager.Register(saveable);
            _saveManager.SaveGame("test.json");

            // change state after save
            saveable.SetState("foo", "changed");

            var snapshot = _serializer.Deserialize(_storage.Read("test.json"));
            _saveManager.RestoreState(snapshot);

            Assert.AreEqual("bar", saveable.GetState("foo"));
        }

        [Test]
        public void SaveGame_MultipleComponents_WritesAllEntries()
        {
            var saveable1 = new StubSaveable("obj1:Controller", null);
            var saveable2 = new StubSaveable("obj1:AbilityFlipNetwork", null);
            _saveManager.Register(saveable1);
            _saveManager.Register(saveable2);
            _saveManager.SaveGame("test.json");

            var saved = _serializer.Deserialize(_storage.Read("test.json"));
            Assert.AreEqual(2, saved.Count);
        }

        [Test]
        public void RestoreState_UnknownSaveKey_DoesNotThrow()
        {
            var snapshot = new JArray
            {
                new JObject
                {
                    ["saveKey"] = "unknown:Component",
                    ["prefabKey"] = null,
                    ["state"] = new JObject()
                }
            };

            Assert.DoesNotThrow(() => _saveManager.RestoreState(snapshot));
        }
    }

    public class JsonSaveSerializerTests
    {
        [Test]
        public void Serialize_Deserialize_RoundTrip()
        {
            var serializer = new JsonSaveSerializer();
            var snapshot = new JArray
            {
                new JObject { ["saveKey"] = "obj1:Controller", ["state"] = new JObject { ["x"] = 1.5f } }
            };

            var serialized = serializer.Serialize(snapshot);
            var deserialized = serializer.Deserialize(serialized);

            Assert.AreEqual(1, deserialized.Count);
            Assert.AreEqual(1.5f, deserialized[0]["state"]["x"].Value<float>());
        }
    }

    public class InMemorySaveStorageTests
    {
        [Test]
        public void Write_Read_RoundTrip()
        {
            var storage = new InMemorySaveStorage();
            storage.Write("test.json", "hello");
            Assert.AreEqual("hello", storage.Read("test.json"));
        }

        [Test]
        public void Exists_ReturnsFalseForMissingKey()
        {
            var storage = new InMemorySaveStorage();
            Assert.IsFalse(storage.Exists("missing.json"));
        }

        [Test]
        public void Delete_RemovesKey()
        {
            var storage = new InMemorySaveStorage();
            storage.Write("test.json", "hello");
            storage.Delete("test.json");
            Assert.IsFalse(storage.Exists("test.json"));
        }

        [Test]
        public void List_ReturnsAllKeys()
        {
            var storage = new InMemorySaveStorage();
            storage.Write("save_a.json", "a");
            storage.Write("save_b.json", "b");
            var keys = storage.List();
            Assert.AreEqual(2, keys.Length);
        }
    }
}