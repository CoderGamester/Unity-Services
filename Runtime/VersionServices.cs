using System;
using System.Threading.Tasks;
using UnityEngine;

// ReSharper disable once CheckNamespace

namespace GameLovers.Services
{
	/// <summary>
	/// Service to manage the version of the application
	/// </summary>
	/// <remarks>
	/// Supports comparing the installed version with another version.
	/// </remarks>
	public static class VersionServices
	{
		public const string VersionDataFilename = "version-data";

		/// <summary>
		/// The shape of the <c>version-data</c> Resources text asset written by the editor's
		/// versioning pass and parsed on load.
		/// </summary>
		[Serializable]
		public struct VersionData
		{
			public string CommitHash;
			public string BranchName;
			/// <summary>Identifies store and development builds as <c>prod</c> and <c>dev</c>.</summary>
			public string BuildType;
			/// <summary>The build identifier stored as text.</summary>
			public string BuildNumber;
		}

		/// <summary>
		/// Official application version only (M.m.p)
		/// </summary>
		public static string VersionExternal => Application.version;

		/// <summary>
		/// Internal version (M.m.p-b.branch.commit). Lazy-loads on first access if the
		/// <see cref="Bootstrap"/> hook has not yet fired (see remarks on <see cref="Bootstrap"/>);
		/// falls back to <see cref="Application.version"/> when the <c>version-data</c> Resource is
		/// missing or fails to parse.
		/// </summary>
		public static string VersionInternal
		{
			get
			{
				EnsureLoaded();
				return _loaded ? FormatInternalVersion(_versionData) : Application.version;
			}
		}

		/// <summary>
		/// Name of the git branch that this app was built from. Lazy-loads on first access; returns
		/// <see cref="string.Empty"/> when the <c>version-data</c> Resource is missing.
		/// </summary>
		public static string Branch
		{
			get
			{
				EnsureLoaded();
				return _loaded ? _versionData.BranchName : string.Empty;
			}
		}

		/// <summary>
		/// Short hash of the commit this app was built from. Lazy-loads on first access; returns
		/// <see cref="string.Empty"/> when the <c>version-data</c> Resource is missing.
		/// </summary>
		public static string Commit
		{
			get
			{
				EnsureLoaded();
				return _loaded ? _versionData.CommitHash : string.Empty;
			}
		}

		/// <summary>
		/// Build number for this build of the app. Lazy-loads on first access; returns
		/// <see cref="string.Empty"/> when the <c>version-data</c> Resource is missing.
		/// </summary>
		public static string BuildNumber
		{
			get
			{
				EnsureLoaded();
				return _loaded ? _versionData.BuildNumber : string.Empty;
			}
		}

		private static VersionData _versionData;
		private static bool _loaded;

		/// <summary>
		/// Load the internal version string from resources synchronously. Auto-invoked by
		/// <see cref="Bootstrap"/> at <see cref="RuntimeInitializeLoadType.SubsystemRegistration"/>;
		/// safe to call directly for explicit pre-warming. Idempotent — short-circuits via
		/// <see cref="EnsureLoaded"/>'s caller when version data is already loaded. Intended for
		/// tiny payloads (the default <c>version-data.txt</c> is a few hundred bytes); use
		/// <see cref="LoadVersionDataAsync"/> if <see cref="VersionData"/> is extended with large
		/// blobs that would noticeably stall the main thread.
		/// </summary>
		public static void LoadVersionData()
		{
			try
			{
				var textAsset = Resources.Load<TextAsset>(VersionDataFilename);

				ApplyResourceAsset(textAsset, asyncContext: false);
			}
			catch (Exception e)
			{
				Debug.LogError($"Error loading version data: {e.Message}");
				_loaded = false;
			}
		}

		/// <summary>
		/// Load the internal version string from resources async. The synchronous
		/// <see cref="LoadVersionData"/> is auto-invoked at
		/// <see cref="RuntimeInitializeLoadType.SubsystemRegistration"/>, so callers only need this
		/// async variant when explicitly pre-warming off the main thread or when
		/// <see cref="VersionData"/> has been extended with large blobs that would noticeably stall
		/// the main thread.
		/// </summary>
		public static async Task LoadVersionDataAsync()
		{
			try
			{
				var source = new TaskCompletionSource<TextAsset>();
				var request = Resources.LoadAsync<TextAsset>(VersionDataFilename);

				request.completed += _ => source.SetResult(request.asset as TextAsset);

				var textAsset = await source.Task;

				ApplyResourceAsset(textAsset, asyncContext: true);
			}
			catch (Exception e)
			{
				Debug.LogError($"Error loading version data: {e.Message}");
				_loaded = false;
			}
		}

		/// <summary>
		/// Requests to check if the provided version is newer compared to the local app version
		/// </summary>
		public static bool IsOutdatedVersion(string version)
		{
			var appVersion = VersionExternal.Split('.');
			var otherVersion = version.Split('.');

			var majorApp = int.Parse(appVersion[0]);
			var majorOther = int.Parse(otherVersion[0]);

			var minorApp = int.Parse(appVersion[1]);
			var minorOther = int.Parse(otherVersion[1]);

			var patchApp = int.Parse(appVersion[2]);
			var patchOther = int.Parse(otherVersion[2]);

			if (majorApp != majorOther)
			{
				return majorOther > majorApp;
			}

			if (minorApp != minorOther)
			{
				return minorOther > minorApp;
			}

			return patchOther > patchApp;
		}

		/// <summary>
		/// Formats VersionData into the long internal version string for the app.
		/// </summary>
		public static string FormatInternalVersion(VersionData data)
		{
			var version = $"{Application.version}-{data.BuildNumber}.{data.BranchName}.{data.CommitHash}";

			if (!string.IsNullOrEmpty(data.BuildType))
			{
				version += $".{data.BuildType}";
			}

			return version;
		}

		/// <summary>Parses version data from a caller-owned text asset.</summary>
		internal static void ApplyTextAsset(TextAsset textAsset, bool asyncContext)
		{
			if (!textAsset)
			{
				Debug.LogError($"Could not {(asyncContext ? "async " : string.Empty)}load version data from Resources.");
				_loaded = false;
				return;
			}

			_versionData = JsonUtility.FromJson<VersionData>(textAsset.text);
			_loaded = true;
		}

		internal static void ResetVersionData()
		{
			_versionData = default;
			_loaded = false;
		}

		// SubsystemRegistration ordering across assemblies is undefined, so a sibling SDK reading VersionInternal
		// may still beat this; the accessors' EnsureLoaded fallback is what actually closes that race.
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Bootstrap()
		{
			LoadVersionData();
		}

		private static void ApplyResourceAsset(TextAsset textAsset, bool asyncContext)
		{
			try
			{
				ApplyTextAsset(textAsset, asyncContext);
			}
			finally
			{
				if (textAsset)
				{
					Resources.UnloadAsset(textAsset);
				}
			}
		}

		private static void EnsureLoaded()
		{
			if (_loaded) return;

			LoadVersionData();
		}
	}
}
