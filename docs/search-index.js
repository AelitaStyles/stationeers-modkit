/* Auto-generated static search index for local file:// and GitHub Pages docs. */
window.DOCS_INDEX = [
	{
		"title": "AssemblyProbe",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Without a compile-time reference or [BepInDependency] attribute, BepInEx may load an optional third-party mod after…"
	},
	{
		"title": "bool ShouldProbe()",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Lazily subscribes to AppDomain.AssemblyLoad and returns true on first call or whenever a new assembly has loaded since…"
	},
	{
		"title": "void ProbeIfNeeded(Action probe)",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Invokes probe() when probe != null && ShouldProbe() ."
	},
	{
		"title": "void Reset()",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Marks the probe dirty so the next call to ShouldProbe() returns true ."
	},
	{
		"title": "void Dispose()",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Unsubscribes from AppDomain.AssemblyLoad and resets the dirty flag (call on plugin shutdown)."
	},
	{
		"title": "SoftModCompat",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Wraps HarmonyLib.AccessTools type lookup and runtime Harmony patching so optional third-party integrations fail softly…"
	},
	{
		"title": "bool TryFindType(string fullTypeName, out Type type)",
		"page": "Compat & Networking · SoftModCompat",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Returns false (with type = null ) if fullTypeName is null/whitespace. Otherwise resolves via…"
	},
	{
		"title": "bool TryPatch(Harmony harmony, MethodBase target, MethodInfo prefix = null, MethodInfo postfix = null, MethodInfo transpiler = null, MethodInfo finalizer = null, Action<string> logWarning = null)",
		"page": "Compat & Networking · SoftModCompat",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Returns false if harmony or target is null , or if all four patch handles are null . Applies harmony.Patch(...) inside…"
	},
	{
		"title": "bool TryPatch(Harmony harmony, Type patchHolder, MethodBase target, string prefix = null, string postfix = null, string transpiler = null, string finalizer = null, Action<string> logWarning = null)",
		"page": "Compat & Networking · SoftModCompat",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Resolves each non-null method name on patchHolder via AccessTools.Method(patchHolder, name) and delegates to the…"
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
		"summary": "Compiled only when StationeersModKitNetworking is not false . Client-only mods without a LaunchPadBooster reference…"
	},
	{
		"title": "void SendToPeers(this INetworkMessage message)",
		"page": "Compat & Networking · NetworkMessageExtensions",
		"href": "./compat-networking.html#network-message-extensions",
		"summary": "Sends message via SendAll(-1) when running on the server, or via SendToHost() when running as a client. Safe no-op in…"
	},
	{
		"title": "LaunchPadBooster setup",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#networking-example",
		"summary": "Stationeers Mod Kit · Namespace Stationeers.ModKit · MIT Licence"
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
		"summary": "Clone stationeers-modkit beside your mod repository (or pass -p:StationeersModKitDir=/path/to/stationeers-modkit at…"
	},
	{
		"title": "Quick start",
		"page": "Overview",
		"href": "./index.html#quick-start",
		"summary": "Stationeers Mod Kit · Namespace Stationeers.ModKit · MIT Licence"
	},
	{
		"title": "ModLifecycle",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Coordinates three teardown phases: clearing per-world state on WorldManager.ClearWorld , dropping static…"
	},
	{
		"title": "void OnClearWorld(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers a callback for RunClearWorld (typically triggered from a WorldManager.ClearWorld postfix). Ignores null and…"
	},
	{
		"title": "void OnClearPrefabs(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers a callback for RunClearPrefabs (typically triggered from a Prefab.Clear postfix). Ignores null and duplicates."
	},
	{
		"title": "void OnPrefabsLoaded(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers a callback for RunPrefabsLoaded (triggered via Prefab.OnPrefabsLoaded ). Ignores null and duplicates."
	},
	{
		"title": "void OnShutdown(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers a callback for RunShutdown (typically triggered from plugin OnDestroy ). Ignores null and duplicates."
	},
	{
		"title": "void RunClearWorld(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Snapshots and invokes all world-clear callbacks in registration order. Catches exceptions per callback and forwards…"
	},
	{
		"title": "void RunClearPrefabs(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Snapshots and invokes all prefab-clear callbacks in registration order. Catches exceptions per callback and forwards…"
	},
	{
		"title": "void RunPrefabsLoaded(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Snapshots and invokes all prefabs-loaded callbacks in registration order. Catches exceptions per callback and forwards…"
	},
	{
		"title": "void RunShutdown(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Snapshots and invokes all shutdown callbacks in reverse registration order. Catches exceptions per callback and…"
	},
	{
		"title": "void Patch(Harmony harmony, Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Automatically patches WorldManager.ClearWorld , Prefab.Clear , and subscribes to Prefab.OnPrefabsLoaded for this…"
	},
	{
		"title": "void Clear()",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Removes all callbacks from the world-clear, prefab-clear, and shutdown lists on this instance."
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
		"summary": "Extension guards for checking whether a cached Thing or UnityEngine.Object is still alive, float sanitisation for…"
	},
	{
		"title": "bool IsAlive(this Thing thing)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Returns true when thing != null && !thing.BeingDestroyed . Catches both destroyed Unity objects and Stationeers Thing…"
	},
	{
		"title": "bool IsAlive(this UnityEngine.Object obj)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Returns true when obj != null , invoking Unity's overloaded equality operator so destroyed native objects evaluate to…"
	},
	{
		"title": "bool IsAlive(object obj)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Lifetime guard for reflection-held objects: checks non-null, destroyed UnityEngine.Object , and Thing.BeingDestroyed ."
	},
	{
		"title": "bool IsVisibleToCamera(this Thing thing, float maxDistance = 48f)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Returns true when thing is alive, unoccluded, within maxDistance metres of Camera.main , and roughly in front of the…"
	},
	{
		"title": "float SanitizeFloat(float value, float fallback, float min, float max)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Returns fallback if value is float.NaN or infinite ( float.IsInfinity ); otherwise clamps value to the inclusive range…"
	},
	{
		"title": "DateTime ParseBuildTime(string isoTimestamp)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Parses a UTC ISO-8601 timestamp using CultureInfo.InvariantCulture and DateTimeStyles.RoundtripKind . Returns…"
	},
	{
		"title": "Usage examples",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#thing-lifetime-examples",
		"summary": ""
	},
	{
		"title": "LogicValueHelper & PayloadEncoding",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#core-utilities",
		"summary": ""
	},
	{
		"title": "int LogicValueHelper.ClampToInt(double value)",
		"page": "Lifecycle & Lifetime · LogicValueHelper & PayloadEncoding",
		"href": "./lifecycle.html#core-utilities",
		"summary": "Rounds and clamps an IC10 double to int bounds without overflow. Returns 0 for double.NaN ."
	},
	{
		"title": "int LogicValueHelper.ClampToInt(double value, int min, int max)",
		"page": "Lifecycle & Lifetime · LogicValueHelper & PayloadEncoding",
		"href": "./lifecycle.html#core-utilities",
		"summary": "Rounds and clamps value to the inclusive range [min, max] . Returns min for double.NaN ."
	},
	{
		"title": "string PayloadEncoding.Encode(string value)",
		"page": "Lifecycle & Lifetime · LogicValueHelper & PayloadEncoding",
		"href": "./lifecycle.html#core-utilities",
		"summary": "Encodes a string as UTF-8 Base64 so delimiter characters never break separated payloads."
	},
	{
		"title": "string PayloadEncoding.Decode(string encoded, string defaultValue = \"\")",
		"page": "Lifecycle & Lifetime · LogicValueHelper & PayloadEncoding",
		"href": "./lifecycle.html#core-utilities",
		"summary": "Decodes a UTF-8 Base64 token, returning defaultValue on null, empty, or malformed input."
	},
	{
		"title": "bool PayloadEncoding.TryDecode(string encoded, out string decoded)",
		"page": "Lifecycle & Lifetime · LogicValueHelper & PayloadEncoding",
		"href": "./lifecycle.html#core-utilities",
		"summary": "Attempts to decode a UTF-8 Base64 token, returning false when null, empty, or malformed."
	},
	{
		"title": "ThingStatePersistence",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#thing-state-persistence",
		"summary": "Stores mod metadata inside vanilla or third-party ThingSaveData.States using a prefixed InteractableState entry…"
	},
	{
		"title": "void Write(ThingSaveData saveData, string prefix, string payload)",
		"page": "Lifecycle & Lifetime · ThingStatePersistence",
		"href": "./lifecycle.html#thing-state-persistence",
		"summary": "Replaces any existing entries matching prefix with a single entry carrying payload ."
	},
	{
		"title": "void Remove(ThingSaveData saveData, string prefix)",
		"page": "Lifecycle & Lifetime · ThingStatePersistence",
		"href": "./lifecycle.html#thing-state-persistence",
		"summary": "Removes all entries whose StateName starts with prefix ."
	},
	{
		"title": "bool TryRead(ThingSaveData saveData, string prefix, out string payload)",
		"page": "Lifecycle & Lifetime · ThingStatePersistence",
		"href": "./lifecycle.html#thing-state-persistence",
		"summary": "Reads the payload suffix of the first matching entry."
	},
	{
		"title": "bool WriteXml<T>(ThingSaveData saveData, string prefix, T value, Action<string> logWarning = null)",
		"page": "Lifecycle & Lifetime · ThingStatePersistence",
		"href": "./lifecycle.html#thing-state-persistence",
		"summary": "XML-serialises value (using a cached XmlSerializer ) into a Base64-encoded entry under prefix ."
	},
	{
		"title": "bool TryReadXml<T>(ThingSaveData saveData, string prefix, out T value, Action<string> logWarning = null)",
		"page": "Lifecycle & Lifetime · ThingStatePersistence",
		"href": "./lifecycle.html#thing-state-persistence",
		"summary": "Reads and XML-deserialises a Base64-encoded entry under prefix , returning false if missing or malformed."
	},
	{
		"title": "BinaryIoHelper",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#binary-io-helper",
		"summary": ""
	},
	{
		"title": "void WriteByteArray(RocketBinaryWriter writer, byte[] data)",
		"page": "Lifecycle & Lifetime · BinaryIoHelper",
		"href": "./lifecycle.html#binary-io-helper",
		"summary": "Writes a length-prefixed byte array to writer , encoding null as length 0 ."
	},
	{
		"title": "byte[] ReadByteArray(RocketBinaryReader reader, int maxAllowed)",
		"page": "Lifecycle & Lifetime · BinaryIoHelper",
		"href": "./lifecycle.html#binary-io-helper",
		"summary": "Reads a length-prefixed byte array, returning Array.Empty<byte>() if non-positive or exceeding maxAllowed ."
	},
	{
		"title": "UnitFormatting & KeyLabelFormatter",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#formatting-helpers",
		"summary": ""
	},
	{
		"title": "string UnitFormatting.FormatPowerWatts(float watts)",
		"page": "Lifecycle & Lifetime · UnitFormatting & KeyLabelFormatter",
		"href": "./lifecycle.html#formatting-helpers",
		"summary": "Formats electrical power in W , kW , or MW with adaptive precision."
	},
	{
		"title": "string UnitFormatting.FormatPressureKpa(double kPa)",
		"page": "Lifecycle & Lifetime · UnitFormatting & KeyLabelFormatter",
		"href": "./lifecycle.html#formatting-helpers",
		"summary": "Formats kilopascals with adaptive decimal precision."
	},
	{
		"title": "string UnitFormatting.FormatCelsiusFromKelvin(double kelvin)",
		"page": "Lifecycle & Lifetime · UnitFormatting & KeyLabelFormatter",
		"href": "./lifecycle.html#formatting-helpers",
		"summary": "Converts Kelvin to Celsius with one decimal place, or \"-\" for vacuum/invalid readings."
	},
	{
		"title": "string UnitFormatting.FormatDistanceMetres(float metres)",
		"page": "Lifecycle & Lifetime · UnitFormatting & KeyLabelFormatter",
		"href": "./lifecycle.html#formatting-helpers",
		"summary": "Formats distances in metres ( m ) or kilometres ( km ), or \"?\" for invalid values."
	},
	{
		"title": "string UnitFormatting.FormatLogicValue(double value)",
		"page": "Lifecycle & Lifetime · UnitFormatting & KeyLabelFormatter",
		"href": "./lifecycle.html#formatting-helpers",
		"summary": "Formats an IC10 logic double cleanly, omitting trailing zeroes on whole numbers."
	},
	{
		"title": "string KeyLabelFormatter.FormatKeyName(KeyCode key)",
		"page": "Lifecycle & Lifetime · UnitFormatting & KeyLabelFormatter",
		"href": "./lifecycle.html#formatting-helpers",
		"summary": "Formats a Unity KeyCode into a compact display label (normalising left/right Shift, Ctrl, and Alt)."
	}
];
