# Native managed plugin

**STATIC** · K/native.md and docs/native-modding.md, Discovery and registration. Phoenix ModManager.LoadPlugins scans the top level of the selected version folder for `plugin_*.dll`, applies client plugin confirmation, discovers FortressCraftMod subclasses, attaches them to the manager's object and calls Register. Here “native” describes the game's own loader for managed C# assemblies.

**CODE** · S/QuestAssistant.cs lines 5–21. InferSSD.QuestAssistant derives from FortressCraftMod. Its `public override ModRegistrationData Register()` checks `!Application.isBatchMode && overlay == null`, attaches UIOverlay via gameObject.AddComponent, logs `[QuestAssistant] UI Toolkit v0.1.2 registered` in that branch and returns `new ModRegistrationData()` even when skipped. OnEnable and OnDisable forward enabled state. OnDestroy destroys only the overlay. The guard limits duplicates per plugin instance. An absent second log alone says little about repeat calls.

**OBSERVED** · K/native.md records local loading and subscribed Workshop registration. docs/native-modding.md records v0.1.1 registration and three rows, plus owner-confirmed v0.1.2 HUD pixels. The v0.1.2 log text above comes from code. These are distinct pieces of evidence for discovery, execution and display.

**STATIC** · ModRegistrationData also supports entity handlers by string or standard enum, RegisterEntityUI, mob, item-action and suit-upgrade handlers and RegisterOreGeneration. RegisterServerComms pairs server write with client read, RegisterClientComms pairs client write with server read. See K/native.md, machines.md and data.md. This is a partial inventory. No demonstrated GI callback or multiplayer guarantee follows.

## Ultra GI entry contract · PLAN

Start with an empty registration result and one owned client observer. Keep Register independent of scenes, GPU allocation, UI, world saves and network handlers. Skip graphics in batch/headless mode. Check duplicate hosts as well as repeated calls. Never destroy or mark the shared manager persistent.

BepInEx adds another startup and dependency path to a working loader. A missing shader variant or disabled HDRP feature would still need a rendering solution. Only reconsider if a named required operation fails through the native route, with a minimal reproduction, exact build, inspected alternatives and supervisor review. No injection or installation is authorized.

See [manifest and paths](BUILD_AND_DEPLOY.md) and [world transitions](UNITY_LIFECYCLE.md).

**LIVE 0.4** · Phoenix 1.00d registered once per world entry after the welcome message. No startup Register. Disable occurred in LoadingMenu before MainMenu. A new component registered on reentry. Both shutdown summaries reported hooks=0. See [session evidence](../STAGE_0_4_LIVE_VERIFICATION.md).
