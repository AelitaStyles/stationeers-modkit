// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Util.Commands;

namespace Stationeers.ModKit;

public sealed partial class ModLifecycle {
	private ModLifecycleCommands _commands;

	/// <summary>
	/// Registers a Stationeers console command with <see cref="CommandLine"/> (if not already present)
	/// and tracks its key for automatic removal on <see cref="Clear"/> or <see cref="Dispose"/>.
	/// </summary>
	public bool RegisterConsoleCommand(string key, CommandBase command) {
		if (string.IsNullOrWhiteSpace(key) || command == null) {
			return false;
		}
		lock (_gate) {
			_commands ??= new ModLifecycleCommands();
			return _commands.Register(key, command);
		}
	}

	partial void DetachCommands() {
		ModLifecycleCommands commands;
		lock (_gate) {
			commands = _commands;
			_commands = null;
		}
		commands?.UnregisterAll();
	}
}

/// <summary>
/// Tracks console command registrations owned by a <see cref="ModLifecycle"/> instance so
/// <see cref="ModLifecycle"/> stays decoupled from <see cref="CommandLine"/>.
/// </summary>
internal sealed class ModLifecycleCommands {
	private readonly List<string> _registeredKeys = new();

	internal bool Register(string key, CommandBase command) {
		if (CommandLine.CommandsMap != null && CommandLine.CommandsMap.ContainsKey(key)) {
			return false;
		}
		CommandLine.AddCommand(key, command);
		if (!_registeredKeys.Contains(key)) {
			_registeredKeys.Add(key);
		}
		return true;
	}

	internal void UnregisterAll() {
		for (int i = _registeredKeys.Count - 1; i >= 0; i--) {
			try {
				CommandLine._commandsMap?.Remove(_registeredKeys[i]);
			} catch {
				// Ignore teardown errors if CommandLine has already been torn down.
			}
		}
		_registeredKeys.Clear();
	}
}
