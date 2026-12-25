using System.Collections.Generic;
using GameLovers.GameData;
using GameLovers.Services.AssetsImporter;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AddressableAssets;

// ReSharper disable once CheckNamespace

namespace GameLoversEditor.Services.Tests
{
	[TestFixture]
	public class AssetConfigsScriptableObjectTest
	{
		private class TestAssetConfigs : AssetConfigsScriptableObject<int, Sprite> { }

		[Test]
		// ADMIT: ConfigsDictionary must expose the asset reference stored for each configured key.
		// RCR: AssetConfigsScriptableObject.cs BuildLookup — remove `dictionary.Add(entry.Key, entry.Value);`
		// → RED (Count is 0, expected 2). 2026-12-25
		public void ConfigsDictionary_PopulatedList_ReturnsEveryAsset()
		{
			var so = ScriptableObject.CreateInstance<TestAssetConfigs>();

			var refA = new AssetReference();
			var refB = new AssetReference();
			so.Configs = new List<Pair<int, AssetReference>>
			{
				new Pair<int, AssetReference>(1, refA),
				new Pair<int, AssetReference>(2, refB)
			};

			so.OnAfterDeserialize();

			Assert.IsNotNull(so.ConfigsDictionary);
			Assert.AreEqual(2, so.ConfigsDictionary.Count);
			Assert.AreSame(refA, so.ConfigsDictionary[1]);
			Assert.AreSame(refB, so.ConfigsDictionary[2]);

			Object.DestroyImmediate(so);
		}

		[TestCase(false)]
		[TestCase(true)]
		// ADMIT: Asset config lookups must follow the list after repopulating or replacing it.
		// RCR: AssetConfigsScriptableObject.cs ConfigsDictionary — restore the deserialization-only snapshot
		// → RED in both cases (lookup returned the original AssetReference). 2026-12-25
		public void ConfigsDictionary_ListChanges_ReturnsCurrentAsset(bool replaceList)
		{
			var asset = ScriptableObject.CreateInstance<TestAssetConfigs>();
			try
			{
				var original = new AssetReference();
				var replacement = new AssetReference();
				var entry = new Pair<int, AssetReference>(1, replacement);
				asset.Configs = new List<Pair<int, AssetReference>> { new Pair<int, AssetReference>(1, original) };
				asset.OnAfterDeserialize();
				Assert.AreSame(original, asset.ConfigsDictionary[1]);

				if (replaceList)
				{
					asset.Configs = new List<Pair<int, AssetReference>> { entry };
				}
				else
				{
					asset.Configs.Clear();
					asset.Configs.Add(entry);
				}

				Assert.AreSame(replacement, asset.ConfigsDictionary[1]);
			}
			finally
			{
				Object.DestroyImmediate(asset);
			}
		}

	}
}
