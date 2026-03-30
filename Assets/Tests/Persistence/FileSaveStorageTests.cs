using System.IO;
using NUnit.Framework;
using QFG10.Persistence;

namespace QFG10.Tests
{
    public class FileSaveStorageTests
    {
        private string _tempDir;
        private FileSaveStorage _storage;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            _storage = new FileSaveStorage(_tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, true);
        }

        [Test]
        public void Write_Read_RoundTrip()
        {
            _storage.Write("save_a.json", "hello world");
            Assert.AreEqual("hello world", _storage.Read("save_a.json"));
        }

        [Test]
        public void Exists_ReturnsFalse_ForMissingKey()
        {
            Assert.IsFalse(_storage.Exists("missing.json"));
        }

        [Test]
        public void Exists_ReturnsTrue_AfterWrite()
        {
            _storage.Write("save_a.json", "data");
            Assert.IsTrue(_storage.Exists("save_a.json"));
        }

        [Test]
        public void Delete_RemovesFile()
        {
            _storage.Write("save_a.json", "data");
            _storage.Delete("save_a.json");
            Assert.IsFalse(_storage.Exists("save_a.json"));
        }

        [Test]
        public void List_ReturnsFilesInAlphabeticalOrder()
        {
            _storage.Write("save_b.json", "b");
            _storage.Write("save_a.json", "a");
            _storage.Write("save_c.json", "c");
            var keys = _storage.List();
            Assert.AreEqual(3, keys.Length);
            StringAssert.EndsWith("save_a.json", keys[0]);
            StringAssert.EndsWith("save_b.json", keys[1]);
            StringAssert.EndsWith("save_c.json", keys[2]);
        }

        [Test]
        public void List_ReturnsEmpty_WhenNoFiles()
        {
            var keys = _storage.List();
            Assert.AreEqual(0, keys.Length);
        }

        [Test]
        public void CreatesDirectory_IfNotExists()
        {
            var subDir = Path.Combine(_tempDir, "nested");
            new FileSaveStorage(subDir);
            Assert.IsTrue(Directory.Exists(subDir));
        }
    }
}
