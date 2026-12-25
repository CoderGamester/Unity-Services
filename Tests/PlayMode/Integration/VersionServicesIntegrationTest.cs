using System.Collections;
using GameLovers.Services;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// ReSharper disable once CheckNamespace

namespace GameLoversEditor.Services.Tests
{
	public class VersionServicesIntegrationTest
	{
		[TearDown]
		public void ResetStaticState() => VersionServices.ResetVersionData();

		[UnityTest]
		// ADMIT: The async resource load replaces previously cached version metadata.
		// RCR: VersionServices.cs method:VersionServices.LoadVersionDataAsync — change `ApplyResourceAsset(textAsset, asyncContext: true);`
		// to `// ApplyResourceAsset(textAsset, asyncContext: true);` → RED (the internal version still contains cached:). 2026-12-24
		public IEnumerator LoadVersionDataAsync_WithExistingCache_ReplacesItWithResourceMetadata()
		{
			var expected = ReadVersionResource();
			var previous = new VersionServices.VersionData { BuildNumber = $"cached:{expected.BuildNumber}" };
			var textAsset = new TextAsset(JsonUtility.ToJson(previous));
			try
			{
				VersionServices.ApplyTextAsset(textAsset, asyncContext: false);
			}
			finally
			{
				Object.DestroyImmediate(textAsset);
			}
			Assert.AreEqual(previous.BuildNumber, VersionServices.BuildNumber, "Precondition: observable cache differs from the resource.");

			var task = VersionServices.LoadVersionDataAsync();
			while (!task.IsCompleted)
			{
				yield return null;
			}
			task.GetAwaiter().GetResult();

			Assert.AreEqual(VersionServices.FormatInternalVersion(expected), VersionServices.VersionInternal);
			Assert.AreEqual(expected.BranchName, VersionServices.Branch);
			Assert.AreEqual(expected.CommitHash, VersionServices.Commit);
			Assert.AreEqual(expected.BuildNumber, VersionServices.BuildNumber);
		}

		private static VersionServices.VersionData ReadVersionResource()
		{
			var resource = Resources.Load<TextAsset>(VersionServices.VersionDataFilename);
			Assert.IsNotNull(resource, "The host must provide the version-data resource.");
			try
			{
				return JsonUtility.FromJson<VersionServices.VersionData>(resource.text);
			}
			finally
			{
				Resources.UnloadAsset(resource);
			}
		}
	}
}
