using System.Collections.Generic;
using Mirror;
using NUnit.Framework;
using QFG10.Simulation.Characters.Interactions;

namespace QFG10.Tests
{
    public class ClickHandlerCoordinatorTests
    {
        private class StubHandler : IClickHandler
        {
            public bool ReturnValue { get; set; }
            public int CallCount { get; private set; }

            public StubHandler(bool returnValue) => ReturnValue = returnValue;

            public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
            {
                CallCount++;
                return ReturnValue;
            }
        }

        [Test]
        public void Handle_CallsFirstHandler()
        {
            var h1 = new StubHandler(false);
            var h2 = new StubHandler(false);
            var coordinator = new ClickHandlerCoordinator(new List<IClickHandler> { h1, h2 });

            coordinator.Handle(null, null);

            Assert.AreEqual(1, h1.CallCount);
        }

        [Test]
        public void Handle_StopsChain_WhenHandlerReturnsTrue()
        {
            var h1 = new StubHandler(true);
            var h2 = new StubHandler(false);
            var coordinator = new ClickHandlerCoordinator(new List<IClickHandler> { h1, h2 });

            coordinator.Handle(null, null);

            Assert.AreEqual(1, h1.CallCount);
            Assert.AreEqual(0, h2.CallCount);
        }

        [Test]
        public void Handle_ContinuesChain_WhenHandlerReturnsFalse()
        {
            var h1 = new StubHandler(false);
            var h2 = new StubHandler(false);
            var coordinator = new ClickHandlerCoordinator(new List<IClickHandler> { h1, h2 });

            coordinator.Handle(null, null);

            Assert.AreEqual(1, h1.CallCount);
            Assert.AreEqual(1, h2.CallCount);
        }

        [Test]
        public void Handle_SecondHandlerHandles_WhenFirstReturnsFalse()
        {
            var h1 = new StubHandler(false);
            var h2 = new StubHandler(true);
            var h3 = new StubHandler(false);
            var coordinator = new ClickHandlerCoordinator(new List<IClickHandler> { h1, h2, h3 });

            coordinator.Handle(null, null);

            Assert.AreEqual(1, h1.CallCount);
            Assert.AreEqual(1, h2.CallCount);
            Assert.AreEqual(0, h3.CallCount);
        }

        [Test]
        public void Handle_EmptyHandlerList_DoesNotThrow()
        {
            var coordinator = new ClickHandlerCoordinator(new List<IClickHandler>());
            Assert.DoesNotThrow(() => coordinator.Handle(null, null));
        }
    }
}
