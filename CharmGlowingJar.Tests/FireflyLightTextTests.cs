using CharmGlowingJar.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmGlowingJar.Tests
{
	[TestClass]
	public class FireflyLightTextTests
	{
		[TestMethod]
		public void Describe_UsesTheSettingsInForce1()
		{
			Assert.AreEqual(
				"Every 8 s, new valuables within 15 m flash on your screen.",
				FireflyLightText.Describe(15f, 8f));
		}

		[TestMethod]
		public void Describe_UsesTheSettingsInForce2()
		{
			Assert.AreEqual(
				"New valuables within 15 m flash on your screen.",
				FireflyLightText.Describe(15f, 0f));
		}
	}
}
