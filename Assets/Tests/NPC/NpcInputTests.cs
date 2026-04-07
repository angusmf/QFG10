using NUnit.Framework;
using QFG10.Input;
using UnityEngine;

namespace QFG10.Tests
{
    public class NpcInputTests
    {
        [Test]
        public void DefaultValues_AreZeroAndFalse()
        {
            var input = new NpcInput(null);
            Assert.AreEqual(Vector2.zero, input.Movement);
            Assert.IsFalse(input.JumpWasPressed);
            Assert.IsFalse(input.JumpIsHeld);
            Assert.IsFalse(input.JumpWasReleased);
        }

        [Test]
        public void SetMovement_UpdatesMovement()
        {
            var input = new NpcInput(null);
            input.SetMovement(new Vector2(1f, 0f));
            Assert.AreEqual(new Vector2(1f, 0f), input.Movement);
        }

        [Test]
        public void SetJumpPressed_SetsJumpWasPressed()
        {
            var input = new NpcInput(null);
            input.SetJumpPressed();
            Assert.IsTrue(input.JumpWasPressed);
        }

        [Test]
        public void SetJumpHeld_SetsJumpIsHeld()
        {
            var input = new NpcInput(null);
            input.SetJumpHeld();
            Assert.IsTrue(input.JumpIsHeld);
        }

        [Test]
        public void SetJumpReleased_SetsJumpWasReleased()
        {
            var input = new NpcInput(null);
            input.SetJumpReleased();
            Assert.IsTrue(input.JumpWasReleased);
        }

        [Test]
        public void Movement_CanBeSetDirectly()
        {
            var input = new NpcInput(null);
            input.Movement = new Vector2(-1f, 0.5f);
            Assert.AreEqual(new Vector2(-1f, 0.5f), input.Movement);
        }
    }
}
