using GameLovers.Services;
using NUnit.Framework;
using UnityEngine;

// ReSharper disable once CheckNamespace

namespace GameLoversEditor.Services.Tests
{
	[TestFixture]
	public class VersionServicesSyncLoadTest
	{
		[SetUp]
		[TearDown]
		public void ResetStaticState() => VersionServices.ResetVersionData();

		[Test]
		// ADMIT: The first version metadata access loads the resource before bootstrap has run.
		// RCR: VersionServices.cs method:VersionServices.EnsureLoaded — change `if (_loaded) return; LoadVersionData();`
		// to `if (_loaded) return;` → RED (the internal version falls back to Application.version). 2026-12-24
		public void AccessBeforeLoad_ReturnsVersionMetadataFromResources()
		{
			var expected = ReadVersionResource();

			AssertVersionMetadata(expected);
		}

		[Test]
		// ADMIT: An explicit synchronous load replaces previously cached version metadata.
		// RCR: VersionServices.cs method:VersionServices.LoadVersionData — change `ApplyResourceAsset(textAsset, asyncContext: false);`
		// to `// ApplyResourceAsset(textAsset, asyncContext: false);` → RED (internal version still contains cached:).
		// The lazy-access test also failed because it uses the same loader. 2026-12-24
		public void LoadVersionData_WithExistingCache_ReplacesItWithResourceMetadata()
		{
			var expected = ReadVersionResource();
			var previous = new VersionServices.VersionData { BuildNumber = $"cached:{expected.BuildNumber}" };

			ApplyVersionData(previous);
			Assert.AreEqual(previous.BuildNumber, VersionServices.BuildNumber, "Precondition: observable cache differs from the resource.");

			VersionServices.LoadVersionData();

			AssertVersionMetadata(expected);
		}

		[Test]
		// ADMIT: VersionServices.Branch surfaces the loaded VersionData.BranchName instead of the not-loaded fallback.
		// RCR: VersionServices.cs Branch — always return string.Empty → RED (expected the fixture branch). 2026-12-23
		public void Branch_AfterApplyingVersionData_ReturnsBranchName()
		{
			const string BranchName = "version-test-branch";
			ApplyVersionData(new VersionServices.VersionData { BranchName = BranchName });

			Assert.AreEqual(BranchName, VersionServices.Branch);
		}

		[Test]
		// ADMIT: VersionServices.Commit surfaces the loaded VersionData.CommitHash instead of the not-loaded fallback.
		// RCR: VersionServices.cs Commit — always return string.Empty → RED (expected the fixture hash). 2026-12-23
		public void Commit_AfterApplyingVersionData_ReturnsCommitHash()
		{
			const string CommitHash = "ab12cd3";
			ApplyVersionData(new VersionServices.VersionData { CommitHash = CommitHash });

			Assert.AreEqual(CommitHash, VersionServices.Commit);
		}

		[Test]
		// ADMIT: VersionServices.VersionExternal must forward Application.version verbatim, with no dependency on the
		// version-data resource having been loaded.
		// RCR: VersionServices.cs VersionExternal — `=> string.Empty;` → RED (AreEqual reports the project version
		// against ""). Unique: VersionInternal has its own fallback path and its own tests. 2026-08-04
		public void VersionExternal_AlwaysAccessible_WithoutLoad()
		{
			Assert.AreEqual(Application.version, VersionServices.VersionExternal);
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

		private static void AssertVersionMetadata(VersionServices.VersionData expected)
		{
			Assert.AreEqual(VersionServices.FormatInternalVersion(expected), VersionServices.VersionInternal);
			Assert.AreEqual(expected.BranchName, VersionServices.Branch);
			Assert.AreEqual(expected.CommitHash, VersionServices.Commit);
			Assert.AreEqual(expected.BuildNumber, VersionServices.BuildNumber);
		}

		private static void ApplyVersionData(VersionServices.VersionData versionData)
		{
			var textAsset = new TextAsset(JsonUtility.ToJson(versionData));
			try
			{
				VersionServices.ApplyTextAsset(textAsset, asyncContext: false);
			}
			finally
			{
				Object.DestroyImmediate(textAsset);
			}
		}
	}
}
