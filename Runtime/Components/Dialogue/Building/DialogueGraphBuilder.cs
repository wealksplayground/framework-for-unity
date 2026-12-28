using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Components.Dialogue.Runtime.Branching;
using WealksPlayground.Components.Dialogue.Runtime.Conditional;
using WealksPlayground.Components.Dialogue.Runtime.Conversation;
using WealksPlayground.Components.Dialogue.Runtime.Enums;
using WealksPlayground.Components.Dialogue.Runtime.Import.Enums;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using ImportNode = WealksPlayground.Components.Dialogue.Runtime.Import.Node;
using RuntimeActor = WealksPlayground.Components.Dialogue.Runtime.POCOs.Actor;
using RuntimeEvent = WealksPlayground.Components.Dialogue.Runtime.POCOs.Event;

namespace WealksPlayground.Components.Dialogue.Runtime.Building {
    /// <summary>
    /// Walks an indexed dialogue document into the runtime <see cref="DialogueBase"/> graph. Dialogue nodes
    /// are memoized by id so cycles resolve to the same instance, and forward flow links are wrapped in lazy
    /// <see cref="ConditionalEntry{T}"/> producers so construction never recurses into an unfinished node.
    /// Branch destinations resolve through <see cref="BoolBranch{T}"/> / <see cref="SwitchBranch{T}"/>, and a
    /// subdialogue destination becomes a deferred-loading <see cref="DialogueSubdialogue"/>.
    /// </summary>
    internal sealed class DialogueGraphBuilder {
        // Private variables
        private readonly DialogueDocumentIndex index;
        private readonly DataEvaluator evaluator;
        private readonly DialogueRegistry registry;
        private readonly FileHandlingType fileHandlingType;
        private readonly Dictionary<int, DialogueBase> dialogueCache = new Dictionary<int, DialogueBase>();
        private readonly Dictionary<int, Choice> choiceCache = new Dictionary<int, Choice>();

        internal DialogueGraphBuilder(DialogueDocumentIndex index, DialogueRegistry registry, FileHandlingType fileHandlingType) {
            this.index = index;
            this.registry = registry;
            this.fileHandlingType = fileHandlingType;
            evaluator = new DataEvaluator(index, registry);
        }

        #region Public calls
        /// <summary>Resolves the starting node's flow output to the root dialogue, or <c>null</c> when absent.</summary>
        public DialogueBase Build() {
            var starting = FindStartingNode();
            if (starting == null) {
                Debug.LogError("The dialogue has no starting node.");
                return null;
            }

            var flowOutput = index.PortOf(starting, PortKind.Flow, PortDirectionType.Output, 0);
            if (flowOutput == null) {
                Debug.LogError("The starting node has no flow output.");
                return null;
            }

            var rootEntry = ResolveFlow(flowOutput.Id);
            return rootEntry.IsConditional ? new DialogueBranchRoot(rootEntry) : rootEntry.Value;
        }
        #endregion

        #region Private methods
        private ImportNode FindStartingNode() {
            foreach (var node in index.Nodes)
                if (node.Type == NodeType.Starting) return node;

            return null;
        }

        // Resolves the single flow destination of an output port into a lazy entry, routing through a branch
        // when the destination is a bool/conditional branch node.
        private ConditionalEntry<DialogueBase> ResolveFlow(int outputPortId) {
            var inputs = index.InputsOf(outputPortId);
            if (inputs.Count == 0) return EndEntry();

            var target = index.NodeOfPort(inputs[0]);
            if (target == null) return EndEntry();

            switch (target.Type) {
                case NodeType.BoolBranch: return new ConditionalEntry<DialogueBase>(null, BuildBoolBranch(target));
                case NodeType.ConditionalBranch: return new ConditionalEntry<DialogueBase>(null, BuildSwitchBranch(target));
                default: return new ConditionalEntry<DialogueBase>(() => BuildDialogueBase(target));
            }
        }

        private BoolBranch<DialogueBase> BuildBoolBranch(ImportNode node) {
            var condition = evaluator.BuildCondition(node);
            var trueEntry = ResolveFlowPort(index.PortOf(node, PortKind.Flow, PortDirectionType.Output, 2));
            var falseEntry = ResolveFlowPort(index.PortOf(node, PortKind.Flow, PortDirectionType.Output, 3));
            return new BoolBranch<DialogueBase>($"BoolBranch_{node.Id}", condition, trueEntry, falseEntry);
        }

        private SwitchBranch<DialogueBase> BuildSwitchBranch(ImportNode node) {
            var selector = evaluator.BuildSelector(node);
            var cases = new Dictionary<int, ConditionalEntry<DialogueBase>>();
            foreach (var branch in index.GetBranches(node.Id))
                cases[branch.Value] = ResolveFlow(branch.OutputPortId);

            var defaultEntry = ResolveFlowPort(index.PortOf(node, PortKind.Flow, PortDirectionType.Output, 2));
            return new SwitchBranch<DialogueBase>($"ConditionalBranch_{node.Id}", selector, cases, defaultEntry);
        }

        private DialogueBase BuildDialogueBase(ImportNode node) {
            if (dialogueCache.TryGetValue(node.Id, out var cached)) return cached;

            DialogueBase result = node.Type switch {
                NodeType.LocalizedDialogue => BuildDialogueSimple(node, true),
                NodeType.FreeTextDialogue => BuildDialogueSimple(node, false),
                NodeType.LocalizedDialogueOption => BuildDialogueChoice(node, true),
                NodeType.FreeTextDialogueOption => BuildDialogueChoice(node, false),
                NodeType.Subdialogue => BuildSubdialogue(node),
                _ => null
            };

            if (result != null) dialogueCache[node.Id] = result;
            else Debug.LogError($"Node type '{node.Type}' is not a traversable dialogue.");

            return result;
        }

        private DialogueBase BuildDialogueSimple(ImportNode node, bool localized) {
            var actor = BuildActor(node.Content?.ActorId);
            var mood = MapMood(node.Content?.Mood);
            var nextEntry = ResolveFlowPort(index.PortOf(node, PortKind.Flow, PortDirectionType.Output, 1));

            DialogueSimple dialogue = localized
                ? new DialogueSimple(actor, mood, node.Content?.Section, node.Content?.Label, nextEntry)
                : new DialogueSimple(actor, mood, node.Content?.FreeText, nextEntry);

            ApplyDialogueEvents(dialogue, node);
            return dialogue;
        }

        private DialogueBase BuildDialogueChoice(ImportNode node, bool localized) {
            var actor = BuildActor(node.Content?.ActorId);
            var mood = MapMood(node.Content?.Mood);
            var choices = BuildChoices(index.PortOf(node, PortKind.Flow, PortDirectionType.Output, 1));

            DialogueChoice dialogue = localized
                ? new DialogueChoice(actor, mood, node.Content?.Section, node.Content?.Label, choices)
                : new DialogueChoice(actor, mood, node.Content?.FreeText, choices);

            ApplyDialogueEvents(dialogue, node);
            return dialogue;
        }

        private DialogueBase BuildSubdialogue(ImportNode node) {
            var targetName = node.Content?.TargetDialogueName;
            if (string.IsNullOrEmpty(targetName)) {
                Debug.LogError($"Subdialogue node {node.Id} has no target dialogue name.");
                return null;
            }

            // Captured so the target loads by name from the same fixed root with the same registry and format.
            var capturedRegistry = registry;
            var capturedType = fileHandlingType;
            return new DialogueSubdialogue(() => DialogueStore.LoadDialogue(targetName, capturedRegistry, capturedType));
        }

        private ConditionalEntry<Choice>[] BuildChoices(Import.Port flowOutput) {
            var entries = new List<ConditionalEntry<Choice>>();
            if (flowOutput != null) {
                foreach (var inputPortId in index.InputsOf(flowOutput.Id)) {
                    var optionNode = index.NodeOfPort(inputPortId);
                    if (optionNode != null && IsOptionNode(optionNode.Type))
                        entries.Add(new ConditionalEntry<Choice>(BuildChoice(optionNode)));
                }
            }

            return entries.ToArray();
        }

        private Choice BuildChoice(ImportNode node) {
            if (choiceCache.TryGetValue(node.Id, out var cached)) return cached;

            var localized = node.Type == NodeType.LocalizedOption;
            var nextEntry = ResolveFlowPort(index.PortOf(node, PortKind.Flow, PortDirectionType.Output, 1));
            var choice = localized
                ? new Choice(node.Content?.Section, node.Content?.Label, nextEntry)
                : new Choice(node.Content?.FreeText, nextEntry);

            var onSelectPort = index.PortOf(node, PortKind.Data, PortDirectionType.Input, 2);
            if (onSelectPort != null) choice.SetOnSelectEvents(BuildEvents(onSelectPort.Id));

            choiceCache[node.Id] = choice;
            return choice;
        }

        private void ApplyDialogueEvents(DialogueBase dialogue, ImportNode node) {
            var onEnterPort = index.PortOf(node, PortKind.Data, PortDirectionType.Input, 2);
            var onExitPort = index.PortOf(node, PortKind.Data, PortDirectionType.Input, 3);
            if (onEnterPort != null) dialogue.SetOnEnterEvents(BuildEvents(onEnterPort.Id));
            if (onExitPort != null) dialogue.SetOnExitEvents(BuildEvents(onExitPort.Id));
        }

        private ConditionalEntry<RuntimeEvent>[] BuildEvents(int inputPortId) {
            var entries = new List<ConditionalEntry<RuntimeEvent>>();
            foreach (var outputPortId in index.OutputsOf(inputPortId)) {
                var eventNode = index.NodeOfPort(outputPortId);
                if (eventNode != null && eventNode.Type == NodeType.Event) {
                    var runtimeEvent = BuildEvent(eventNode);
                    if (runtimeEvent != null) entries.Add(new ConditionalEntry<RuntimeEvent>(runtimeEvent));
                }
            }

            return entries.ToArray();
        }

        private RuntimeEvent BuildEvent(ImportNode node) {
            var eventDefinition = index.GetEvent(node.Content?.EntityId ?? -1);
            if (eventDefinition == null) {
                Debug.LogError($"Event node {node.Id} references an unknown event entity.");
                return null;
            }

            var name = eventDefinition.Name;
            var parameters = eventDefinition.Parameters;
            return new RuntimeEvent {
                Name = name,
                Action = () => registry.ProcessEvent(name, evaluator.BuildArguments(parameters, node))
            };
        }

        private RuntimeActor BuildActor(int? actorId) {
            if (!actorId.HasValue) return null;

            var actor = index.GetActor(actorId.Value);
            if (actor == null) return null;

            return new RuntimeActor { Name = actor.Name };
        }
        #endregion

        #region Auxiliar functions
        private ConditionalEntry<DialogueBase> ResolveFlowPort(Import.Port flowOutput) {
            return flowOutput != null ? ResolveFlow(flowOutput.Id) : EndEntry();
        }

        // Both enums share value order, so a mood maps across by value; a missing mood becomes None.
        private static Mood MapMood(ImportMoodType? mood) {
            return mood.HasValue ? (Mood)(int)mood.Value : Mood.None;
        }

        private static bool IsOptionNode(NodeType type) {
            return type == NodeType.LocalizedOption || type == NodeType.FreeTextOption;
        }

        private static ConditionalEntry<DialogueBase> EndEntry() {
            return new ConditionalEntry<DialogueBase>((DialogueBase)null);
        }
        #endregion
    }
}
