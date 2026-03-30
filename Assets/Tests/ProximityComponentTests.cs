using NUnit.Framework;
using QFG10.Simulation;
using UnityEngine;

namespace QFG10.Tests
{
    public class ProximityComponentTests
    {
        private GameObject _go;
        private ProximityComponent _proximity;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject();
            _proximity = _go.AddComponent<ProximityComponent>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_go);
        }

        [Test]
        public void IsInRange_ReturnsTrue_WhenWithinDefaultRange()
        {
            _go.transform.position = Vector3.zero;
            Assert.IsTrue(_proximity.IsInRange(new Vector2(4f, 0f)));
        }

        [Test]
        public void IsInRange_ReturnsFalse_WhenOutsideDefaultRange()
        {
            _go.transform.position = Vector3.zero;
            Assert.IsFalse(_proximity.IsInRange(new Vector2(6f, 0f)));
        }

        [Test]
        public void IsInRange_ReturnsTrue_WhenAtExactRange()
        {
            _go.transform.position = Vector3.zero;
            Assert.IsTrue(_proximity.IsInRange(new Vector2(5f, 0f)));
        }

        [Test]
        public void SetRange_ChangesInteractionRange()
        {
            _go.transform.position = Vector3.zero;
            _proximity.SetRange(2f);
            Assert.IsFalse(_proximity.IsInRange(new Vector2(3f, 0f)));
            Assert.IsTrue(_proximity.IsInRange(new Vector2(1f, 0f)));
        }

        [Test]
        public void IsInRange_AccountsForObjectPosition()
        {
            _go.transform.position = new Vector3(10f, 0f, 0f);
            Assert.IsTrue(_proximity.IsInRange(new Vector2(12f, 0f)));
            Assert.IsFalse(_proximity.IsInRange(new Vector2(0f, 0f)));
        }
    }
}
