using System;
using System.Collections.Generic;
using WealksPlayground.Components.Dialogue.Runtime.Import;
using WealksPlayground.Components.Dialogue.Runtime.Import.Enums;
using ImportDialogue = WealksPlayground.Components.Dialogue.Runtime.Import.Dialogue;

namespace WealksPlayground.Components.Dialogue.Runtime.Building {
    /// <summary>
    /// Flattens an imported <see cref="DialogueDocument"/> into the lookups the builder and the data
    /// evaluator need: nodes and their owning ports by id, the port relations in both directions, and the
    /// referenced entities keyed by id. The document always carries exactly one dialogue graph.
    /// </summary>
    internal sealed class DialogueDocumentIndex {
        // Public properties
        public IReadOnlyList<Node> Nodes => dialogue.Nodes;

        // Private variables
        private readonly ImportDialogue dialogue;
        private readonly Dictionary<int, Node> nodeByPortId = new Dictionary<int, Node>();
        private readonly Dictionary<int, List<int>> inputsByOutputPort = new Dictionary<int, List<int>>();
        private readonly Dictionary<int, List<int>> outputsByInputPort = new Dictionary<int, List<int>>();
        private readonly Dictionary<int, Actor> actorsById = new Dictionary<int, Actor>();
        private readonly Dictionary<int, Event> eventsById = new Dictionary<int, Event>();
        private readonly Dictionary<int, Function> functionsById = new Dictionary<int, Function>();
        private readonly Dictionary<int, List<Branch>> branchesByNode = new Dictionary<int, List<Branch>>();

        internal DialogueDocumentIndex(DialogueDocument document) {
            dialogue = document.Dialogues[0];
            Index(document);
        }

        #region Public calls
        /// <summary>The node that owns <paramref name="portId"/>, or <c>null</c> when unknown.</summary>
        public Node NodeOfPort(int portId) {
            return nodeByPortId.TryGetValue(portId, out var node) ? node : null;
        }

        /// <summary>The actor entity for <paramref name="actorId"/>, or <c>null</c> when unknown.</summary>
        public Actor GetActor(int actorId) {
            return actorsById.TryGetValue(actorId, out var actor) ? actor : null;
        }

        /// <summary>The event entity for <paramref name="eventId"/>, or <c>null</c> when unknown.</summary>
        public Event GetEvent(int eventId) {
            return eventsById.TryGetValue(eventId, out var entity) ? entity : null;
        }

        /// <summary>The function entity for <paramref name="functionId"/>, or <c>null</c> when unknown.</summary>
        public Function GetFunction(int functionId) {
            return functionsById.TryGetValue(functionId, out var entity) ? entity : null;
        }

        /// <summary>The user branches of the conditional branch node <paramref name="nodeId"/>.</summary>
        public IReadOnlyList<Branch> GetBranches(int nodeId) {
            return branchesByNode.TryGetValue(nodeId, out var list) ? list : (IReadOnlyList<Branch>)Array.Empty<Branch>();
        }

        /// <summary>The input ports an output port feeds (output → inputs). Multiple for a multiple output.</summary>
        public IReadOnlyList<int> InputsOf(int outputPortId) {
            return inputsByOutputPort.TryGetValue(outputPortId, out var list) ? list : (IReadOnlyList<int>)Array.Empty<int>();
        }

        /// <summary>The output ports feeding an input port (input → outputs). Multiple for event hooks.</summary>
        public IReadOnlyList<int> OutputsOf(int inputPortId) {
            return outputsByInputPort.TryGetValue(inputPortId, out var list) ? list : (IReadOnlyList<int>)Array.Empty<int>();
        }

        /// <summary>The port of <paramref name="node"/> matching kind, direction and position, or <c>null</c>.</summary>
        public Port PortOf(Node node, PortKind kind, PortDirectionType direction, int position) {
            if (node.Ports != null)
                foreach (var port in node.Ports)
                    if (port.Kind == kind && port.Direction == direction && port.Position == position) return port;

            return null;
        }
        #endregion

        #region Private methods
        private void Index(DialogueDocument document) {
            foreach (var node in dialogue.Nodes) {
                if (node.Ports != null)
                    foreach (var port in node.Ports)
                        nodeByPortId[port.Id] = node;
            }

            IndexRelations(document.Relations);
            IndexEntities(document);
        }

        private void IndexRelations(List<Relation> relations) {
            if (relations == null) return;

            foreach (var relation in relations) {
                AddToList(inputsByOutputPort, relation.OutputPortId, relation.InputPortId);
                AddToList(outputsByInputPort, relation.InputPortId, relation.OutputPortId);
            }
        }

        private void IndexEntities(DialogueDocument document) {
            if (document.Actors != null)
                foreach (var actor in document.Actors)
                    actorsById[actor.Id] = actor;

            if (document.Events != null)
                foreach (var entity in document.Events)
                    eventsById[entity.Id] = entity;

            if (document.Functions != null)
                foreach (var entity in document.Functions)
                    functionsById[entity.Id] = entity;

            if (document.Branches != null)
                foreach (var branch in document.Branches)
                    AddToList(branchesByNode, branch.NodeId, branch);
        }
        #endregion

        #region Auxiliar functions
        private static void AddToList<TKey, TValue>(Dictionary<TKey, List<TValue>> map, TKey key, TValue value) {
            if (!map.TryGetValue(key, out var list)) {
                list = new List<TValue>();
                map[key] = list;
            }

            list.Add(value);
        }
        #endregion
    }
}
