using System;
using GameLovers.Services.AddressableIds.Editor;
using NUnit.Framework;
using UnityEditor;

// ReSharper disable once CheckNamespace

namespace GameLoversEditor.Services.Tests
{
	[TestFixture]
	public class AddressableIdsEditorSettingsTest
	{
		// AddressableIdsEditorSettings is a ScriptableSingleton persisted to ProjectSettings/;
		// snapshot + restore so test mutations don't leak into the user's project.
		private string _originalScriptFilename;
		private string _originalNamespace;
		private string _originalAddressableLabel;

		[SetUp]
		public void SaveOriginalSettings()
		{
			_originalScriptFilename = AddressableIdsEditorSettings.instance.ScriptFilename;
			_originalNamespace = AddressableIdsEditorSettings.instance.Namespace;
			_originalAddressableLabel = AddressableIdsEditorSettings.instance.AddressableLabel;
		}

		[TearDown]
		public void RestoreOriginalSettings()
		{
			AddressableIdsEditorSettings.instance.ScriptFilename = _originalScriptFilename;
			AddressableIdsEditorSettings.instance.Namespace = _originalNamespace;
			AddressableIdsEditorSettings.instance.AddressableLabel = _originalAddressableLabel;
		}

		// ---- IsValidIdentifier ----

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidIdentifier rejects an empty identifier before touching trimmed[0].
		// RCR: AddressableIdsEditorSettings.cs IsValidIdentifier — return true from the empty branch → RED (Assert.IsFalse
		// fails). Also reddens the whitespace-only sibling. 2026-08-02
		public void IsValidIdentifier_EmptyString_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidIdentifier("", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidIdentifier uses IsNullOrWhiteSpace, so an all-whitespace identifier
		// is rejected before trimmed[0] is indexed.
		// RCR: AddressableIdsEditorSettings.cs IsValidIdentifier — weaken the guard to IsNullOrEmpty → RED
		// (IndexOutOfRangeException on trimmed[0] for "   "). 2026-08-02
		public void IsValidIdentifier_WhitespaceOnly_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidIdentifier("   ", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidIdentifier rejects a leading digit, which C# forbids in an enum
		// member name.
		// RCR: AddressableIdsEditorSettings.cs IsValidIdentifier — return true from the leading-digit branch → RED
		// ("1AddressableId" is accepted). Also reddens IsValidNamespace_SegmentStartsWithDigit. 2026-08-02
		public void IsValidIdentifier_StartsWithDigit_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidIdentifier("1AddressableId", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidIdentifier permits only letters, digits and underscore, so a dot is
		// rejected.
		// RCR: AddressableIdsEditorSettings.cs IsValidIdentifier — whitelist '.' in the character loop → RED
		// ("Addressable.Id" is accepted). 2026-08-02
		public void IsValidIdentifier_ContainsDot_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidIdentifier("Addressable.Id", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidIdentifier permits only letters, digits and underscore, so a hyphen
		// is rejected.
		// RCR: AddressableIdsEditorSettings.cs IsValidIdentifier — whitelist '-' in the character loop → RED
		// ("Addressable-Id" is accepted). 2026-08-02
		public void IsValidIdentifier_ContainsHyphen_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidIdentifier("Addressable-Id", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidIdentifier leaves `error` null on the success path.
		// RCR: AddressableIdsEditorSettings.cs IsValidIdentifier — seed `error` to "" instead of null → RED
		// (Assert.IsNull(error) fails). Also reddens the underscore-prefix sibling. 2026-08-02
		public void IsValidIdentifier_ValidDefault_ReturnsTrue()
		{
			Assert.IsTrue(AddressableIdsEditorSettings.IsValidIdentifier("AddressableId", out var error));
			Assert.IsNull(error);
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidIdentifier explicitly allows underscore alongside letters and digits.
		// RCR: AddressableIdsEditorSettings.cs IsValidIdentifier — drop the `c != '_'` exemption → RED ("_AddressableId"
		// is rejected). 2026-08-02
		public void IsValidIdentifier_UnderscorePrefix_ReturnsTrue()
		{
			Assert.IsTrue(AddressableIdsEditorSettings.IsValidIdentifier("_AddressableId", out var error));
			Assert.IsNull(error);
		}

		// ---- IsValidNamespace ----

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidNamespace rejects an empty namespace before splitting on '.'.
		// RCR: AddressableIdsEditorSettings.cs IsValidNamespace — return true from the empty branch → RED (Assert.IsFalse
		// fails). Also reddens the whitespace-only sibling. 2026-08-02
		public void IsValidNamespace_EmptyString_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidNamespace("", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		public void IsValidNamespace_WhitespaceOnly_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidNamespace("   ", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidNamespace rejects an empty segment, which is what a trailing dot
		// produces.
		// RCR: AddressableIdsEditorSettings.cs IsValidNamespace — return true from the empty-segment branch → RED
		// ("Game.Ids." is accepted). Also reddens the consecutive-dots sibling. 2026-08-02
		public void IsValidNamespace_TrailingDot_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidNamespace("Game.Ids.", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		public void IsValidNamespace_ConsecutiveDots_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidNamespace("Game..Ids", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidNamespace validates each dot-separated segment through
		// IsValidIdentifier.
		// RCR: AddressableIdsEditorSettings.cs IsValidNamespace — return true from the invalid-segment branch → RED
		// ("Game.1Ids" is accepted). 2026-08-02
		public void IsValidNamespace_SegmentStartsWithDigit_ReturnsFalse()
		{
			Assert.IsFalse(AddressableIdsEditorSettings.IsValidNamespace("Game.1Ids", out var error));
			Assert.IsFalse(string.IsNullOrEmpty(error));
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.IsValidNamespace accepts a well-formed dot-separated namespace.
		// RCR: AddressableIdsEditorSettings.cs IsValidNamespace — return false from the success path → RED ("Game.Ids" is
		// rejected). Also reddens the single-segment and deep-hierarchy siblings. 2026-08-02
		public void IsValidNamespace_ValidDefault_ReturnsTrue()
		{
			Assert.IsTrue(AddressableIdsEditorSettings.IsValidNamespace("Game.Ids", out var error));
			Assert.IsNull(error);
		}

		[Test]
		public void IsValidNamespace_SingleSegment_ReturnsTrue()
		{
			Assert.IsTrue(AddressableIdsEditorSettings.IsValidNamespace("Game", out var error));
			Assert.IsNull(error);
		}

		[Test]
		public void IsValidNamespace_DeepHierarchy_ReturnsTrue()
		{
			Assert.IsTrue(AddressableIdsEditorSettings.IsValidNamespace("Com.GameLovers.Game.Ids", out var error));
			Assert.IsNull(error);
		}

		// ---- Setter normalization ----

		[Test]
		// ADMIT: AddressableIdsEditorSettings.ScriptFilename's setter trims surrounding whitespace and substitutes the
		// default for null.
		// RCR: AddressableIdsEditorSettings.cs ScriptFilename setter — drop the `.Trim()` → RED (the padded value is
		// stored verbatim, AreEqual("CustomFilename", …) fails). 2026-08-02
		public void ScriptFilename_SetterNormalizesAndPersists()
		{
			AddressableIdsEditorSettings.instance.ScriptFilename = "  CustomFilename  ";

			Assert.AreEqual("CustomFilename", AddressableIdsEditorSettings.instance.ScriptFilename);

			AddressableIdsEditorSettings.instance.ScriptFilename = null;

			Assert.AreEqual("AddressableId", AddressableIdsEditorSettings.instance.ScriptFilename);
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.Namespace's setter trims surrounding whitespace and substitutes the default
		// for null.
		// RCR: AddressableIdsEditorSettings.cs Namespace setter — drop the `.Trim()` → RED (the padded value is stored
		// verbatim). 2026-08-02
		public void Namespace_SetterNormalizesAndPersists()
		{
			AddressableIdsEditorSettings.instance.Namespace = "  Custom.Namespace  ";

			Assert.AreEqual("Custom.Namespace", AddressableIdsEditorSettings.instance.Namespace);

			AddressableIdsEditorSettings.instance.Namespace = null;

			Assert.AreEqual("Game.Ids", AddressableIdsEditorSettings.instance.Namespace);
		}

		[Test]
		// ADMIT: AddressableIdsEditorSettings.AddressableLabel's setter trims surrounding whitespace and maps null to the
		// empty filter.
		// RCR: AddressableIdsEditorSettings.cs AddressableLabel setter — drop the `.Trim()` → RED ("  custom-label  " is
		// stored verbatim). 2026-08-02
		public void AddressableLabel_SetterNormalizesAndPersists()
		{
			AddressableIdsEditorSettings.instance.AddressableLabel = "  custom-label  ";

			Assert.AreEqual("custom-label", AddressableIdsEditorSettings.instance.AddressableLabel);

			AddressableIdsEditorSettings.instance.AddressableLabel = null;

			Assert.AreEqual(string.Empty, AddressableIdsEditorSettings.instance.AddressableLabel);
		}

		[Test]
		// ADMIT: Generation counts fall back to legacy counts and prefer configured arrays when present.
		// RCR: AddressableIdsEditorSettings.cs LastGenerationIdCount — restore the stored-count-only reader
		// → RED (legacy count 5 survived when the snapshot contained 2 addresses). 2026-12-25
		public void LastGenerationCounts_LegacyAndFullSnapshots_UseAvailableSnapshot()
		{
			var settings = AddressableIdsEditorSettings.instance;
			using var serialized = new SerializedObject(settings);
			var idCount = serialized.FindProperty("_lastGenerationIdCount");
			var labelCount = serialized.FindProperty("_lastGenerationLabelCount");
			var addresses = serialized.FindProperty("_lastGenerationAddresses");
			var labels = serialized.FindProperty("_lastGenerationLabels");
			var originalIdCount = idCount.intValue;
			var originalLabelCount = labelCount.intValue;
			var originalAddresses = ReadStrings(addresses);
			var originalLabels = ReadStrings(labels);
			try
			{
				idCount.intValue = 5;
				labelCount.intValue = 4;
				WriteStrings(addresses, Array.Empty<string>());
				WriteStrings(labels, Array.Empty<string>());
				serialized.ApplyModifiedPropertiesWithoutUndo();
				Assert.AreEqual(5, settings.LastGenerationIdCount);
				Assert.AreEqual(4, settings.LastGenerationLabelCount);

				WriteStrings(addresses, new[] { "first", "second" });
				WriteStrings(labels, new[] { "generated" });
				serialized.ApplyModifiedPropertiesWithoutUndo();
				Assert.AreEqual(2, settings.LastGenerationIdCount);
				Assert.AreEqual(1, settings.LastGenerationLabelCount);
			}
			finally
			{
				idCount.intValue = originalIdCount;
				labelCount.intValue = originalLabelCount;
				WriteStrings(addresses, originalAddresses);
				WriteStrings(labels, originalLabels);
				serialized.ApplyModifiedPropertiesWithoutUndo();
			}
		}

		private static string[] ReadStrings(SerializedProperty property)
		{
			var values = new string[property.arraySize];
			for (int index = 0; index < values.Length; index++)
			{
				values[index] = property.GetArrayElementAtIndex(index).stringValue;
			}

			return values;
		}

		private static void WriteStrings(SerializedProperty property, string[] values)
		{
			property.arraySize = values.Length;
			for (int index = 0; index < values.Length; index++)
			{
				property.GetArrayElementAtIndex(index).stringValue = values[index];
			}
		}
	}
}
