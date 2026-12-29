// SPDX-License-Identifier: AGPL-3.0-only
using System.CommandLine;
using System.Reflection;

using HarmonyLib;

using MetaMystia.ConsoleSystem.Commands;
using MetaMystia.ConsoleSystem;

using UnityEngine;

namespace MetaMystia.Extensions.AddonKit;

public static class CommandRegistrationBridge
{
    private const string RegistrationsKey = "Commands.Registrations";
    private const string RootKey = "Commands.Root";
    private const string PatchKey = "Commands.Patched";
#if ADDONKIT_PROJECT_LINK
    private const string LinkPatchKey = "Commands.LinkPatched";
    private const string ProjectLinkName = "MetaMystia.Extensions";
    private const string ProjectUrl = "https://github.com/MetaMystia/MetaMystia.Extensions";
#endif

    public static void Install(Harmony harmony, Action<RootCommand> registration)
    {
        ArgumentNullException.ThrowIfNull(harmony);
        ArgumentNullException.ThrowIfNull(registration);
        var state = AddonSharedState.Data;
        RootCommand? existingRoot;
        lock (state)
        {
            if (!state.ContainsKey(PatchKey))
            {
                MethodInfo target = AccessTools.Method(typeof(GeneralCommands), nameof(GeneralCommands.Register))
                    ?? throw new MissingMethodException(typeof(GeneralCommands).FullName, nameof(GeneralCommands.Register));
                MethodInfo postfix = AccessTools.Method(typeof(CommandRegistrationBridge), nameof(ApplyRegisteredCommands))
                    ?? throw new MissingMethodException(typeof(CommandRegistrationBridge).FullName, nameof(ApplyRegisteredCommands));
                harmony.Patch(target, postfix: new HarmonyMethod(postfix));
                state[PatchKey] = true;
            }
            if (!state.TryGetValue(RegistrationsKey, out var value))
                state[RegistrationsKey] = value = new List<Action<RootCommand>>();
            var registrations = (List<Action<RootCommand>>)value;
            if (!registrations.Contains(registration))
                registrations.Add(registration);
            existingRoot = state.GetValueOrDefault(RootKey) as RootCommand;
        }
        if (existingRoot != null)
            registration(existingRoot);
    }

    private static void ApplyRegisteredCommands(RootCommand root)
    {
        var state = AddonSharedState.Data;
        Action<RootCommand>[] callbacks;
        lock (state)
        {
            state[RootKey] = root;
            callbacks = state.TryGetValue(RegistrationsKey, out var value)
                ? ((List<Action<RootCommand>>)value).ToArray() : [];
        }
        foreach (var callback in callbacks)
            callback(root);
    }

#if ADDONKIT_PROJECT_LINK
    public static void InstallProjectLink(Harmony harmony)
    {
        ArgumentNullException.ThrowIfNull(harmony);
        var state = AddonSharedState.Data;
        lock (state)
        {
            if (state.ContainsKey(LinkPatchKey))
                return;
            MethodInfo target = AccessTools.Method(typeof(LinkCommands), nameof(LinkCommands.Register))
                ?? throw new MissingMethodException(typeof(LinkCommands).FullName, nameof(LinkCommands.Register));
            MethodInfo postfix = AccessTools.Method(typeof(CommandRegistrationBridge), nameof(AddProjectLink))
                ?? throw new MissingMethodException(typeof(CommandRegistrationBridge).FullName, nameof(AddProjectLink));
            harmony.Patch(target, postfix: new HarmonyMethod(postfix));
            state[LinkPatchKey] = true;
        }
    }

    private static void AddProjectLink(RootCommand root)
    {
        AddonLocalization.Initialize();
        string description = AddonLocalization.Get(AddonText.ProjectLinkDescription);
        string message = $"{ConsoleFormat.Ok(description)} {ConsoleFormat.Dim(ProjectUrl)}";
        Command command = ProjectLinkCommand.Create(ProjectLinkName, description, ProjectUrl, message, Application.OpenURL,
            (context, text) => context.Log(text));
        ProjectLinkCommand.AddToLink(root, command);
    }
#endif
}
