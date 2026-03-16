using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using QFG10.Simulation;
using System.Collections.Generic;

namespace QFG10.Tests
{
    public class PushRuleSetTests
    {
        private GameObject _pusherGo;
        private GameObject _pusheeGo;
        private QFGTag _pusherTag;
        private QFGTag _pusheeTag;
        private PushRuleSet _ruleSet;

        [SetUp]
        public void SetUp()
        {
            _pusherGo = new GameObject();
            _pusheeGo = new GameObject();
            _pusherTag = _pusherGo.AddComponent<QFGTag>();
            _pusheeTag = _pusheeGo.AddComponent<QFGTag>();
            _ruleSet = ScriptableObject.CreateInstance<PushRuleSet>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_pusherGo);
            Object.DestroyImmediate(_pusheeGo);
            Object.DestroyImmediate(_ruleSet);
        }

        [Test]
        public void GetMatchingRule_ReturnsRule_WhenTagsMatch()
        {
            _pusherTag.AddTag("goat");
            _pusheeTag.AddTag("rock");

            _ruleSet.rules.Add(new PushRule
            {
                pusherTags = new List<string> { "goat" },
                pusheeTags = new List<string> { "rock" },
                transferRatio = 1f
            });

            var rule = _ruleSet.GetMatchingRule(_pusherTag, _pusheeTag);
            Assert.IsNotNull(rule);
        }

        [Test]
        public void GetMatchingRule_ReturnsNull_WhenNoTagsMatch()
        {
            _pusherTag.AddTag("goat");
            _pusheeTag.AddTag("rock");

            _ruleSet.rules.Add(new PushRule
            {
                pusherTags = new List<string> { "fairy" },
                pusheeTags = new List<string> { "rock" },
                transferRatio = 1f
            });

            var rule = _ruleSet.GetMatchingRule(_pusherTag, _pusheeTag);
            Assert.IsNull(rule);
        }

        [Test]
        public void GetMatchingRule_ReturnsNull_WhenPusherIsNull()
        {
            _ruleSet.rules.Add(new PushRule
            {
                pusherTags = new List<string> { "goat" },
                pusheeTags = new List<string> { "rock" },
                transferRatio = 1f
            });

            var rule = _ruleSet.GetMatchingRule(null, _pusheeTag);
            Assert.IsNull(rule);
        }

        [Test]
        public void GetMatchingRule_ReturnsNull_WhenPusheeIsNull()
        {
            _ruleSet.rules.Add(new PushRule
            {
                pusherTags = new List<string> { "goat" },
                pusheeTags = new List<string> { "rock" },
                transferRatio = 1f
            });

            var rule = _ruleSet.GetMatchingRule(_pusherTag, null);
            Assert.IsNull(rule);
        }

        [Test]
        public void GetMatchingRule_IsNotSymmetric()
        {
            _pusherTag.AddTag("goat");
            _pusheeTag.AddTag("rock");

            _ruleSet.rules.Add(new PushRule
            {
                pusherTags = new List<string> { "goat" },
                pusheeTags = new List<string> { "rock" },
                transferRatio = 1f
            });

            // goat can push rock
            Assert.IsNotNull(_ruleSet.GetMatchingRule(_pusherTag, _pusheeTag));
            // rock cannot push goat
            Assert.IsNull(_ruleSet.GetMatchingRule(_pusheeTag, _pusherTag));
        }

        [Test]
        public void GetMatchingRule_ReturnsFirstMatchingRule()
        {
            _pusherTag.AddTag("goat");
            _pusheeTag.AddTag("rock");

            _ruleSet.rules.Add(new PushRule
            {
                pusherTags = new List<string> { "goat" },
                pusheeTags = new List<string> { "rock" },
                transferRatio = 0.5f
            });

            _ruleSet.rules.Add(new PushRule
            {
                pusherTags = new List<string> { "goat" },
                pusheeTags = new List<string> { "rock" },
                transferRatio = 1f
            });

            var rule = _ruleSet.GetMatchingRule(_pusherTag, _pusheeTag);
            Assert.AreEqual(0.5f, rule.transferRatio);
        }

        [Test]
        public void GetMatchingRule_MatchesAnyPusherTag()
        {
            _pusherTag.AddTag("animal");
            _pusheeTag.AddTag("rock");

            _ruleSet.rules.Add(new PushRule
            {
                pusherTags = new List<string> { "goat", "animal" },
                pusheeTags = new List<string> { "rock" },
                transferRatio = 1f
            });

            Assert.IsNotNull(_ruleSet.GetMatchingRule(_pusherTag, _pusheeTag));
        }

        [Test]
        public void GetMatchingRule_MatchesAnyPusheeTag()
        {
            _pusherTag.AddTag("goat");
            _pusheeTag.AddTag("heavy");

            _ruleSet.rules.Add(new PushRule
            {
                pusherTags = new List<string> { "goat" },
                pusheeTags = new List<string> { "rock", "heavy" },
                transferRatio = 1f
            });

            Assert.IsNotNull(_ruleSet.GetMatchingRule(_pusherTag, _pusheeTag));
        }
    }
}