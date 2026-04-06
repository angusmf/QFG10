using NUnit.Framework;
using QFG10.Simulation;
using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Tests
{
    public class PushRuleSetTests
    {
        private GameObject _pusherGo;
        private GameObject _pusheeGo;
        private QFGTags _pusherTag;
        private QFGTags _pusheeTag;
        private PushRuleSet _ruleSet;
        private QFGTagDefinition _goatTag;
        private QFGTagDefinition _rockTag;
        private QFGTagDefinition _fairyTag;
        private QFGTagDefinition _animalTag;
        private QFGTagDefinition _heavyTag;

        [SetUp]
        public void SetUp()
        {
            _pusherGo = new GameObject();
            _pusheeGo = new GameObject();
            _pusherTag = _pusherGo.AddComponent<QFGTags>();
            _pusheeTag = _pusheeGo.AddComponent<QFGTags>();
            _ruleSet = ScriptableObject.CreateInstance<PushRuleSet>();
            _goatTag = ScriptableObject.CreateInstance<QFGTagDefinition>();
            _rockTag = ScriptableObject.CreateInstance<QFGTagDefinition>();
            _fairyTag = ScriptableObject.CreateInstance<QFGTagDefinition>();
            _animalTag = ScriptableObject.CreateInstance<QFGTagDefinition>();
            _heavyTag = ScriptableObject.CreateInstance<QFGTagDefinition>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_pusherGo);
            Object.DestroyImmediate(_pusheeGo);
            Object.DestroyImmediate(_ruleSet);
            Object.DestroyImmediate(_goatTag);
            Object.DestroyImmediate(_rockTag);
            Object.DestroyImmediate(_fairyTag);
            Object.DestroyImmediate(_animalTag);
            Object.DestroyImmediate(_heavyTag);
        }

        [Test]
        public void GetMatchingRule_ReturnsRule_WhenTagsMatch()
        {
            _pusherTag.AddTag(_goatTag);
            _pusheeTag.AddTag(_rockTag);

            _ruleSet.rules.Add(new PushRule
            {
                name = "Goat pushes rock",
                pusherTags = new List<QFGTagDefinition> { _goatTag },
                pusheeTags = new List<QFGTagDefinition> { _rockTag },
                transferRatio = 1f
            });

            Assert.IsNotNull(_ruleSet.GetMatchingRule(_pusherTag, _pusheeTag));
        }

        [Test]
        public void GetMatchingRule_ReturnsNull_WhenNoTagsMatch()
        {
            _pusherTag.AddTag(_goatTag);
            _pusheeTag.AddTag(_rockTag);

            _ruleSet.rules.Add(new PushRule
            {
                name = "Fairy pushes rock",
                pusherTags = new List<QFGTagDefinition> { _fairyTag },
                pusheeTags = new List<QFGTagDefinition> { _rockTag },
                transferRatio = 1f
            });

            Assert.IsNull(_ruleSet.GetMatchingRule(_pusherTag, _pusheeTag));
        }

        [Test]
        public void GetMatchingRule_ReturnsNull_WhenPusherIsNull()
        {
            _ruleSet.rules.Add(new PushRule
            {
                name = "Goat pushes rock",
                pusherTags = new List<QFGTagDefinition> { _goatTag },
                pusheeTags = new List<QFGTagDefinition> { _rockTag },
                transferRatio = 1f
            });

            Assert.IsNull(_ruleSet.GetMatchingRule(null, _pusheeTag));
        }

        [Test]
        public void GetMatchingRule_ReturnsNull_WhenPusheeIsNull()
        {
            _ruleSet.rules.Add(new PushRule
            {
                name = "Goat pushes rock",
                pusherTags = new List<QFGTagDefinition> { _goatTag },
                pusheeTags = new List<QFGTagDefinition> { _rockTag },
                transferRatio = 1f
            });

            Assert.IsNull(_ruleSet.GetMatchingRule(_pusherTag, null));
        }

        [Test]
        public void GetMatchingRule_IsNotSymmetric()
        {
            _pusherTag.AddTag(_goatTag);
            _pusheeTag.AddTag(_rockTag);

            _ruleSet.rules.Add(new PushRule
            {
                name = "Goat pushes rock",
                pusherTags = new List<QFGTagDefinition> { _goatTag },
                pusheeTags = new List<QFGTagDefinition> { _rockTag },
                transferRatio = 1f
            });

            Assert.IsNotNull(_ruleSet.GetMatchingRule(_pusherTag, _pusheeTag));
            Assert.IsNull(_ruleSet.GetMatchingRule(_pusheeTag, _pusherTag));
        }

        [Test]
        public void GetMatchingRule_ReturnsFirstMatchingRule()
        {
            _pusherTag.AddTag(_goatTag);
            _pusheeTag.AddTag(_rockTag);

            _ruleSet.rules.Add(new PushRule
            {
                name = "Goat pushes rock weakly",
                pusherTags = new List<QFGTagDefinition> { _goatTag },
                pusheeTags = new List<QFGTagDefinition> { _rockTag },
                transferRatio = 0.5f
            });

            _ruleSet.rules.Add(new PushRule
            {
                name = "Goat pushes rock strongly",
                pusherTags = new List<QFGTagDefinition> { _goatTag },
                pusheeTags = new List<QFGTagDefinition> { _rockTag },
                transferRatio = 1f
            });

            var rule = _ruleSet.GetMatchingRule(_pusherTag, _pusheeTag);
            Assert.AreEqual(0.5f, rule.transferRatio);
        }

        [Test]
        public void GetMatchingRule_MatchesAnyPusherTag()
        {
            _pusherTag.AddTag(_animalTag);
            _pusheeTag.AddTag(_rockTag);

            _ruleSet.rules.Add(new PushRule
            {
                name = "Animal pushes rock",
                pusherTags = new List<QFGTagDefinition> { _goatTag, _animalTag },
                pusheeTags = new List<QFGTagDefinition> { _rockTag },
                transferRatio = 1f
            });

            Assert.IsNotNull(_ruleSet.GetMatchingRule(_pusherTag, _pusheeTag));
        }

        [Test]
        public void GetMatchingRule_MatchesAnyPusheeTag()
        {
            _pusherTag.AddTag(_goatTag);
            _pusheeTag.AddTag(_heavyTag);

            _ruleSet.rules.Add(new PushRule
            {
                name = "Goat pushes heavy",
                pusherTags = new List<QFGTagDefinition> { _goatTag },
                pusheeTags = new List<QFGTagDefinition> { _rockTag, _heavyTag },
                transferRatio = 1f
            });

            Assert.IsNotNull(_ruleSet.GetMatchingRule(_pusherTag, _pusheeTag));
        }
    }
}