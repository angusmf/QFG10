using NUnit.Framework;
using QFG10.Simulation;
using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Tests
{
    public class QFGTagTests
    {
        private GameObject _go;
        private QFGTags _tag;
        private QFGTagDefinition _goatTag;
        private QFGTagDefinition _rockTag;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject();
            _tag = _go.AddComponent<QFGTags>();
            _goatTag = ScriptableObject.CreateInstance<QFGTagDefinition>();
            _rockTag = ScriptableObject.CreateInstance<QFGTagDefinition>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_go);
            Object.DestroyImmediate(_goatTag);
            Object.DestroyImmediate(_rockTag);
        }

        [Test]
        public void HasTag_ReturnsTrue_WhenTagExists()
        {
            _tag.AddTag(_goatTag);
            Assert.IsTrue(_tag.HasTag(_goatTag));
        }

        [Test]
        public void HasTag_ReturnsFalse_WhenTagDoesNotExist()
        {
            Assert.IsFalse(_tag.HasTag(_goatTag));
        }

        [Test]
        public void AddTag_DoesNotAddDuplicate()
        {
            _tag.AddTag(_goatTag);
            _tag.AddTag(_goatTag);
            _tag.RemoveTag(_goatTag);
            Assert.IsFalse(_tag.HasTag(_goatTag));
        }

        [Test]
        public void RemoveTag_RemovesExistingTag()
        {
            _tag.AddTag(_goatTag);
            _tag.RemoveTag(_goatTag);
            Assert.IsFalse(_tag.HasTag(_goatTag));
        }

        [Test]
        public void RemoveTag_DoesNotThrow_WhenTagDoesNotExist()
        {
            Assert.DoesNotThrow(() => _tag.RemoveTag(_goatTag));
        }

        [Test]
        public void HasAnyTag_ReturnsTrue_WhenAnyTagMatches()
        {
            _tag.AddTag(_goatTag);
            Assert.IsTrue(_tag.HasAnyTag(new List<QFGTagDefinition> { _rockTag, _goatTag }));
        }

        [Test]
        public void HasAnyTag_ReturnsFalse_WhenNoTagMatches()
        {
            _tag.AddTag(_goatTag);
            Assert.IsFalse(_tag.HasAnyTag(new List<QFGTagDefinition> { _rockTag }));
        }
    }
}