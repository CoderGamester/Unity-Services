# GameLovers Services

Small, composable Unity 6 services for installation, messaging, ticking, coroutines, pooling, persistence, RNG, time, commands, versioning, and Addressables workflows.

[![Unity](https://img.shields.io/badge/Unity-6000.0%20%7C%206000.3%20%7C%206000.7-blue.svg)](https://unity.com/download)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE.md)
[![Version](https://img.shields.io/github/v/tag/CoderGamester/Unity-Services?label=version)](CHANGELOG.md)

## When to use it

Use Services when you want independently selectable application services without adopting a full DI container. Use a scoped DI solution when you require hierarchical lifetimes or broad constructor injection. The package is pipeline-neutral.

## Unity compatibility

| Item | Current policy |
| --- | --- |
| Minimum Unity version | `6000.0` |
| Reference streams | `6000.0.x`, `6000.3.x`, `6000.7.x` |
| Reference editors | `6000.0.87f1`, `6000.3.31f1`, `6000.7.1f1` |
| Render pipeline | Pipeline-neutral |
| Validation status | Compatibility target; fresh matrix artifacts are required for a validated claim. |

## Install

Use the 2.2.1 tag after publication. Unity does not resolve Git dependencies transitively. Add the required Git packages explicitly; Addressables, GameData, and UniTask are package-wide dependencies, including when you only use messaging. Addressables and the performance test framework resolve from the Unity registry.

```json
{
  "dependencies": {
    "com.gamelovers.gamedata": "https://github.com/CoderGamester/Unity-GameData.git#1.1.0",
    "com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask#2.5.11",
    "com.unity.modules.audio": "1.0.0",
    "com.gamelovers.services": "https://github.com/CoderGamester/Unity-Services.git#master"
  }
}
```

This example follows the release branch. To pin an exact version, replace `master` with a tag from [GitHub Releases](https://github.com/CoderGamester/Unity-Services/releases).

## First success

Save this example as `MessageExample.cs` and attach it to an active GameObject. Enter Play Mode to see
`Score is 5` in the Console.

```csharp
using GameLovers.Services;
using UnityEngine;

public sealed class MessageExample : MonoBehaviour
{
    private readonly MessageBrokerService _broker = new MessageBrokerService();

    private void OnEnable()
    {
        _broker.Subscribe<ScoreChanged>(OnScoreChanged);
        _broker.Publish(new ScoreChanged { Score = 5 });
    }

    private void OnDisable()
    {
        _broker.Unsubscribe<ScoreChanged>(this);
    }

    private void OnScoreChanged(ScoreChanged message)
    {
        Debug.Log($"Score is {message.Score}");
    }

    private struct ScoreChanged : IMessage
    {
        public int Score;
    }
}
```

Use [MainInstaller](docs/main-installer.md) when multiple parts of your project need to resolve the same service.

## Services at a glance

| Area | Key API |
| --- | --- |
| Installation | `MainInstaller` for one global interface; `Installer` for multi-interface binding |
| Messaging | `IMessageBrokerService` pub/sub with explicit unsubscribe ownership |
| Frame work | `ITickService` and `ICoroutineService` |
| Pools | `IPoolService` and object-pool lifecycle hooks |
| State | `IDataService`, `ITimeService`, `IRngService`, commands, and version data |
| Assets | `IAssetLoader`, `ISceneLoader`, and `AssetResolverService` |

Data storage is appropriate for small, non-secret local state. `DataService` persists through `PlayerPrefs` by default; pass `FileDataStorage` for atomic file saves, `BrowserLocalDataStorage` for WebGL saves that survive new builds, and an optional key prefix to scope saves per profile. See [Data Service](docs/data-service.md#storage-backends). Addressables handles must be released by the owner that acquired them; loading and instantiating have different release paths.

For Asset Resolver sample code, call `AddConfigs` through `IAssetAdderService` rather than the concrete resolver, and reference GameData directly from any asmdef that uses its public types.

## Samples, docs, and support

| Sample | Focus |
| --- | --- |
| [Services Playground](Samples~/ServicesPlayground/README.md) | Foundation services in a ready-made scene |
| [Asset Resolver](Samples~/AssetResolver/README.md) | Typed Addressables asset lookup and importer tooling |

Both samples require the Input System package. Services Playground also needs the built-in Physics module
(`com.unity.modules.physics` 1.0.0) for its pool demo. Import TMP Essential Resources before opening either scene.

Read [docs](docs/README.md), [CHANGELOG.md](CHANGELOG.md), and [MIGRATION.md](MIGRATION.md). Report issues at [Unity-Services](https://github.com/CoderGamester/Unity-Services/issues).
