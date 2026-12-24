/* Auto-generated static search index for local file:// and GitHub Pages docs. */
window.DOCS_INDEX = [
	{
		"title": "Modules",
		"page": "Overview",
		"href": "./index.html#modules",
		"summary": ""
	},
	{
		"title": "Installation",
		"page": "Overview",
		"href": "./index.html#installation",
		"summary": "Clone stationeers-modkit beside your mod repository (or pass -p:StationeersModKitDir=/path/to/stationeers-modkit):"
	},
	{
		"title": "Quick start",
		"page": "Overview",
		"href": "./index.html#quick-start",
		"summary": ""
	},
	{
		"title": "ModLifecycle",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Per-mod callback registry covering seven Harmony hooks (WorldManager.ClearWorld, Prefab.Clear…"
	},
	{
		"title": "void OnClearWorld(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers callback for WorldManager.ClearWorld postfix."
	},
	{
		"title": "void OnClearPrefabs(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers callback for Prefab.Clear postfix."
	},
	{
		"title": "void OnPrefabsLoaded(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers callback for Prefab.OnPrefabsLoaded."
	},
	{
		"title": "void OnBeforeLoadDataFiles(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers callback for WorldManager.BeforeLoadDataFiles prefix."
	},
	{
		"title": "void OnAfterLoadDataFiles(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers callback for WorldManager.AfterLoadDataFiles postfix."
	},
	{
		"title": "void OnBeforePopulateInputPrefabs(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers callback for InputPrefabs.PopulateList prefix."
	},
	{
		"title": "void OnInputPrefabsPopulated(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers callback for InputPrefabs.PopulateList postfix."
	},
	{
		"title": "void OnBeforeStationpediaInitialize(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers callback for Stationpedia.Initialize prefix."
	},
	{
		"title": "void OnShutdown(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers shutdown callback (called from plugin OnDestroy)."
	},
	{
		"title": "void RunClearWorld(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Invokes world-clear callbacks."
	},
	{
		"title": "void RunClearPrefabs(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Invokes prefab-clear callbacks."
	},
	{
		"title": "void RunPrefabsLoaded(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Invokes prefabs-loaded callbacks."
	},
	{
		"title": "void RunBeforeLoadDataFiles(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Invokes before-load-data-files callbacks."
	},
	{
		"title": "void RunAfterLoadDataFiles(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Invokes after-load-data-files callbacks."
	},
	{
		"title": "void RunBeforePopulateInputPrefabs(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Invokes before-populate-input-prefabs callbacks."
	},
	{
		"title": "void RunInputPrefabsPopulated(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Invokes input-prefabs-populated callbacks."
	},
	{
		"title": "void RunBeforeStationpediaInitialize(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Invokes before-stationpedia-initialize callbacks."
	},
	{
		"title": "void RunShutdown(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Invokes shutdown callbacks in reverse order."
	},
	{
		"title": "void Patch(Harmony harmony, Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Throws ArgumentNullException if harmony is null. Patches all seven Harmony hooks (WorldManager.ClearWorld…"
	},
	{
		"title": "void Clear()",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Clears all callbacks and detaches this instance from Harmony dispatch, unpatching the applied Harmony hooks and…"
	},
	{
		"title": "Wiring example",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#mod-lifecycle-example",
		"summary": ""
	},
	{
		"title": "ThingLifetime",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Alive guards for Thing and UnityEngine.Object, camera visibility culling, float sanitisation, and UTC ISO-8601 build…"
	},
	{
		"title": "bool IsAlive(this Thing thing)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "true when thing != null && !thing.BeingDestroyed. Catches destroyed Unity objects and mid-teardown Things."
	},
	{
		"title": "bool IsAlive(this UnityEngine.Object obj)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "true when obj != null (invokes Unity's overloaded equality operator for destroyed native objects)."
	},
	{
		"title": "bool IsAlive(object obj)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Reflection-safe alive check: non-null, live UnityEngine.Object, and not Thing.BeingDestroyed."
	},
	{
		"title": "bool TryFindAlive<T>(long referenceId, out T thing) where T : Thing",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Resolves via Thing.Find<T>(referenceId); true only if referenceId != 0 and alive."
	},
	{
		"title": "bool IsVisibleToCamera(this Thing thing, float maxDistance = 48f)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "true if alive, unoccluded, within maxDistance metres of Camera.main, and either within 3 metres or roughly in front of…"
	},
	{
		"title": "float SanitizeFloat(float value, float fallback, float min, float max)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Returns fallback on NaN or infinity; otherwise clamps to inclusive [min, max] (swaps bounds if max < min)."
	},
	{
		"title": "DateTime ParseBuildTime(string isoTimestamp)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Parses UTC ISO-8601 via CultureInfo.InvariantCulture and DateTimeStyles.RoundtripKind. Returns DateTime.MinValue if…"
	},
	{
		"title": "string FormatLocalBuildTime(string isoTimestamp)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Parses via ParseBuildTime and formats in local time using ISO-8601 round-trip format (\"o\")."
	},
	{
		"title": "Usage examples",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#thing-lifetime-examples",
		"summary": ""
	},
	{
		"title": "SingletonHost<T>",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#singleton-host",
		"summary": "Lazy MonoBehaviour singleton hosted on a DontDestroyOnLoad GameObject."
	},
	{
		"title": "SingletonHost(string objectName, HideFlags hideFlags = HideFlags.None)",
		"page": "Lifecycle & Lifetime · SingletonHost<T>",
		"href": "./lifecycle.html#singleton-host",
		"summary": "Configures host GameObject name (defaults to typeof(T).Name if null/empty) and optional hideFlags."
	},
	{
		"title": "T Instance { get; }",
		"page": "Lifecycle & Lifetime · SingletonHost<T>",
		"href": "./lifecycle.html#singleton-host",
		"summary": "Live host instance, or null if uncreated or destroyed."
	},
	{
		"title": "bool IsAlive { get; }",
		"page": "Lifecycle & Lifetime · SingletonHost<T>",
		"href": "./lifecycle.html#singleton-host",
		"summary": "true if the host instance is alive."
	},
	{
		"title": "T GetOrCreate()",
		"page": "Lifecycle & Lifetime · SingletonHost<T>",
		"href": "./lifecycle.html#singleton-host",
		"summary": "Returns existing instance or creates a DontDestroyOnLoad GameObject with component T."
	},
	{
		"title": "void Destroy()",
		"page": "Lifecycle & Lifetime · SingletonHost<T>",
		"href": "./lifecycle.html#singleton-host",
		"summary": "Destroys the hosted GameObject if alive and clears the cached reference."
	},
	{
		"title": "void NotifyDestroyed(T destroyed)",
		"page": "Lifecycle & Lifetime · SingletonHost<T>",
		"href": "./lifecycle.html#singleton-host",
		"summary": "Clears cached reference if destroyed matches current instance (call from OnDestroy)."
	},
	{
		"title": "MainThreadFlushQueue<TKey>",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#main-thread-flush-queue",
		"summary": "Thread-safe, deduplicated queue for marshalling off-thread simulation or IC10 updates onto the Unity main thread for…"
	},
	{
		"title": "MainThreadFlushQueue(float minIntervalSeconds = 0f)",
		"page": "Lifecycle & Lifetime · MainThreadFlushQueue<TKey>",
		"href": "./lifecycle.html#main-thread-flush-queue",
		"summary": "Optional minimum interval (seconds) between throttled Flush calls. Values <= 0, NaN, or infinity disable throttling."
	},
	{
		"title": "bool HasPending { get; }",
		"page": "Lifecycle & Lifetime · MainThreadFlushQueue<TKey>",
		"href": "./lifecycle.html#main-thread-flush-queue",
		"summary": "true if at least one key is queued."
	},
	{
		"title": "void Enqueue(TKey key)",
		"page": "Lifecycle & Lifetime · MainThreadFlushQueue<TKey>",
		"href": "./lifecycle.html#main-thread-flush-queue",
		"summary": "Thread-safe. Coalesces duplicate keys until flushed; ignores null reference-type keys."
	},
	{
		"title": "int Flush(float currentTime, Action<TKey> handler)",
		"page": "Lifecycle & Lifetime · MainThreadFlushQueue<TKey>",
		"href": "./lifecycle.html#main-thread-flush-queue",
		"summary": "Drains pending keys and invokes handler on the calling thread if the minimum interval since currentTime has elapsed…"
	},
	{
		"title": "int FlushAll(Action<TKey> handler)",
		"page": "Lifecycle & Lifetime · MainThreadFlushQueue<TKey>",
		"href": "./lifecycle.html#main-thread-flush-queue",
		"summary": "Drains all pending keys immediately, bypassing throttling. Returns flushed count."
	},
	{
		"title": "void Clear()",
		"page": "Lifecycle & Lifetime · MainThreadFlushQueue<TKey>",
		"href": "./lifecycle.html#main-thread-flush-queue",
		"summary": "Discards pending keys and resets throttle state."
	},
	{
		"title": "ComponentLookup",
		"page": "Core Utilities",
		"href": "./utilities.html#component-lookup",
		"summary": "Unity-safe component lookups using explicit != null checks on native objects. All methods return null when owner is…"
	},
	{
		"title": "T GetOrAdd<T>(GameObject owner) where T : Component",
		"page": "Core Utilities · ComponentLookup",
		"href": "./utilities.html#component-lookup",
		"summary": "Returns existing T on owner, or adds one."
	},
	{
		"title": "T GetOrAdd<T>(Component owner) where T : Component",
		"page": "Core Utilities · ComponentLookup",
		"href": "./utilities.html#component-lookup",
		"summary": "Returns existing T on owner.gameObject, or adds one."
	},
	{
		"title": "T FindInSelfOrChildren<T>(GameObject owner, bool includeInactive = true) where T : Component",
		"page": "Core Utilities · ComponentLookup",
		"href": "./utilities.html#component-lookup",
		"summary": "First T on owner or its children."
	},
	{
		"title": "T FindInSelfOrChildren<T>(Component owner, bool includeInactive = true) where T : Component",
		"page": "Core Utilities · ComponentLookup",
		"href": "./utilities.html#component-lookup",
		"summary": "First T on owner.gameObject or its children."
	},
	{
		"title": "BoxCollider FindBoxCollider(GameObject owner)",
		"page": "Core Utilities · ComponentLookup",
		"href": "./utilities.html#component-lookup",
		"summary": "First BoxCollider on owner or its children (including inactive)."
	},
	{
		"title": "BoxCollider FindBoxCollider(Component owner)",
		"page": "Core Utilities · ComponentLookup",
		"href": "./utilities.html#component-lookup",
		"summary": "First BoxCollider on owner.gameObject or its children (including inactive)."
	},
	{
		"title": "IScrollCycleItem & InteractionHelper",
		"page": "Core Utilities",
		"href": "./utilities.html#interaction-helper",
		"summary": "Host/client interactable dispatch, held-item scroll cycling, passive tooltips, plain-string DelayedActionInstance…"
	},
	{
		"title": "void IScrollCycleItem.OnScrollCycle(int delta)",
		"page": "Core Utilities · IScrollCycleItem & InteractionHelper",
		"href": "./utilities.html#interaction-helper",
		"summary": "Called when scrolled in the active hand (+1 next, -1 previous)."
	},
	{
		"title": "void InteractionHelper.DispatchInteract(Interactable interactable, int state)",
		"page": "Core Utilities · IScrollCycleItem & InteractionHelper",
		"href": "./utilities.html#interaction-helper",
		"summary": "Dispatches an interactable state write on the simulation host via OnServer.Interact or from a multiplayer client via…"
	},
	{
		"title": "void InteractionHelper.AppendPassiveTooltipLine(ref PassiveTooltip tooltip, string line)",
		"page": "Core Utilities · IScrollCycleItem & InteractionHelper",
		"href": "./utilities.html#interaction-helper",
		"summary": "Appends non-empty line to tooltip.Extended on a new line."
	},
	{
		"title": "bool InteractionHelper.TryHandleHeldItemScroll(InventoryManager manager)",
		"page": "Core Utilities · IScrollCycleItem & InteractionHelper",
		"href": "./utilities.html#interaction-helper",
		"summary": "Handles mouse-wheel scroll for an active-hand IScrollCycleItem in InventoryManager.CheckDisplaySlotInput (down: +1, up…"
	},
	{
		"title": "Thing.DelayedActionInstance InteractionHelper.DelayedActionFailure(string actionMessage, string reason, float duration = 0f)",
		"page": "Core Utilities · IScrollCycleItem & InteractionHelper",
		"href": "./utilities.html#interaction-helper",
		"summary": "Builds a disabled failure Thing.DelayedActionInstance from plain strings (vanilla Failure requires GameString)."
	},
	{
		"title": "T InteractionHelper.FindInSlotTree<T>(Thing root, Func<T, bool> predicate = null) where T : DynamicThing",
		"page": "Core Utilities · IScrollCycleItem & InteractionHelper",
		"href": "./utilities.html#interaction-helper",
		"summary": "Recursively searches root.Slots (max depth 16) for the first alive T matching predicate."
	},
	{
		"title": "T InteractionHelper.FindInSlotTree<T>(Slot slot, Func<T, bool> predicate = null) where T : DynamicThing",
		"page": "Core Utilities · IScrollCycleItem & InteractionHelper",
		"href": "./utilities.html#interaction-helper",
		"summary": "Recursively searches slot and nested container slots (max depth 16) for the first alive T matching predicate."
	},
	{
		"title": "AttackInteractionHelper",
		"page": "Core Utilities",
		"href": "./utilities.html#attack-interaction-helper",
		"summary": "Helpers for Attack geometry, local-player detection, stackable item consumption, and vanilla colour swatch lookups."
	},
	{
		"title": "Vector3 ResolveAttackerPosition(Attack attack)",
		"page": "Core Utilities · AttackInteractionHelper",
		"href": "./utilities.html#attack-interaction-helper",
		"summary": "Returns the attacker's world position (attack.ActiveHand?.Parent), falling back to attack.SourceItem or Vector3.zero."
	},
	{
		"title": "bool IsLocalAttacker(Attack attack)",
		"page": "Core Utilities · AttackInteractionHelper",
		"href": "./utilities.html#attack-interaction-helper",
		"summary": "true on non-headless clients when attack.ActiveHand?.Parent == InventoryManager.Parent."
	},
	{
		"title": "bool IsFacingBackSide(Transform target, Vector3 attackerWorldPos)",
		"page": "Core Utilities · AttackInteractionHelper",
		"href": "./utilities.html#attack-interaction-helper",
		"summary": "true when attackerWorldPos lies behind target's forward plane (Vector3.Dot < 0)."
	},
	{
		"title": "void ConsumeStackUnit(Stackable stack)",
		"page": "Core Utilities · AttackInteractionHelper",
		"href": "./utilities.html#attack-interaction-helper",
		"summary": "Decrements stack.Quantity by 1, calling OnServer.Destroy(stack) when depleted (Quantity <= 1). No-op if not alive."
	},
	{
		"title": "int GetCanSwatchIndex(SprayCan can)",
		"page": "Core Utilities · AttackInteractionHelper",
		"href": "./utilities.html#attack-interaction-helper",
		"summary": "Returns the ColorSwatch.Index for can.PaintMaterial, or -1 if null, empty, or unmapped."
	},
	{
		"title": "int GetVanillaColorIndex(Thing thing)",
		"page": "Core Utilities · AttackInteractionHelper",
		"href": "./utilities.html#attack-interaction-helper",
		"summary": "Returns thing.CustomColor.Index, or -1 if unpainted."
	},
	{
		"title": "Material ResolveSwatchMaterial(int swatchIndex)",
		"page": "Core Utilities · AttackInteractionHelper",
		"href": "./utilities.html#attack-interaction-helper",
		"summary": "Returns ColorSwatch.Normal for a valid swatchIndex, or null."
	},
	{
		"title": "DoorControlHelper",
		"page": "Core Utilities",
		"href": "./utilities.html#door-control-helper",
		"summary": "Server-authoritative idempotent Door open and lock helpers for custom airlock and checkpoint controllers."
	},
	{
		"title": "void SetDoorState(Door door, bool open, bool locked)",
		"page": "Core Utilities · DoorControlHelper",
		"href": "./utilities.html#door-control-helper",
		"summary": "On the simulation host (GameManager.RunSimulation), issues OnServer.Interact on InteractOpen and InteractLock only when…"
	},
	{
		"title": "void UnlockDoorById(long doorId)",
		"page": "Core Utilities · DoorControlHelper",
		"href": "./utilities.html#door-control-helper",
		"summary": "Unlocks a live Door by reference ID on the simulation host while GameState.Running. Safe to call from OnDisable or…"
	},
	{
		"title": "InventoryTraversal",
		"page": "Core Utilities",
		"href": "./utilities.html#inventory-traversal",
		"summary": "Cycle-safe recursive slot traversal helpers for scanning a Thing's inventory hierarchy (hands, uniform, backpack, belt…"
	},
	{
		"title": "bool Any(Thing root, Func<Thing, bool> predicate, bool includeRoot = false)",
		"page": "Core Utilities · InventoryTraversal",
		"href": "./utilities.html#inventory-traversal",
		"summary": "Returns true if any alive item inside root (optionally including root itself) matches predicate."
	},
	{
		"title": "void Collect(Thing root, Func<Thing, bool> predicate, List<Thing> results, bool includeRoot = false)",
		"page": "Core Utilities · InventoryTraversal",
		"href": "./utilities.html#inventory-traversal",
		"summary": "Appends every alive item inside root matching predicate into results."
	},
	{
		"title": "LogicScrewHelper",
		"page": "Core Utilities",
		"href": "./utilities.html#logic-screw-helper",
		"summary": "Shared screwdriver-terminal cycling and cable-network device lookup helpers for custom LogicUnitBase devices."
	},
	{
		"title": "Thing.DelayedActionInstance HandleDeviceScrew<TDevice>(LogicUnitBase unit, Interactable interactable, Interaction interaction, bool doAction, TDevice current, Action<TDevice> assign, bool allowClear = true, Func<TDevice, bool> filter = null, Action onAssigned = null) where TDevice : Device",
		"page": "Core Utilities · LogicScrewHelper",
		"href": "./utilities.html#logic-screw-helper",
		"summary": "Validates an alive Screwdriver, collects unique matching devices across InputNetwork1 ?? DataCableNetwork and…"
	},
	{
		"title": "void ApplyPreviousObjectHint(Thing.DelayedActionInstance result)",
		"page": "Core Utilities · LogicScrewHelper",
		"href": "./utilities.html#logic-screw-helper",
		"summary": "Sets result.ExtendedMessage to vanilla's InterfaceStrings.HoldForPreviousObject when not in batch mode and…"
	},
	{
		"title": "List<TDevice> CollectNetworkDevices<TDevice>(CableNetwork inputNet, CableNetwork outputNet, Func<TDevice, bool> filter = null) where TDevice : Device",
		"page": "Core Utilities · LogicScrewHelper",
		"href": "./utilities.html#logic-screw-helper",
		"summary": "Collects unique alive TDevice instances across up to two cable networks, deduplicated by ReferenceId and sorted…"
	},
	{
		"title": "TDevice PickNextCandidate<TDevice>(List<TDevice> candidates, TDevice current, bool reverse, bool allowClear) where TDevice : Device",
		"page": "Core Utilities · LogicScrewHelper",
		"href": "./utilities.html#logic-screw-helper",
		"summary": "Returns the next (or previous when reverse is true) candidate, wrapping through null when allowClear is true."
	},
	{
		"title": "CircuitHolderHelper",
		"page": "Core Utilities",
		"href": "./utilities.html#circuit-holder-helper",
		"summary": "Off-thread-safe ProgrammableChip lookup on ICircuitHolder without Unity GetComponent calls."
	},
	{
		"title": "ProgrammableChip GetChip(ICircuitHolder holder)",
		"page": "Core Utilities · CircuitHolderHelper",
		"href": "./utilities.html#circuit-holder-helper",
		"summary": "Returns the alive ProgrammableChip in holder (handles Laptop and slot-bearing Things), or null. Simulation-thread safe."
	},
	{
		"title": "bool TryGetChip(ICircuitHolder holder, out ProgrammableChip chip)",
		"page": "Core Utilities · CircuitHolderHelper",
		"href": "./utilities.html#circuit-holder-helper",
		"summary": "Resolves the alive ProgrammableChip in holder."
	},
	{
		"title": "FabricatorFirmwareTracker<TFabricator>",
		"page": "Core Utilities",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Tracks per-fabricator firmware unlock state, active flash sequences (automatically using DiegeticFirmwareUploadBridge…"
	},
	{
		"title": "FabricatorFirmwareTracker(string statePrefix)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Creates a firmware tracker backed by a ThingByteSettingStore<bool> keyed under statePrefix."
	},
	{
		"title": "bool IsUnlocked(long fabricatorId)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "true if fabricatorId has firmware installed."
	},
	{
		"title": "bool IsFlashing(long fabricatorId)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "true if fabricatorId is mid-flash. Uses a monotonic Stopwatch deadline (with a 2 s grace window) and auto-evicts…"
	},
	{
		"title": "void StartFlash(TFabricator fabricator, float durationSeconds, string title, bool verified, Action onBroadcast = null, Action<TFabricator> onUnlocked = null)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Starts a firmware flash on a live, locked, non-flashing fabricator. Clamps duration to 0..3600 s (completes immediately…"
	},
	{
		"title": "void MarkUnlocked(TFabricator fabricator)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Marks fabricator unlocked immediately, clears flashing state, sets NeedsValidate = true, and calls…"
	},
	{
		"title": "void SetPendingUnlock(long fabricatorId)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Records a pending unlock received before the fabricator finished spawning."
	},
	{
		"title": "void WriteToSaveData(TFabricator fabricator, ThingSaveData savedData)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Writes unlock state into savedData."
	},
	{
		"title": "void ReadFromSaveData(TFabricator fabricator, ThingSaveData saveData)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Reads unlock state from saveData."
	},
	{
		"title": "void ApplyRestoredUnlock(TFabricator fabricator)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Refreshes recipes on fabricator if it already holds a restored unlock."
	},
	{
		"title": "void Remove(long fabricatorId)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Evicts unlock and flashing state for a destroyed fabricator."
	},
	{
		"title": "void SerializeJoinSnapshot(RocketBinaryWriter writer)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Serialises unlocked fabricator IDs into the multiplayer join prefix."
	},
	{
		"title": "bool DeserializeJoinSnapshot(RocketBinaryReader reader)",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Deserialises unlocked fabricator IDs from the multiplayer join prefix on remote clients."
	},
	{
		"title": "void ClearSessionState()",
		"page": "Core Utilities · FabricatorFirmwareTracker<TFabricator>",
		"href": "./utilities.html#fabricator-firmware-tracker",
		"summary": "Clears all per-world unlock and flashing state (call on WorldManager.ClearWorld)."
	},
	{
		"title": "DiegeticFirmwareUploadBridge",
		"page": "Core Utilities",
		"href": "./utilities.html#diegetic-firmware-bridge",
		"summary": "Soft-dependency reflection bridge (using SoftTypeProbe) to DelightfulDiegetics.Api.DiegeticFabricatorApi for triggering…"
	},
	{
		"title": "bool TryTrigger(SimpleFabricatorBase fabricator, float durationSeconds, string title, bool verified, Action onCompleted, Action<string> logWarning = null)",
		"page": "Core Utilities · DiegeticFirmwareUploadBridge",
		"href": "./utilities.html#diegetic-firmware-bridge",
		"summary": "Invokes DiegeticFabricatorApi.TryStartFirmwareUpload if Delightful Diegetics is loaded. Returns false (reporting…"
	},
	{
		"title": "void Shutdown()",
		"page": "Core Utilities · DiegeticFirmwareUploadBridge",
		"href": "./utilities.html#diegetic-firmware-bridge",
		"summary": "Clears cached reflection handles and disposes the internal SoftTypeProbe (call on plugin shutdown)."
	},
	{
		"title": "SyntheticCommsContactHelper",
		"page": "Core Utilities",
		"href": "./utilities.html#synthetic-comms-contact-helper",
		"summary": "Shared helpers for synthetic non-trading TraderContact entries and SatelliteDish post-load orientation sync."
	},
	{
		"title": "ContactSlot CloneContactSlot()",
		"page": "Core Utilities · SyntheticCommsContactHelper",
		"href": "./utilities.html#synthetic-comms-contact-helper",
		"summary": "Clones the first valid ContactSlot with a populated icon sprite from ContactSlot.ContactSlots, or returns null."
	},
	{
		"title": "void SyncDishForward(SatelliteDish dish)",
		"page": "Core Utilities · SyntheticCommsContactHelper",
		"href": "./utilities.html#synthetic-comms-contact-helper",
		"summary": "Syncs dish.DishForward from dish.DishTransform.up (marking _isDirty = true) to work around vanilla DeserializeSave…"
	},
	{
		"title": "List<TraderContact> DetachMatching(Func<TraderContact, bool> predicate)",
		"page": "Core Utilities · SyntheticCommsContactHelper",
		"href": "./utilities.html#synthetic-comms-contact-helper",
		"summary": "Temporarily removes matching entries from TraderContact.AllStationContacts before world save or multiplayer join…"
	},
	{
		"title": "void RestoreDetached(IReadOnlyList<TraderContact> detached, Func<TraderContact, bool> stillValid = null)",
		"page": "Core Utilities · SyntheticCommsContactHelper",
		"href": "./utilities.html#synthetic-comms-contact-helper",
		"summary": "Restores previously detached contacts back into TraderContact.AllStationContacts when not already present and passing…"
	},
	{
		"title": "ConfigHelper",
		"page": "Core Utilities",
		"href": "./utilities.html#config-helper",
		"summary": ""
	},
	{
		"title": "T Read<T>(ConfigEntry<T> entry, T fallback)",
		"page": "Core Utilities · ConfigHelper",
		"href": "./utilities.html#config-helper",
		"summary": "Returns entry.Value if non-null, else fallback."
	},
	{
		"title": "LogicValueHelper, PayloadEncoding & StationeersHash",
		"page": "Core Utilities",
		"href": "./utilities.html#logic-payload-hash",
		"summary": "Pure C# helpers with no Unity runtime dependency: IC10 numeric clamping, delimiter-safe Base64 encoding, and…"
	},
	{
		"title": "int LogicValueHelper.ClampToInt(double value)",
		"page": "Core Utilities · LogicValueHelper, PayloadEncoding & StationeersHash",
		"href": "./utilities.html#logic-payload-hash",
		"summary": "Rounds and clamps to int bounds without overflow. NaN returns 0."
	},
	{
		"title": "int LogicValueHelper.ClampToInt(double value, int min, int max)",
		"page": "Core Utilities · LogicValueHelper, PayloadEncoding & StationeersHash",
		"href": "./utilities.html#logic-payload-hash",
		"summary": "Rounds and clamps to inclusive [min, max] (swaps if max < min). NaN returns min."
	},
	{
		"title": "string PayloadEncoding.Encode(string value)",
		"page": "Core Utilities · LogicValueHelper, PayloadEncoding & StationeersHash",
		"href": "./utilities.html#logic-payload-hash",
		"summary": "UTF-8 Base64 encodes a string for delimiter-safe payloads."
	},
	{
		"title": "string PayloadEncoding.Decode(string encoded, string defaultValue = \"\")",
		"page": "Core Utilities · LogicValueHelper, PayloadEncoding & StationeersHash",
		"href": "./utilities.html#logic-payload-hash",
		"summary": "Decodes UTF-8 Base64; returns defaultValue on null, empty, or malformed input."
	},
	{
		"title": "bool PayloadEncoding.TryDecode(string encoded, out string decoded)",
		"page": "Core Utilities · LogicValueHelper, PayloadEncoding & StationeersHash",
		"href": "./utilities.html#logic-payload-hash",
		"summary": "Decodes UTF-8 Base64; returns false on null, empty, or malformed input."
	},
	{
		"title": "int StationeersHash.Compute(string input)",
		"page": "Core Utilities · LogicValueHelper, PayloadEncoding & StationeersHash",
		"href": "./utilities.html#logic-payload-hash",
		"summary": "Pure C# signed 32-bit CRC32 matching Stationeers' Animator.StringToHash and IC10 HASH(\"...\") without requiring Unity…"
	},
	{
		"title": "UnitFormatting & KeyLabelFormatter",
		"page": "Core Utilities",
		"href": "./utilities.html#formatting-helpers",
		"summary": ""
	},
	{
		"title": "string UnitFormatting.FormatPowerWatts(float watts)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Formats power in W, kW, or MW with adaptive precision."
	},
	{
		"title": "string UnitFormatting.FormatPressureKpa(double kPa)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Formats kPa with adaptive decimal precision (\"0.0 kPa\" when <= 0.005 or invalid)."
	},
	{
		"title": "string UnitFormatting.FormatPressureCompact(double kPa)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Compact pressure: kPa below 1000, MPa at 1000+; returns \"0.0 kPa\" if negative or invalid."
	},
	{
		"title": "string UnitFormatting.FormatCelsiusFromKelvin(double kelvin)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Kelvin to °C (1 decimal place), or \"-\" for vacuum/invalid."
	},
	{
		"title": "string UnitFormatting.FormatDistanceMetres(float metres)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Distance in m or km, or \"?\" if invalid or negative."
	},
	{
		"title": "string UnitFormatting.FormatLogicValue(double value)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Formats IC10 double without trailing zeroes on whole numbers (\"NaN\" if non-finite)."
	},
	{
		"title": "string UnitFormatting.FormatDuration(double seconds)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Seconds as mm:ss, or \"--:--\" if negative or invalid."
	},
	{
		"title": "string UnitFormatting.FormatPercent(double ratio01)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "0..1 ratio as whole-number percentage clamped to 0..100% (\"0%\" on NaN/infinity)."
	},
	{
		"title": "string KeyLabelFormatter.FormatKeyName(KeyCode key)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Compact KeyCode label (normalises left/right Shift, Ctrl, Alt)."
	},
	{
		"title": "bool KeyLabelFormatter.IsShiftHeld()",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "true if either Shift key is held; false in batch mode."
	},
	{
		"title": "bool KeyLabelFormatter.IsKeyHeld(KeyCode key)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "true if key is held; false in batch mode or for KeyCode.None. KeyCode.LeftShift matches either Shift key."
	},
	{
		"title": "ThingStatePersistence",
		"page": "Storage & I/O",
		"href": "./storage-io.html#thing-state-persistence",
		"summary": "Stores mod metadata inside vanilla or third-party ThingSaveData.States via a prefixed InteractableState entry…"
	},
	{
		"title": "void Write(ThingSaveData saveData, string prefix, string payload)",
		"page": "Storage & I/O · ThingStatePersistence",
		"href": "./storage-io.html#thing-state-persistence",
		"summary": "Replaces existing entries matching prefix with one entry carrying payload."
	},
	{
		"title": "void Remove(ThingSaveData saveData, string prefix)",
		"page": "Storage & I/O · ThingStatePersistence",
		"href": "./storage-io.html#thing-state-persistence",
		"summary": "Removes all entries whose StateName starts with prefix."
	},
	{
		"title": "bool TryRead(ThingSaveData saveData, string prefix, out string payload)",
		"page": "Storage & I/O · ThingStatePersistence",
		"href": "./storage-io.html#thing-state-persistence",
		"summary": "Reads the payload suffix of the first matching entry."
	},
	{
		"title": "bool WriteXml<T>(ThingSaveData saveData, string prefix, T value, Action<string> logWarning = null) where T : class",
		"page": "Storage & I/O · ThingStatePersistence",
		"href": "./storage-io.html#thing-state-persistence",
		"summary": "XML-serialises value (cached XmlSerializer) to a Base64 entry under prefix. Returns false if serialisation fails."
	},
	{
		"title": "bool TryReadXml<T>(ThingSaveData saveData, string prefix, out T value, Action<string> logWarning = null) where T : class",
		"page": "Storage & I/O · ThingStatePersistence",
		"href": "./storage-io.html#thing-state-persistence",
		"summary": "Reads and deserialises a Base64 XML entry under prefix; returns false if missing or malformed."
	},
	{
		"title": "ThingStateStore<T>",
		"page": "Storage & I/O",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Thread-safe per-Thing.ReferenceId store for string-encoded multi-field settings, backed by ThingStatePersistence for…"
	},
	{
		"title": "delegate bool TryDecodeDelegate(string encoded, out T value)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Nested parser delegate decoding a persisted string back into T."
	},
	{
		"title": "ThingStateStore(string statePrefix, T defaultValue, Func<T, bool> isDefault, Func<T, string> encode, TryDecodeDelegate tryDecode, int maxJoinEntries = 32768)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Creates a string-encoded state store. Throws ArgumentNullException if statePrefix, isDefault, encode, or tryDecode is…"
	},
	{
		"title": "string StatePrefix { get; }",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Persistence key prefix used in ThingSaveData.States."
	},
	{
		"title": "int MaxJoinEntries { get; }",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Maximum entries accepted when deserialising a multiplayer join snapshot."
	},
	{
		"title": "string Encode(T value)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Encodes value using the configured serialiser."
	},
	{
		"title": "bool TryDecode(string encoded, out T value)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Decodes encoded using the configured parser."
	},
	{
		"title": "T Get(long thingId)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Returns the stored value for thingId, or defaultValue when absent or thingId <= 0."
	},
	{
		"title": "bool HasCustomState(long thingId)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "true when thingId > 0 has a non-default stored value."
	},
	{
		"title": "void SetLocal(long thingId, T value)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Stores non-default value or evicts the key when isDefault(value). Ignores thingId <= 0."
	},
	{
		"title": "void Remove(long thingId)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Evicts any stored value for thingId."
	},
	{
		"title": "void Clear()",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Clears all stored entries (call on WorldManager.ClearWorld)."
	},
	{
		"title": "List<KeyValuePair<long, T>> SnapshotAll()",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Copies all active non-default entries with positive IDs for serialisation."
	},
	{
		"title": "void WriteToSaveData(long thingId, ThingSaveData saveData)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Writes a non-default entry into saveData via ThingStatePersistence.Write."
	},
	{
		"title": "bool ReadFromSaveData(long thingId, ThingSaveData saveData, Action<long, T> onApplied = null)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Reads and decodes state from saveData into local storage and invokes onApplied."
	},
	{
		"title": "void SerializeJoinSnapshot(RocketBinaryWriter writer)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Serialises all non-default entries via BinaryIoHelper.WriteIdStringPairs."
	},
	{
		"title": "bool DeserializeJoinSnapshot(RocketBinaryReader reader, Action<long, T> onApplied = null)",
		"page": "Storage & I/O · ThingStateStore<T>",
		"href": "./storage-io.html#thing-state-store",
		"summary": "Reads bounded entries via BinaryIoHelper.ReadIdStringPairs. Clears and applies entries only on remote clients (IsClient…"
	},
	{
		"title": "ThingByteSettingStore<T>",
		"page": "Storage & I/O",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Thread-safe per-Thing.ReferenceId store for compact single-byte settings (booleans, small enums, bitfields). Persists…"
	},
	{
		"title": "ThingByteSettingStore(string statePrefix, T defaultValue, Func<T, bool> isDefault, Func<T, byte> pack, Func<byte, T> unpack, int maxJoinEntries = 32768)",
		"page": "Storage & I/O · ThingByteSettingStore<T>",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Creates a byte-packed setting store. Throws ArgumentNullException if any required argument is null."
	},
	{
		"title": "T Get(long thingId)",
		"page": "Storage & I/O · ThingByteSettingStore<T>",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Returns the stored value for thingId, or defaultValue when absent or thingId <= 0."
	},
	{
		"title": "void SetLocal(long thingId, T value)",
		"page": "Storage & I/O · ThingByteSettingStore<T>",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Stores non-default value or evicts the key when isDefault(value)."
	},
	{
		"title": "void Remove(long thingId)",
		"page": "Storage & I/O · ThingByteSettingStore<T>",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Evicts any stored value for thingId."
	},
	{
		"title": "void WriteToSaveData(long thingId, ThingSaveData saveData)",
		"page": "Storage & I/O · ThingByteSettingStore<T>",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Writes a non-default packed byte into saveData."
	},
	{
		"title": "bool ReadFromSaveData(long thingId, ThingSaveData saveData, Action<long, T> onApplied = null)",
		"page": "Storage & I/O · ThingByteSettingStore<T>",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Reads and unpacks a saved byte into local storage and invokes onApplied."
	},
	{
		"title": "void SerializeJoinSnapshot(RocketBinaryWriter writer)",
		"page": "Storage & I/O · ThingByteSettingStore<T>",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Serialises all non-default entries via BinaryIoHelper.WriteIdBytePairs."
	},
	{
		"title": "bool DeserializeJoinSnapshot(RocketBinaryReader reader, Action<long, T> onApplied = null)",
		"page": "Storage & I/O · ThingByteSettingStore<T>",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Reads bounded entries via BinaryIoHelper.ReadIdBytePairs, replacing local storage on remote multiplayer clients."
	},
	{
		"title": "void Clear()",
		"page": "Storage & I/O · ThingByteSettingStore<T>",
		"href": "./storage-io.html#thing-byte-setting-store",
		"summary": "Clears all cached entries (call on WorldManager.ClearWorld)."
	},
	{
		"title": "WorldSidecarStorage",
		"page": "Storage & I/O",
		"href": "./storage-io.html#world-sidecar-storage",
		"summary": "Stores large or structured mod files beside the active Stationeers save directory (outside world.xml), using atomic…"
	},
	{
		"title": "string ResolveDirectory(string folderName)",
		"page": "Storage & I/O · WorldSidecarStorage",
		"href": "./storage-io.html#world-sidecar-storage",
		"summary": "Resolves <WorldDir>/<folderName> for the active XmlSaveLoad.Instance.CurrentWorldSave, or returns null when no world…"
	},
	{
		"title": "void WriteAtomicUtf8(string targetPath, string content)",
		"page": "Storage & I/O · WorldSidecarStorage",
		"href": "./storage-io.html#world-sidecar-storage",
		"summary": "Creates parent directories, writes UTF-8 (no BOM) to a unique sibling .tmp file, and swaps it over targetPath via…"
	},
	{
		"title": "void CopyUntouchedFiles(string sourceDir, string destDir, string searchPattern)",
		"page": "Storage & I/O · WorldSidecarStorage",
		"href": "./storage-io.html#world-sidecar-storage",
		"summary": "Copies files matching searchPattern from sourceDir into destDir when absent in destDir, preserving unmodified sidecar…"
	},
	{
		"title": "BinaryIoHelper",
		"page": "Storage & I/O",
		"href": "./storage-io.html#binary-io-helper",
		"summary": "Length-prefixed and count-prefixed binary stream helpers for RocketBinaryWriter and RocketBinaryReader with explicit…"
	},
	{
		"title": "void WriteByteArray(RocketBinaryWriter writer, byte[] data)",
		"page": "Storage & I/O · BinaryIoHelper",
		"href": "./storage-io.html#binary-io-helper",
		"summary": "Writes length-prefixed byte array (null writes length 0)."
	},
	{
		"title": "byte[] ReadByteArray(RocketBinaryReader reader, int maxAllowed)",
		"page": "Storage & I/O · BinaryIoHelper",
		"href": "./storage-io.html#binary-io-helper",
		"summary": "Reads length-prefixed byte array; returns Array.Empty<byte>() if length <= 0 or > maxAllowed."
	},
	{
		"title": "void WriteStringArray(RocketBinaryWriter writer, string[] items, int maxCount)",
		"page": "Storage & I/O · BinaryIoHelper",
		"href": "./storage-io.html#binary-io-helper",
		"summary": "Writes count-prefixed string array clamped to [0, maxCount], encoding null elements as string.Empty."
	},
	{
		"title": "string[] ReadStringArray(RocketBinaryReader reader, int maxAllowed)",
		"page": "Storage & I/O · BinaryIoHelper",
		"href": "./storage-io.html#binary-io-helper",
		"summary": "Reads count-prefixed string array; returns Array.Empty<string>() if count <= 0 or > maxAllowed, normalising null…"
	},
	{
		"title": "void WriteIdBytePairs<T>(RocketBinaryWriter writer, IReadOnlyCollection<KeyValuePair<long, T>> entries, Func<T, byte> toByte)",
		"page": "Storage & I/O · BinaryIoHelper",
		"href": "./storage-io.html#binary-io-helper",
		"summary": "Writes count-prefixed (Int64, Byte) pairs (null entries writes count 0)."
	},
	{
		"title": "bool ReadIdBytePairs(RocketBinaryReader reader, int maxAllowed, Action<long, byte> onEntry)",
		"page": "Storage & I/O · BinaryIoHelper",
		"href": "./storage-io.html#binary-io-helper",
		"summary": "Reads count-prefixed (Int64, Byte) pairs, invoking onEntry for each. Returns false without reading if count < 0 or >…"
	},
	{
		"title": "void WriteIdStringPairs<T>(RocketBinaryWriter writer, IReadOnlyCollection<KeyValuePair<long, T>> entries, Func<T, string> toString)",
		"page": "Storage & I/O · BinaryIoHelper",
		"href": "./storage-io.html#binary-io-helper",
		"summary": "Writes count-prefixed (Int64, String) pairs (null entries writes count 0; null values write string.Empty)."
	},
	{
		"title": "bool ReadIdStringPairs(RocketBinaryReader reader, int maxAllowed, Action<long, string> onEntry)",
		"page": "Storage & I/O · BinaryIoHelper",
		"href": "./storage-io.html#binary-io-helper",
		"summary": "Reads count-prefixed (Int64, String) pairs, invoking onEntry for each. Returns false without reading if count < 0 or >…"
	},
	{
		"title": "NetworkChunkBuffer",
		"page": "Storage & I/O",
		"href": "./storage-io.html#network-chunk-buffer",
		"summary": "Pure C# fixed-size string splitter and TTL-evicting reassembler for multi-packet network payloads. Enforces a cap of 64…"
	},
	{
		"title": "const int ChunkSizeChars = 20000",
		"page": "Storage & I/O · NetworkChunkBuffer",
		"href": "./storage-io.html#network-chunk-buffer",
		"summary": "Maximum character length permitted in a single network chunk."
	},
	{
		"title": "int PendingCount { get; }",
		"page": "Storage & I/O · NetworkChunkBuffer",
		"href": "./storage-io.html#network-chunk-buffer",
		"summary": "Number of incomplete transfers currently buffered."
	},
	{
		"title": "void Clear()",
		"page": "Storage & I/O · NetworkChunkBuffer",
		"href": "./storage-io.html#network-chunk-buffer",
		"summary": "Discards all buffered partial transfers."
	},
	{
		"title": "static List<string> Split(string text)",
		"page": "Storage & I/O · NetworkChunkBuffer",
		"href": "./storage-io.html#network-chunk-buffer",
		"summary": "Splits text into chunks of at most ChunkSizeChars characters (null or empty input produces a single empty-string chunk)."
	},
	{
		"title": "bool TryAdd(string key, int index, int count, string data, out string full)",
		"page": "Storage & I/O · NetworkChunkBuffer",
		"href": "./storage-io.html#network-chunk-buffer",
		"summary": "Records chunk index of count using DateTime.UtcNow.Ticks. Evicts stale transfers (> 30 s) and returns true with the…"
	},
	{
		"title": "bool TryAdd(string key, int index, int count, string data, long nowUtcTicks, out string full)",
		"page": "Storage & I/O · NetworkChunkBuffer",
		"href": "./storage-io.html#network-chunk-buffer",
		"summary": "Deterministic-clock overload accepting an explicit UTC tick timestamp for unit tests and controlled TTL eviction."
	},
	{
		"title": "void EvictStale(long nowUtcTicks, long maxAgeTicks)",
		"page": "Storage & I/O · NetworkChunkBuffer",
		"href": "./storage-io.html#network-chunk-buffer",
		"summary": "Removes incomplete chunk buffers that have not received a chunk within maxAgeTicks."
	},
	{
		"title": "NativeDllLoader",
		"page": "Storage & I/O",
		"href": "./storage-io.html#native-dll-loader",
		"summary": "Extracts embedded Windows x64 native DLLs (raw or .gz gzip-compressed) into a versioned cache directory via atomic…"
	},
	{
		"title": "bool TryLoadEmbedded(Assembly assembly, string resourcePrefix, string cacheDirectory, IReadOnlyList<string> dllNamesInLoadOrder, bool gzipCompressed = false, Action<string> logWarning = null)",
		"page": "Storage & I/O · NativeDllLoader",
		"href": "./storage-io.html#native-dll-loader",
		"summary": "Extracts each embedded resource (resourcePrefix + dllName, plus \".gz\" when gzipCompressed is true) into cacheDirectory…"
	},
	{
		"title": "PublicUrlValidator",
		"page": "Audio & Security",
		"href": "./audio-security.html#public-url-validator",
		"summary": "Pure C# URL safety validator for remote media streams. Enforces HTTP/HTTPS schemes, blocks SSRF targets (localhost…"
	},
	{
		"title": "const int MaxUrlLength = 512",
		"page": "Audio & Security · PublicUrlValidator",
		"href": "./audio-security.html#public-url-validator",
		"summary": "Maximum permitted length for a remote media URL."
	},
	{
		"title": "bool TryValidateUrl(string rawUrl, string allowedDomains, string blockedDomains, out string normalizedUrl, out string error)",
		"page": "Audio & Security · PublicUrlValidator",
		"href": "./audio-security.html#public-url-validator",
		"summary": "Validates length, http:// or https:// scheme, public host, and optional comma-separated blockedDomains / allowedDomains…"
	},
	{
		"title": "bool IsPlaylistUrl(string url)",
		"page": "Audio & Security · PublicUrlValidator",
		"href": "./audio-security.html#public-url-validator",
		"summary": "true when url is an absolute URI whose path ends with .m3u or .pls (case-insensitive)."
	},
	{
		"title": "string ExtractFirstStreamFromPlaylist(string body)",
		"page": "Audio & Security · PublicUrlValidator",
		"href": "./audio-security.html#public-url-validator",
		"summary": "Scans an M3U or PLS (FileN=...) playlist body, ignoring blank lines and # comments, and returns the first http:// or…"
	},
	{
		"title": "bool IsPrivateOrLocalHost(string host)",
		"page": "Audio & Security · PublicUrlValidator",
		"href": "./audio-security.html#public-url-validator",
		"summary": "true for empty hosts, local hostnames, or any private, loopback, link-local, or reserved IPv4/IPv6 address (handling…"
	},
	{
		"title": "ClientAccessList & ClientAccessListXml",
		"page": "Audio & Security",
		"href": "./audio-security.html#client-access-list",
		"summary": "XML-backed allow/deny list matching Steam 64-bit IDs, exact IP addresses, and IPv4/IPv6 CIDR blocks (normalising…"
	},
	{
		"title": "IReadOnlyCollection<ulong> SteamIds { get; }",
		"page": "Audio & Security · ClientAccessList & ClientAccessListXml",
		"href": "./audio-security.html#client-access-list",
		"summary": "Currently loaded Steam 64-bit ID entries."
	},
	{
		"title": "IReadOnlyList<string> IpRules { get; }",
		"page": "Audio & Security · ClientAccessList & ClientAccessListXml",
		"href": "./audio-security.html#client-access-list",
		"summary": "Currently loaded exact IP and CIDR string rules."
	},
	{
		"title": "bool Matches(ulong steamId, IPAddress ip)",
		"page": "Audio & Security · ClientAccessList & ClientAccessListXml",
		"href": "./audio-security.html#client-access-list",
		"summary": "true when non-zero steamId or normalised ip matches any entry in the list."
	},
	{
		"title": "bool AddEntry(string raw)",
		"page": "Audio & Security · ClientAccessList & ClientAccessListXml",
		"href": "./audio-security.html#client-access-list",
		"summary": "Parses a positive ulong Steam ID, exact IPv4/IPv6 address, or CIDR block; returns true if valid and newly added."
	},
	{
		"title": "void Clear()",
		"page": "Audio & Security · ClientAccessList & ClientAccessListXml",
		"href": "./audio-security.html#client-access-list",
		"summary": "Clears all Steam ID and IP/CIDR entries from memory."
	},
	{
		"title": "void Load(string filePath, Action<string> onWarning = null)",
		"page": "Audio & Security · ClientAccessList & ClientAccessListXml",
		"href": "./audio-security.html#client-access-list",
		"summary": "Clears memory and deserialises ClientAccessListXml from filePath if it exists, reporting parse errors via onWarning."
	},
	{
		"title": "static void EnsureFileExists(string filePath, Action<string> onWarning = null)",
		"page": "Audio & Security · ClientAccessList & ClientAccessListXml",
		"href": "./audio-security.html#client-access-list",
		"summary": "Creates parent directories and writes an empty template XML file if absent so server administrators can edit it."
	},
	{
		"title": "List<ulong> ClientAccessListXml.SteamIds { get; set; }",
		"page": "Audio & Security · ClientAccessList & ClientAccessListXml",
		"href": "./audio-security.html#client-access-list",
		"summary": "XML envelope element <SteamIds><Id>...</Id></SteamIds> under root <ClientAccessList>."
	},
	{
		"title": "List<string> ClientAccessListXml.IpRanges { get; set; }",
		"page": "Audio & Security · ClientAccessList & ClientAccessListXml",
		"href": "./audio-security.html#client-access-list",
		"summary": "XML envelope element <IpRanges><Range>...</Range></IpRanges> for IPv4/IPv6 addresses or CIDR blocks."
	},
	{
		"title": "StreamPolicyMode & ServerPolicyConfig",
		"page": "Audio & Security",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Reusable BepInEx configuration and server-synced custom-URL policy store with paired ClientAccessList whitelist and…"
	},
	{
		"title": "StreamPolicyMode.Disabled",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Feature completely disabled."
	},
	{
		"title": "StreamPolicyMode.PresetsOnly",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Built-in presets only; players cannot add custom URLs."
	},
	{
		"title": "StreamPolicyMode.Whitelist",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Only Steam IDs or IP ranges in the whitelist XML may set custom URLs."
	},
	{
		"title": "StreamPolicyMode.Blacklist",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "All players except those in the blacklist XML may set custom URLs (default)."
	},
	{
		"title": "ServerPolicyConfig(string pluginGuid, string section, string modeKey, string modeDescription, string allowRemoteKey, string allowRemoteDescription, string allowedDomainsDescription, string blockedDomainsDescription, string accessListSuffix)",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Configures BepInEx section, entry keys/descriptions, and access-list XML filename suffix."
	},
	{
		"title": "ClientAccessList Whitelist { get; }",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "XML-backed whitelist used in StreamPolicyMode.Whitelist."
	},
	{
		"title": "ClientAccessList Blacklist { get; }",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "XML-backed blacklist used in StreamPolicyMode.Blacklist."
	},
	{
		"title": "StreamPolicyMode LocalMode { get; }",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Local BepInEx configured policy mode (defaults to Blacklist)."
	},
	{
		"title": "StreamPolicyMode EffectiveMode { get; }",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Server-synced policy mode on remote clients, or LocalMode locally."
	},
	{
		"title": "bool IsFeatureEnabled { get; }",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "true when EffectiveMode != StreamPolicyMode.Disabled."
	},
	{
		"title": "bool CanLocalUserAddCustomUrls { get; }",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "true when EffectiveMode is neither Disabled nor PresetsOnly."
	},
	{
		"title": "bool AllowRemoteCustomUrls { get; }",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Client-side privacy toggle controlling whether non-preset URLs from peers are opened (defaults to true)."
	},
	{
		"title": "string EffectiveAllowedDomains { get; }",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Effective comma-separated domain allowlist (server override on remote clients; empty allows any public domain)."
	},
	{
		"title": "string EffectiveBlockedDomains { get; }",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Effective comma-separated domain denylist (server override on remote clients)."
	},
	{
		"title": "void Bind(ConfigFile config, Action<string> onWarning = null)",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Binds the four BepInEx config entries (modeKey, allowRemoteKey, AllowedDomains, BlockedDomains) and ensures/loads the…"
	},
	{
		"title": "void ApplyServerPolicy(StreamPolicyMode mode, string allowedDomains, string blockedDomains)",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Stores host-synced policy overrides on a remote client."
	},
	{
		"title": "void ClearSessionOverrides()",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Clears remote server overrides on world teardown (WorldManager.ClearWorld)."
	},
	{
		"title": "bool IsConnectionAllowedCustomUrls(long connectionId)",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Server-side permission check. Always denies in Disabled or PresetsOnly; allows local/host connections; checks remote…"
	},
	{
		"title": "void Reset()",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Clears overrides, access lists, and cached config entry references on plugin shutdown."
	},
	{
		"title": "static void LoadAccessListPair(ConfigFile config, string pluginGuid, string suffix, ClientAccessList whitelist, ClientAccessList blacklist, Action<string> onWarning = null)",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Ensures and loads <pluginGuid>-<suffix>-whitelist.xml and -blacklist.xml beside config."
	},
	{
		"title": "static IPAddress TryParseClientIp(Client client)",
		"page": "Audio & Security · StreamPolicyMode & ServerPolicyConfig",
		"href": "./audio-security.html#server-policy-config",
		"summary": "Parses a Stationeers Client.address string (IPv4 or IPv6, with optional port or brackets) into an IPAddress, or returns…"
	},
	{
		"title": "PcmRingBuffer",
		"page": "Audio & Security",
		"href": "./audio-security.html#pcm-ring-buffer",
		"summary": "Thread-safe circular float PCM buffer supporting a single background decoder writer and either independent per-voice…"
	},
	{
		"title": "PcmRingBuffer(int capacitySamples, int initialLeadSamples)",
		"page": "Audio & Security · PcmRingBuffer",
		"href": "./audio-security.html#pcm-ring-buffer",
		"summary": "Allocates an even-sized float ring buffer (minimum 4096 samples) and clamps initialLeadSamples to an even value in [0…"
	},
	{
		"title": "int Capacity { get; }",
		"page": "Audio & Security · PcmRingBuffer",
		"href": "./audio-security.html#pcm-ring-buffer",
		"summary": "Total float sample capacity of the ring buffer."
	},
	{
		"title": "long WritePosition { get; }",
		"page": "Audio & Security · PcmRingBuffer",
		"href": "./audio-security.html#pcm-ring-buffer",
		"summary": "Total number of float samples written so far."
	},
	{
		"title": "void Write(float[] source, int offset, int count)",
		"page": "Audio & Security · PcmRingBuffer",
		"href": "./audio-security.html#pcm-ring-buffer",
		"summary": "Appends count interleaved float samples from source starting at offset, wrapping across the ring boundary."
	},
	{
		"title": "void Read(ref long readPos, float[] dest)",
		"page": "Audio & Security · PcmRingBuffer",
		"href": "./audio-security.html#pcm-ring-buffer",
		"summary": "Reads interleaved floats from an independent readPos cursor into dest, snapping initial or overrun cursors near the…"
	},
	{
		"title": "void ReadSharedStereoBlock(ref int voiceBlockId, float[] output, int outputChannels)",
		"page": "Audio & Security · PcmRingBuffer",
		"href": "./audio-security.html#pcm-ring-buffer",
		"summary": "Reads the current stereo DSP mix block inside OnAudioFilterRead so all speakers stay in sample-accurate lockstep…"
	},
	{
		"title": "SpatialAudioHelper",
		"page": "Audio & Security",
		"href": "./audio-security.html#spatial-audio-helper",
		"summary": "Headless-safe 3D one-shot spatial audio playback routed through Stationeers' Master mixer group, plus safe Unity asset…"
	},
	{
		"title": "void PlayOneShot(AudioClip clip, Vector3 position, float volume, float minDistance = 1.5f, float maxDistance = 16f, float pitchMin = 1f, float pitchMax = 1f, string objectName = \"ModKit_Sfx\")",
		"page": "Audio & Security · SpatialAudioHelper",
		"href": "./audio-security.html#spatial-audio-helper",
		"summary": "Spawns a temporary spatial AudioSource at position wired to the Master mixer group with optional random pitch jitter…"
	},
	{
		"title": "void PlayRandom(AudioClip[] clips, Vector3 position, float volume, float minDistance = 1.5f, float maxDistance = 16f, float pitchMin = 1f, float pitchMax = 1f, string objectName = \"ModKit_Sfx\")",
		"page": "Audio & Security · SpatialAudioHelper",
		"href": "./audio-security.html#spatial-audio-helper",
		"summary": "Selects a random non-null clip from clips and plays it via PlayOneShot."
	},
	{
		"title": "void DestroyAsset<T>(ref T asset) where T : UnityEngine.Object",
		"page": "Audio & Security · SpatialAudioHelper",
		"href": "./audio-security.html#spatial-audio-helper",
		"summary": "Destroys asset if non-null and sets the reference to null."
	},
	{
		"title": "SpeakerAcousticsHelper",
		"page": "Audio & Security",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Evaluates Stationeers atmospheric pressure attenuation (linearly scaling from vacuum up to full volume at 10 kPa), wall…"
	},
	{
		"title": "const float MinDistanceMeters",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Distance (metres) at which spatial speaker audio starts attenuating."
	},
	{
		"title": "const float MaxDistanceMeters",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Maximum audible distance (metres) for spatial speaker voices."
	},
	{
		"title": "const float ProximityStreamDistanceSq",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Squared proximity radius (45 m) for activating audio streams on nearby speakers."
	},
	{
		"title": "const float AcousticsIntervalSeconds",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Recommended interval (seconds) between atmospheric pressure and occlusion linecasts."
	},
	{
		"title": "const float DefaultCutoffHz",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Unobstructed low-pass filter cutoff frequency."
	},
	{
		"title": "static readonly Vector3 SpeakerAudioOffset",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Local-space offset applied to emitter hosts mounted on a PassiveSpeaker."
	},
	{
		"title": "AudioMixerGroup ResolveMixerGroup()",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Resolves and caches Stationeers' \"Master\" mixer group from AudioManager, or returns null."
	},
	{
		"title": "GameObject CreateVoiceHost(PassiveSpeaker speaker, string hostName)",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Creates a child emitter GameObject parented to speaker at SpeakerAudioOffset."
	},
	{
		"title": "AudioSource AddSpatialAudioSource(GameObject host, bool loop)",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Attaches a logarithmic 3D AudioSource (spatialBlend = 1, dopplerLevel = 0) routed through the Master mixer group."
	},
	{
		"title": "AudioLowPassFilter AddLowPassFilter(GameObject host)",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Attaches an AudioLowPassFilter initialised to DefaultCutoffHz."
	},
	{
		"title": "void LerpLowPass(AudioLowPassFilter lowPass, float targetCutoffHz)",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Smoothly interpolates lowPass.cutoffFrequency towards targetCutoffHz (factor 0.25)."
	},
	{
		"title": "void ApplyAudioLayer(AudioSource src, AudioClip clip, bool play, float volume)",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Updates a looping or streaming AudioSource's clip, volume, and play/stop state."
	},
	{
		"title": "bool IsListenerInRange(Vector3 consolePos, IEnumerable<PassiveSpeaker> speakers, float maxDistanceSq = ProximityStreamDistanceSq)",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "true on non-headless clients when the local player is within maxDistanceSq of consolePos or any alive speaker in…"
	},
	{
		"title": "void Evaluate(WorldGrid speakerGrid, Vector3 speakerPos, Vector3 listenerPos, out float volumeScale, out float targetCutoffHz)",
		"page": "Audio & Security · SpeakerAcousticsHelper",
		"href": "./audio-security.html#speaker-acoustics-helper",
		"summary": "Samples global atmosphere pressure at speakerGrid and performs an occlusion linecast between listenerPos and speakerPos…"
	},
	{
		"title": "AssemblyProbe",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Without a compile-time reference or [BepInDependency], BepInEx can load an optional mod after your plugin's Awake(). A…"
	},
	{
		"title": "bool ShouldProbe()",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Returns false once disposed. Otherwise lazily hooks AppDomain.AssemblyLoad and returns true on first call or after a…"
	},
	{
		"title": "void ProbeIfNeeded(Action probe)",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Calls probe() if probe != null && ShouldProbe()."
	},
	{
		"title": "void Reset()",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Marks dirty (if not disposed); next ShouldProbe() returns true."
	},
	{
		"title": "void Dispose()",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Unhooks AppDomain.AssemblyLoad, clears the dirty flag, and permanently stops future probes (call on plugin shutdown)."
	},
	{
		"title": "SoftTypeProbe",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#soft-type-probe",
		"summary": "Thread-safe cached presence check and Type resolver for one optional external type. Wraps AssemblyProbe and…"
	},
	{
		"title": "SoftTypeProbe(string fullTypeName)",
		"page": "Compat & Networking · SoftTypeProbe",
		"href": "./compat-networking.html#soft-type-probe",
		"summary": "Targets fullTypeName across loaded non-dynamic assemblies."
	},
	{
		"title": "Type ResolvedType { get; }",
		"page": "Compat & Networking · SoftTypeProbe",
		"href": "./compat-networking.html#soft-type-probe",
		"summary": "Resolved Type, or null if absent. Cached once found and automatically unsubscribes from AppDomain.AssemblyLoad."
	},
	{
		"title": "bool IsPresent { get; }",
		"page": "Compat & Networking · SoftTypeProbe",
		"href": "./compat-networking.html#soft-type-probe",
		"summary": "true if the target type is loaded."
	},
	{
		"title": "bool TryGetType(out Type type)",
		"page": "Compat & Networking · SoftTypeProbe",
		"href": "./compat-networking.html#soft-type-probe",
		"summary": "Resolves without throwing; sets type to ResolvedType."
	},
	{
		"title": "void Reset()",
		"page": "Compat & Networking · SoftTypeProbe",
		"href": "./compat-networking.html#soft-type-probe",
		"summary": "Clears cached type and re-arms the underlying AssemblyProbe so the next lookup re-subscribes and re-probes."
	},
	{
		"title": "void Dispose()",
		"page": "Compat & Networking · SoftTypeProbe",
		"href": "./compat-networking.html#soft-type-probe",
		"summary": "Permanently unhooks AppDomain.AssemblyLoad and clears cached state (call on plugin shutdown)."
	},
	{
		"title": "SoftModCompat",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Reflection type lookup and guarded runtime Harmony patching for optional third-party integrations."
	},
	{
		"title": "bool TryFindType(string fullTypeName, out Type type)",
		"page": "Compat & Networking · SoftModCompat",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "false (type = null) if null/whitespace. Resolves via Type.GetType and loaded non-dynamic assemblies inside try/catch…"
	},
	{
		"title": "bool TryPatch(Harmony harmony, MethodBase target, MethodInfo prefix = null, MethodInfo postfix = null, MethodInfo transpiler = null, MethodInfo finalizer = null, Action<string> logWarning = null)",
		"page": "Compat & Networking · SoftModCompat",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "false if harmony or target is null, or all four patch handles are null. Calls harmony.Patch(...) in try/catch; on…"
	},
	{
		"title": "bool TryPatch(Harmony harmony, Type patchHolder, MethodBase target, string prefix = null, string postfix = null, string transpiler = null, string finalizer = null, Action<string> logWarning = null)",
		"page": "Compat & Networking · SoftModCompat",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Resolves non-empty method names on patchHolder via AccessTools.Method(patchHolder, name) and delegates to the…"
	},
	{
		"title": "Optional compat example",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#compat-example",
		"summary": ""
	},
	{
		"title": "NetworkMessageExtensions",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#network-message-extensions",
		"summary": "All types in Stationeers.ModKit.Networking (src/Networking/) are omitted when…"
	},
	{
		"title": "void SendToPeers(this INetworkMessage message)",
		"page": "Compat & Networking · NetworkMessageExtensions",
		"href": "./compat-networking.html#network-message-extensions",
		"summary": "SendAll(-1) on server, SendToHost() on client. No-op in singleplayer or if message == null."
	},
	{
		"title": "void SendToPeersExcept(this INetworkMessage message, long exceptClientId)",
		"page": "Compat & Networking · NetworkMessageExtensions",
		"href": "./compat-networking.html#network-message-extensions",
		"summary": "SendAll(exceptClientId) on server, SendToHost() on client. No-op in singleplayer or if message == null."
	},
	{
		"title": "bool SendToClientId(this INetworkMessage message, long clientId)",
		"page": "Compat & Networking · NetworkMessageExtensions",
		"href": "./compat-networking.html#network-message-extensions",
		"summary": "Resolves Client.Find(clientId) on the server and calls message.SendToClient(target). Returns false if message == null…"
	},
	{
		"title": "LaunchPadBooster setup",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#networking-example",
		"summary": ""
	},
	{
		"title": "BoardPayloadMessageBase<TComponent>",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Shared base for state-sync messages targeting a Component on a Thing identified by ReferenceId and carrying a bounded…"
	},
	{
		"title": "long ReferenceId { get; set; }",
		"page": "Compat & Networking · BoardPayloadMessageBase<TComponent>",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Reference ID of the target Thing."
	},
	{
		"title": "string Payload { get; set; }",
		"page": "Compat & Networking · BoardPayloadMessageBase<TComponent>",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Serialised state payload string (defaults to string.Empty)."
	},
	{
		"title": "BoardPayloadMessageBase() / BoardPayloadMessageBase(long referenceId, string payload)",
		"page": "Compat & Networking · BoardPayloadMessageBase<TComponent>",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Parameterless constructor for LaunchPadBooster deserialisation and convenience payload constructor."
	},
	{
		"title": "int MaxPayloadLength { get; }",
		"page": "Compat & Networking · BoardPayloadMessageBase<TComponent>",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Maximum permitted payload string length accepted during Deserialize."
	},
	{
		"title": "bool IsFeatureEnabled { get; }",
		"page": "Compat & Networking · BoardPayloadMessageBase<TComponent>",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Returns true when this feature is enabled under server policy."
	},
	{
		"title": "void Serialize(RocketBinaryWriter writer)",
		"page": "Compat & Networking · BoardPayloadMessageBase<TComponent>",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Writes ReferenceId and Payload."
	},
	{
		"title": "void Deserialize(RocketBinaryReader reader)",
		"page": "Compat & Networking · BoardPayloadMessageBase<TComponent>",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Reads ReferenceId and Payload; marks the message rejected if length exceeds MaxPayloadLength."
	},
	{
		"title": "void Process(long clientId)",
		"page": "Compat & Networking · BoardPayloadMessageBase<TComponent>",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Drops rejected messages or disabled features on the server, resolves the alive Thing and TComponent, and invokes…"
	},
	{
		"title": "void ApplyToBoard(TComponent component, string payload, long clientId)",
		"page": "Compat & Networking · BoardPayloadMessageBase<TComponent>",
		"href": "./compat-networking.html#board-payload-message-base",
		"summary": "Applies the validated payload to the resolved component."
	},
	{
		"title": "StreamPolicyMessageBase",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#stream-policy-message-base",
		"summary": "Shared base for server-to-client stream policy broadcasts carrying a StreamPolicyMode byte and comma-separated domain…"
	},
	{
		"title": "byte Mode { get; set; }",
		"page": "Compat & Networking · StreamPolicyMessageBase",
		"href": "./compat-networking.html#stream-policy-message-base",
		"summary": "Active server StreamPolicyMode byte."
	},
	{
		"title": "string AllowedDomains { get; set; }",
		"page": "Compat & Networking · StreamPolicyMessageBase",
		"href": "./compat-networking.html#stream-policy-message-base",
		"summary": "Comma-separated domain allowlist."
	},
	{
		"title": "string BlockedDomains { get; set; }",
		"page": "Compat & Networking · StreamPolicyMessageBase",
		"href": "./compat-networking.html#stream-policy-message-base",
		"summary": "Comma-separated domain denylist."
	},
	{
		"title": "StreamPolicyMessageBase() / StreamPolicyMessageBase(StreamPolicyMode mode, string allowedDomains, string blockedDomains)",
		"page": "Compat & Networking · StreamPolicyMessageBase",
		"href": "./compat-networking.html#stream-policy-message-base",
		"summary": "Parameterless constructor for deserialisation and typed policy constructor."
	},
	{
		"title": "void Serialize(RocketBinaryWriter writer)",
		"page": "Compat & Networking · StreamPolicyMessageBase",
		"href": "./compat-networking.html#stream-policy-message-base",
		"summary": "Writes Mode, AllowedDomains, and BlockedDomains."
	},
	{
		"title": "void Deserialize(RocketBinaryReader reader)",
		"page": "Compat & Networking · StreamPolicyMessageBase",
		"href": "./compat-networking.html#stream-policy-message-base",
		"summary": "Reads Mode, AllowedDomains, and BlockedDomains."
	},
	{
		"title": "void Process(long clientId)",
		"page": "Compat & Networking · StreamPolicyMessageBase",
		"href": "./compat-networking.html#stream-policy-message-base",
		"summary": "Ignored on the server; on remote clients clamps unknown mode bytes to StreamPolicyMode.Disabled and calls…"
	},
	{
		"title": "void ApplyServerPolicy(StreamPolicyMode mode, string allowedDomains, string blockedDomains)",
		"page": "Compat & Networking · StreamPolicyMessageBase",
		"href": "./compat-networking.html#stream-policy-message-base",
		"summary": "Forwards the sanitised server policy to the subsystem's ServerPolicyConfig."
	},
	{
		"title": "ThingByteSyncMessage",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#thing-byte-sync-message",
		"summary": "Shared base for INetworkMessage types that synchronise a single sanitised byte property keyed by a Thing's ReferenceId…"
	},
	{
		"title": "long ReferenceId { get; set; }",
		"page": "Compat & Networking · ThingByteSyncMessage",
		"href": "./compat-networking.html#thing-byte-sync-message",
		"summary": "Reference ID of the target Thing."
	},
	{
		"title": "byte RawValue { get; set; }",
		"page": "Compat & Networking · ThingByteSyncMessage",
		"href": "./compat-networking.html#thing-byte-sync-message",
		"summary": "Raw byte payload written to and read from the network stream."
	},
	{
		"title": "void Serialize(RocketBinaryWriter writer)",
		"page": "Compat & Networking · ThingByteSyncMessage",
		"href": "./compat-networking.html#thing-byte-sync-message",
		"summary": "Writes ReferenceId and RawValue."
	},
	{
		"title": "void Deserialize(RocketBinaryReader reader)",
		"page": "Compat & Networking · ThingByteSyncMessage",
		"href": "./compat-networking.html#thing-byte-sync-message",
		"summary": "Reads ReferenceId and RawValue."
	},
	{
		"title": "void Process(long clientId)",
		"page": "Compat & Networking · ThingByteSyncMessage",
		"href": "./compat-networking.html#thing-byte-sync-message",
		"summary": "Calls ApplyAndSanitize(ReferenceId, RawValue); on the server relays CreateRelayMessage(ReferenceId…"
	},
	{
		"title": "byte ApplyAndSanitize(long referenceId, byte rawValue)",
		"page": "Compat & Networking · ThingByteSyncMessage",
		"href": "./compat-networking.html#thing-byte-sync-message",
		"summary": "Sanitises and applies rawValue locally (or stores it if not yet spawned), returning the sanitised byte for relay."
	},
	{
		"title": "INetworkMessage CreateRelayMessage(long referenceId, byte sanitizedValue)",
		"page": "Compat & Networking · ThingByteSyncMessage",
		"href": "./compat-networking.html#thing-byte-sync-message",
		"summary": "Creates a fresh relay message carrying sanitizedValue."
	},
	{
		"title": "HeldItemValidation",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#held-item-validation",
		"summary": "Server-side authority, range, held-prefab, and vector sanitisation helpers for client-to-server handheld item and…"
	},
	{
		"title": "bool TryResolveAliveSender(long clientId, out Human sender)",
		"page": "Compat & Networking · HeldItemValidation",
		"href": "./compat-networking.html#held-item-validation",
		"summary": "Resolves Client.Find(clientId)?.RegisteredHuman and returns true only when alive and not dead."
	},
	{
		"title": "bool TryValidateAim(long clientId, DynamicThing item, Vector3 origin, Vector3 direction, Vector3 fallbackOrigin, out Vector3 validatedOrigin, out Vector3 validatedDir, float maxOriginOffsetMeters = 4f)",
		"page": "Compat & Networking · HeldItemValidation",
		"href": "./compat-networking.html#held-item-validation",
		"summary": "Verifies that clientId controls an alive Human holding item (item.RootParentHuman == sender), checks that direction is…"
	},
	{
		"title": "bool IsFinite(Vector3 v)",
		"page": "Compat & Networking · HeldItemValidation",
		"href": "./compat-networking.html#held-item-validation",
		"summary": "true when all three vector components are neither NaN nor infinite."
	},
	{
		"title": "bool TryValidateSenderInRange(long clientId, Vector3 targetPosition, float maxDistanceMeters, out Human sender)",
		"page": "Compat & Networking · HeldItemValidation",
		"href": "./compat-networking.html#held-item-validation",
		"summary": "true when clientId resolves to an alive, non-dead Human within maxDistanceMeters of targetPosition."
	},
	{
		"title": "bool IsHoldingPrefab(Human human, string prefabName)",
		"page": "Compat & Networking · HeldItemValidation",
		"href": "./compat-networking.html#held-item-validation",
		"summary": "true if human is alive and holding a live item whose PrefabName matches prefabName (ordinal) in either LeftHandSlot or…"
	}
];
