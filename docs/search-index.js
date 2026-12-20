/* Auto-generated static search index for local file:// and GitHub Pages docs. */
window.DOCS_INDEX = [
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
		"summary": "Lazily hooks AppDomain.AssemblyLoad. Returns true on first call or after a non-dynamic assembly loads, atomically…"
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
		"summary": "Marks dirty; next ShouldProbe() returns true."
	},
	{
		"title": "void Dispose()",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Unhooks AppDomain.AssemblyLoad and resets dirty flag (call on plugin shutdown)."
	},
	{
		"title": "SoftTypeProbe",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#soft-type-probe",
		"summary": "Cached presence check and Type resolver for one optional external type. Wraps AssemblyProbe and…"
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
		"summary": "Resolved Type, or null if absent. Cached once found."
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
		"summary": "Clears cached type and marks the underlying AssemblyProbe dirty."
	},
	{
		"title": "void Dispose()",
		"page": "Compat & Networking · SoftTypeProbe",
		"href": "./compat-networking.html#soft-type-probe",
		"summary": "Unhooks AppDomain.AssemblyLoad and clears cached state (call on plugin shutdown)."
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
		"summary": "Omitted when <StationeersModKitNetworking>false</StationeersModKitNetworking> is set above the <Import> in your .csproj."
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
		"title": "LaunchPadBooster setup",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#networking-example",
		"summary": ""
	},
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
		"summary": "Clone stationeers-modkit beside your mod repo (or pass -p:StationeersModKitDir=/path/to/stationeers-modkit):"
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
		"summary": "Per-mod callback registry for WorldManager.ClearWorld, Prefab.Clear, Prefab.OnPrefabsLoaded…"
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
		"summary": "Throws ArgumentNullException if harmony is null. Patches WorldManager.ClearWorld, Prefab.Clear…"
	},
	{
		"title": "void Clear()",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Clears all callbacks and detaches from Harmony dispatch (unpatching Harmony and unsubscribing from…"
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
		"summary": "Alive guards for Thing and UnityEngine.Object, float sanitisation, and UTC ISO-8601 build timestamp parsing."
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
		"summary": "true if alive, unoccluded, within maxDistance metres of Camera.main, and roughly in front of the camera. false for NaN…"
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
		"summary": "Lazy MonoBehaviour singleton on a DontDestroyOnLoad GameObject."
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
		"summary": "Thread-safe, deduplicated queue for marshalling off-thread simulation/IC10 updates onto the Unity main thread with…"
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
		"summary": "Held-item scroll cycling, passive tooltips, plain-string DelayedActionInstance failures, and recursive slot search."
	},
	{
		"title": "void IScrollCycleItem.OnScrollCycle(int delta)",
		"page": "Core Utilities · IScrollCycleItem & InteractionHelper",
		"href": "./utilities.html#interaction-helper",
		"summary": "Called when scrolled in the active hand (+1 next, -1 previous)."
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
		"title": "Thing.DelayedActionInstance InteractionHelper.DelayedActionFailure(string actionMessage, string reason)",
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
		"title": "LogicValueHelper & PayloadEncoding",
		"page": "Core Utilities",
		"href": "./utilities.html#core-utilities",
		"summary": ""
	},
	{
		"title": "int LogicValueHelper.ClampToInt(double value)",
		"page": "Core Utilities · LogicValueHelper & PayloadEncoding",
		"href": "./utilities.html#core-utilities",
		"summary": "Rounds and clamps to int bounds without overflow. NaN returns 0."
	},
	{
		"title": "int LogicValueHelper.ClampToInt(double value, int min, int max)",
		"page": "Core Utilities · LogicValueHelper & PayloadEncoding",
		"href": "./utilities.html#core-utilities",
		"summary": "Rounds and clamps to inclusive [min, max]. NaN returns min."
	},
	{
		"title": "string PayloadEncoding.Encode(string value)",
		"page": "Core Utilities · LogicValueHelper & PayloadEncoding",
		"href": "./utilities.html#core-utilities",
		"summary": "UTF-8 Base64 encodes a string for delimiter-safe payloads."
	},
	{
		"title": "string PayloadEncoding.Decode(string encoded, string defaultValue = \"\")",
		"page": "Core Utilities · LogicValueHelper & PayloadEncoding",
		"href": "./utilities.html#core-utilities",
		"summary": "Decodes UTF-8 Base64; returns defaultValue on null, empty, or malformed input."
	},
	{
		"title": "bool PayloadEncoding.TryDecode(string encoded, out string decoded)",
		"page": "Core Utilities · LogicValueHelper & PayloadEncoding",
		"href": "./utilities.html#core-utilities",
		"summary": "Decodes UTF-8 Base64; returns false on null, empty, or malformed input."
	},
	{
		"title": "ThingStatePersistence",
		"page": "Core Utilities",
		"href": "./utilities.html#thing-state-persistence",
		"summary": "Stores mod data in vanilla or third-party ThingSaveData.States via a prefixed InteractableState entry (Stationeers…"
	},
	{
		"title": "void Write(ThingSaveData saveData, string prefix, string payload)",
		"page": "Core Utilities · ThingStatePersistence",
		"href": "./utilities.html#thing-state-persistence",
		"summary": "Replaces entries matching prefix with one entry carrying payload."
	},
	{
		"title": "void Remove(ThingSaveData saveData, string prefix)",
		"page": "Core Utilities · ThingStatePersistence",
		"href": "./utilities.html#thing-state-persistence",
		"summary": "Removes all entries whose StateName starts with prefix."
	},
	{
		"title": "bool TryRead(ThingSaveData saveData, string prefix, out string payload)",
		"page": "Core Utilities · ThingStatePersistence",
		"href": "./utilities.html#thing-state-persistence",
		"summary": "Reads the payload suffix of the first matching entry."
	},
	{
		"title": "bool WriteXml<T>(ThingSaveData saveData, string prefix, T value, Action<string> logWarning = null)",
		"page": "Core Utilities · ThingStatePersistence",
		"href": "./utilities.html#thing-state-persistence",
		"summary": "XML-serialises value (cached XmlSerializer) to a Base64 entry under prefix."
	},
	{
		"title": "bool TryReadXml<T>(ThingSaveData saveData, string prefix, out T value, Action<string> logWarning = null)",
		"page": "Core Utilities · ThingStatePersistence",
		"href": "./utilities.html#thing-state-persistence",
		"summary": "Reads and deserialises a Base64 XML entry under prefix; false if missing or malformed."
	},
	{
		"title": "BinaryIoHelper",
		"page": "Core Utilities",
		"href": "./utilities.html#binary-io-helper",
		"summary": ""
	},
	{
		"title": "void WriteByteArray(RocketBinaryWriter writer, byte[] data)",
		"page": "Core Utilities · BinaryIoHelper",
		"href": "./utilities.html#binary-io-helper",
		"summary": "Writes length-prefixed byte array (null writes length 0)."
	},
	{
		"title": "byte[] ReadByteArray(RocketBinaryReader reader, int maxAllowed)",
		"page": "Core Utilities · BinaryIoHelper",
		"href": "./utilities.html#binary-io-helper",
		"summary": "Reads length-prefixed byte array; returns Array.Empty<byte>() if length <= 0 or > maxAllowed."
	},
	{
		"title": "void WriteIdBytePairs<T>(RocketBinaryWriter writer, IReadOnlyCollection<KeyValuePair<long, T>> entries, Func<T, byte> toByte)",
		"page": "Core Utilities · BinaryIoHelper",
		"href": "./utilities.html#binary-io-helper",
		"summary": "Writes count-prefixed (Int64, Byte) pairs (null writes count 0)."
	},
	{
		"title": "bool ReadIdBytePairs(RocketBinaryReader reader, int maxAllowed, Action<long, byte> onEntry)",
		"page": "Core Utilities · BinaryIoHelper",
		"href": "./utilities.html#binary-io-helper",
		"summary": "Reads count-prefixed (Int64, Byte) pairs, invoking onEntry for each. Returns false without reading if count < 0 or >…"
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
		"summary": "Formats kPa with adaptive decimal precision."
	},
	{
		"title": "string UnitFormatting.FormatPressureCompact(double kPa)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Compact pressure: kPa below 1000, MPa at 1000+; returns \"0 kPa\" if negative or invalid."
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
		"summary": "Distance in m or km, or \"?\" if invalid."
	},
	{
		"title": "string UnitFormatting.FormatLogicValue(double value)",
		"page": "Core Utilities · UnitFormatting & KeyLabelFormatter",
		"href": "./utilities.html#formatting-helpers",
		"summary": "Formats IC10 double without trailing zeroes on whole numbers."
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
	}
];
