using NUnit.Framework;
using UnityEngine;
using QFG10.Simulation;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace QFG10.Tests
{
    public class QFGTagTests
    {
        private GameObject _go;
        private QFGTag _tag;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject();
            _tag = _go.AddComponent<QFGTag>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_go);
        }

        [Test]
        public void HasTag_ReturnsTrue_WhenTagExists()
        {
            _tag.AddTag("goat");
            Assert.IsTrue(_tag.HasTag("goat"));
        }

        [Test]
        public void HasTag_ReturnsFalse_WhenTagDoesNotExist()
        {
            Assert.IsFalse(_tag.HasTag("goat"));
        }

        [Test]
        public void AddTag_DoesNotAddDuplicate()
        {
            _tag.AddTag("goat");
            _tag.AddTag("goat");
            Assert.IsTrue(_tag.HasTag("goat"));
            // verify only one entry by removing and checking it's gone
            _tag.RemoveTag("goat");
            Assert.IsFalse(_tag.HasTag("goat"));
        }

        [Test]
        public void RemoveTag_RemovesExistingTag()
        {
            _tag.AddTag("goat");
            _tag.RemoveTag("goat");
            Assert.IsFalse(_tag.HasTag("goat"));
        }

        [Test]
        public void RemoveTag_DoesNotThrow_WhenTagDoesNotExist()
        {
            Assert.DoesNotThrow(() => _tag.RemoveTag("goat"));
        }

        [Test]
        public void HasAnyTag_ReturnsTrue_WhenAnyTagMatches()
        {
            _tag.AddTag("goat");
            Assert.IsTrue(_tag.HasAnyTag(new List<string> { "rock", "goat", "fairy" }));
        }

        [Test]
        public void HasAnyTag_ReturnsFalse_WhenNoTagMatches()
        {
            _tag.AddTag("goat");
            Assert.IsFalse(_tag.HasAnyTag(new List<string> { "rock", "fairy" }));
        }
    }
}