# Asset Loading & Import

[← Back to index](README.md)

Addressables-based asset loading, typed by id and asset type, with optional editor-time import pipeline.

**Namespaces:**
- `AssetResolverService`, `IAssetResolverService`, `IAssetAdderService` → `GameLovers.Services`
- `IAssetLoader`, `ISceneLoader`, `AddressablesAssetLoader`, `AssetConfigsScriptableObject`, `AssetLoaderUtils`, `AssetReferenceScene`, `AddressableConfig` → `GameLovers.Services.AssetsImporter`
- Editor types (`AssetsImporter`, `AssetsToolImporter`, `AssetsConfigsImporter<>`, `AddressableIdsGenerator`) → `GameLovers.Services.AssetsImporter.Editor`

**Key Points:**
- Assets must be registered via `AddConfigs`, `AddAssets`, or `AddAsset` before calling `RequestAsset` or `LoadSceneAsync<TId>` — throws `MissingMemberException` otherwise
- `AddressablesAssetLoader` implements both `IAssetLoader` and `ISceneLoader`
- `AssetConfigsScriptableObject<TId,TAsset>` inherits `AssetConfigsScriptableObjectBase<TId, AssetReference>` (not `<TId, TAsset>`) — the weak-link Addressables pattern; `TAsset` is captured only as `AssetType`
- Release assets returned by `LoadAssetAsync<T>` with `UnloadAsset`. Release prefab instances returned by `InstantiateAsync` with `Addressables.ReleaseInstance`, which also destroys the instance.

Load by Addressables key when you already know the address:

```csharp
using GameLovers.Services.AssetsImporter;
using UnityEngine;
using UnityEngine.AddressableAssets;

var loader = new AddressablesAssetLoader();
var texture = await loader.LoadAssetAsync<Texture2D>("Textures/hero_avatar");
loader.UnloadAsset(texture);

var instance = await loader.InstantiateAsync("Prefabs/Player", parent: null, instantiateInWorldSpace: false);
Addressables.ReleaseInstance(instance);
```

Use the Asset Resolver sample's `SpriteConfigs` asset to look up a sprite by ID:

```csharp
using GameLovers.Services;
using GameLovers.Services.Samples.AssetResolver;
using UnityEngine;

IAssetAdderService resolver = new AssetResolverService();
resolver.AddConfigs(spriteConfigs);
try
{
    var hero = await resolver.RequestAsset<SpriteId, Sprite>(SpriteId.Hero, instantiate: false);
    Debug.Log(hero.name);
}
finally
{
    resolver.UnloadAssets<SpriteId, Sprite>(clearReferences: true);
}
```

In the upcoming release, `LoadAllAssets<SpriteId, Sprite>()` reuses handles already loaded by the same resolver.
Unload the resolved group when its owner finishes using it.

## Asset Import Pipeline (Editor)

Editor tools live under `Tools → GameLovers → Assets Importer` and `Tools → GameLovers → Addressable Ids`.

```csharp
// Implement a custom importer for a new asset type
// TId must satisfy where TId : Enum
public class EnemySpritesImporter : AssetsConfigsImporter<EnemyId, Sprite, EnemySpriteConfig>
{
    // Asset names matched against enum value names by default.
    // Override IdPattern to customise name matching.
}
```

The `TId` type parameter on `AssetsConfigsImporter<TId,TAsset,TScriptableObject>` must be an enum — non-enum types will not compile.

## Error Reference

| Call | Exception | Condition |
|------|-----------|-----------|
| `RequestAsset<TId,TAsset>()` | `MissingMemberException` | Asset not registered via `AddAssets`/`AddConfigs` |
| `LoadSceneAsync<TId>()` | `MissingMemberException` | Scene not registered via `AddAssets`/`AddConfigs` |
