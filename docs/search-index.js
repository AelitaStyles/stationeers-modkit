/* Auto-generated static search index for local file:// and GitHub Pages docs. */
window.DOCS_INDEX = [
	{
		"title": "AssemblyProbe",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Without a compile-time reference or [BepInDependency] attribute, BepInEx may load an optional third-party mod after your…"
	},
	{
		"title": "bool ShouldProbe()",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Compares AppDomain.CurrentDomain.GetAssemblies().Length against the last recorded count. Returns false if unchanged; otherwise…"
	},
	{
		"title": "void ProbeIfNeeded(Action probe)",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Invokes probe() when probe != null && ShouldProbe()."
	},
	{
		"title": "void Reset()",
		"page": "Compat & Networking · AssemblyProbe",
		"href": "./compat-networking.html#assembly-probe",
		"summary": "Resets the recorded assembly count to -1 so the next call to ShouldProbe() returns true."
	},
	{
		"title": "SoftModCompat",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Wraps HarmonyLib.AccessTools type lookup and runtime Harmony patching so optional third-party integrations fail softly when…"
	},
	{
		"title": "bool TryFindType(string fullTypeName, out Type type)",
		"page": "Compat & Networking · SoftModCompat",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Returns false (with type = null) if fullTypeName is null/whitespace. Otherwise resolves via AccessTools.TypeByName(fullTypeName)…"
	},
	{
		"title": "bool TryPatch(Harmony harmony, MethodBase target, MethodInfo prefix = null, MethodInfo postfix = null, MethodInfo transpiler = null, MethodInfo finalizer = null, Action<string> logWarning = null)",
		"page": "Compat & Networking · SoftModCompat",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Returns false if harmony or target is null, or if all four patch handles are null. Applies harmony.Patch(...) inside a…"
	},
	{
		"title": "bool TryPatch(Harmony harmony, Type patchHolder, MethodBase target, string prefix = null, string postfix = null, string transpiler = null, string finalizer = null, Action<string> logWarning = null)",
		"page": "Compat & Networking · SoftModCompat",
		"href": "./compat-networking.html#soft-mod-compat",
		"summary": "Resolves each non-null method name on patchHolder via AccessTools.Method(patchHolder, name) and delegates to the MethodInfo…"
	},
	{
		"title": "Optional compat example",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#compat-example",
		"summary": ""
	},
	{
		"title": "MajorMinorVersionValidator",
		"page": "Compat & Networking",
		"href": "./compat-networking.html#version-validator",
		"summary": "Compiled only when StationeersModKitNetworking is not false. Client-only mods without a LaunchPadBooster reference should set…"
	},
	{
		"title": "MajorMinorVersionValidator(string localVersion)",
		"page": "Compat & Networking · MajorMinorVersionValidator",
		"href": "./compat-networking.html#version-validator",
		"summary": "Initialises the validator for localVersion (treating null as string.Empty) and pre-parses its Major and Minor components via…"
	},
	{
		"title": "bool ValidateVersion(string remoteVersion)",
		"page": "Compat & Networking · MajorMinorVersionValidator",
		"href": "./compat-networking.html#version-validator",
		"summary": "Returns true if both local and remote versions parse and share the same Major and Minor values. Falls back to exact…"
	},
	{
		"title": "static bool TryParseMajorMinor(string versionString, out int major, out int minor)",
		"page": "Compat & Networking · MajorMinorVersionValidator",
		"href": "./compat-networking.html#version-validator",
		"summary": "Sets major = 0 and minor = 0, returning false for null/whitespace or unparseable strings. Strips any pre-release (-) or build…"
	},
	{
		"title": "1.2.0",
		"page": "Compat & Networking · MajorMinorVersionValidator",
		"href": "./compat-networking.html#version-validator",
		"summary": "Both parse to Major 1, Minor 2; patch differences are allowed."
	},
	{
		"title": "1.2.0-beta.1+g9a1b2c",
		"page": "Compat & Networking · MajorMinorVersionValidator",
		"href": "./compat-networking.html#version-validator",
		"summary": "- pre-release and + metadata suffixes are stripped before parsing Major.Minor."
	},
	{
		"title": "dev-local",
		"page": "Compat & Networking · MajorMinorVersionValidator",
		"href": "./compat-networking.html#version-validator",
		"summary": "Unparseable strings fall back to exact ordinal comparison."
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
		"summary": "Clone stationeers-modkit beside your mod repository (or pass -p:StationeersModKitDir=/path/to/stationeers-modkit at build time):"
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
		"summary": "Coordinates three teardown phases: clearing per-world state on WorldManager.ClearWorld, dropping static prefab/material caches…"
	},
	{
		"title": "void OnClearWorld(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers a callback for RunClearWorld (typically triggered from a WorldManager.ClearWorld postfix). Ignores null and duplicates."
	},
	{
		"title": "void OnClearPrefabs(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers a callback for RunClearPrefabs (typically triggered from a Prefab.Clear postfix). Ignores null and duplicates."
	},
	{
		"title": "void OnShutdown(Action callback)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Registers a callback for RunShutdown (typically triggered from plugin OnDestroy). Ignores null and duplicates."
	},
	{
		"title": "void RunClearWorld(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Snapshots and invokes all world-clear callbacks in registration order. Catches exceptions per callback and forwards them to…"
	},
	{
		"title": "void RunClearPrefabs(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Snapshots and invokes all prefab-clear callbacks in registration order. Catches exceptions per callback and forwards them to…"
	},
	{
		"title": "void RunShutdown(Action<Exception> onError = null)",
		"page": "Lifecycle & Lifetime · ModLifecycle",
		"href": "./lifecycle.html#mod-lifecycle",
		"summary": "Snapshots and invokes all shutdown callbacks in reverse registration order. Catches exceptions per callback and forwards them to…"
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
		"summary": "Extension guards for checking whether a cached Thing or UnityEngine.Object is still alive, float sanitisation for IC10/network…"
	},
	{
		"title": "bool IsAlive(this Thing thing)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Returns true when thing != null && !thing.BeingDestroyed. Catches both destroyed Unity objects and Stationeers Thing instances…"
	},
	{
		"title": "bool IsAlive(this UnityEngine.Object obj)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Returns true when obj != null, invoking Unity's overloaded equality operator so destroyed native objects evaluate to false."
	},
	{
		"title": "float SanitizeFloat(float value, float fallback, float min, float max)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Returns fallback if value is float.NaN or infinite (float.IsInfinity); otherwise clamps value to the inclusive range [min, max]."
	},
	{
		"title": "DateTime ParseBuildTime(string isoTimestamp)",
		"page": "Lifecycle & Lifetime · ThingLifetime",
		"href": "./lifecycle.html#thing-lifetime",
		"summary": "Parses a UTC ISO-8601 timestamp using CultureInfo.InvariantCulture and DateTimeStyles.RoundtripKind. Returns DateTime.MinValue…"
	},
	{
		"title": "Usage examples",
		"page": "Lifecycle & Lifetime",
		"href": "./lifecycle.html#thing-lifetime-examples",
		"summary": ""
	}
];
