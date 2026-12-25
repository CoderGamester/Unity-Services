using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

// ReSharper disable once CheckNamespace

namespace GameLovers.Services.AssetsImporter
{
	/// <summary>Describes an Addressable asset keyed by its generated integer id.</summary>
	public class AddressableConfig
	{
		public int Id;
		public string Address;
		public string Path;
		/// <summary>The suffix after the last dot in <see cref="Path"/>, or the whole path if it has no dot.</summary>
		public string AssetFileType;
		public Type AssetType;
		/// <summary>A read-only view over the label array supplied to the constructor.</summary>
		public ReadOnlyCollection<string> Labels;

		public AddressableConfig(int id, string address, string path, Type assetType, string[] labels)
		{
			Id = id;
			Address = address;
			Path = path;
			AssetFileType = path.Substring(path.LastIndexOf('.') + 1);
			AssetType = assetType;
			Labels = new ReadOnlyCollection<string>(labels);
		}

		/// <summary>
		/// Returns the scene name derived from <see cref="Address"/>.
		/// </summary>
		/// <exception cref="InvalidOperationException">
		/// Thrown when <see cref="AssetType"/> is not a scene.
		/// </exception>
		public string GetSceneName()
		{
			if (AssetType != typeof(UnityEngine.SceneManagement.Scene))
			{
				throw new InvalidOperationException($"This {nameof(AddressableConfig)} is not of a " +
													$"{typeof(UnityEngine.SceneManagement.Scene)} config type. It's of {AssetType.Name} type.");
			}

			var index = Address.LastIndexOf("/", StringComparison.Ordinal);
			var typeIndex = Address.LastIndexOf(".", StringComparison.Ordinal);

			index = index < 0 ? 0 : index + 1;
			typeIndex = typeIndex < index ? Address.Length : typeIndex;

			return Address.Substring(index, typeIndex - index);
		}
	}

	/// <summary>Compares Addressable configs by their generated integer ids.</summary>
	public class AddressableConfigComparer : IEqualityComparer<AddressableConfig>
	{
		/// <inheritdoc />
		public bool Equals(AddressableConfig x, AddressableConfig y)
		{
			return x.Id == y.Id;
		}

		/// <inheritdoc />
		public int GetHashCode(AddressableConfig config)
		{
			return config.Id;
		}
	}
}