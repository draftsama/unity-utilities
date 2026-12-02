using NUnit.Framework;

namespace Modules.Utilities.Tests
{
    public class DiscoveryBeaconTests
    {
        [Test]
        public void A_beacon_with_the_same_tag_gives_its_port()
        {
            Assert.IsTrue(DiscoveryBeacon.TryRead(DiscoveryBeacon.Format("SS-1a2b3c4d", 54321), "SS-1a2b3c4d", out var port));
            Assert.AreEqual(54321, port);
        }

        [TestCase("SS-1a2b3c4d5|54321")]
        [TestCase("SS-1a2b|54321")]
        [TestCase("ss-1a2b3c4d|54321")]
        [TestCase("SS-1a2b3c4d")]
        public void A_beacon_whose_tag_only_shares_a_prefix_or_differs_in_case_is_ignored(string text)
        {
            Assert.IsFalse(DiscoveryBeacon.TryRead(text, "SS-1a2b3c4d", out _));
        }

        [TestCase("SS-1a2b3c4d|0")]
        [TestCase("SS-1a2b3c4d|70000")]
        [TestCase("SS-1a2b3c4d|-5")]
        [TestCase("SS-1a2b3c4d|54321|x")]
        [TestCase("SS-1a2b3c4d|")]
        public void A_beacon_without_a_usable_port_is_ignored(string text)
        {
            Assert.IsFalse(DiscoveryBeacon.TryRead(text, "SS-1a2b3c4d", out _));
        }
    }
}
