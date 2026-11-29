using System.Globalization;

namespace CharmGlowingJar.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class FireflyLightText
	{
		internal static string Describe(float radiusMetres, float cooldownSeconds)
		{
			string found = $"new valuables within {Number(radiusMetres)} m flash on your screen.";
			return cooldownSeconds > 0f
				? $"Every {Number(cooldownSeconds)} s, " + found
				: "New " + found.Substring(4);
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
