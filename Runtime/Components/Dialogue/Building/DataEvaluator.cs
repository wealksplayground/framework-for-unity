using System;
using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Components.Dialogue.Runtime.Import;
using WealksPlayground.Components.Dialogue.Runtime.Import.Enums;

namespace WealksPlayground.Components.Dialogue.Runtime.Building {
    /// <summary>
    /// Builds the runtime delegates that evaluate the data subgraph of a dialogue: literals, functions,
    /// comparators and logic operators. Each delegate is memoized per data output port (built once) but
    /// evaluates live every time it runs, so a function is re-queried and its arguments re-read on each
    /// access. Branch conditions resolve to <see cref="Func{Boolean}"/> and switch selectors to
    /// <see cref="Func{Int32}"/>.
    /// </summary>
    internal sealed class DataEvaluator {
        // Private variables
        private readonly DialogueDocumentIndex index;
        private readonly DialogueRegistry registry;
        private readonly Dictionary<int, Func<object>> outputEvaluators = new Dictionary<int, Func<object>>();

        internal DataEvaluator(DialogueDocumentIndex index, DialogueRegistry registry) {
            this.index = index;
            this.registry = registry;
        }

        #region Public calls
        /// <summary>Builds the boolean condition of a bool branch node from its data input (position 1).</summary>
        public Func<bool> BuildCondition(Node boolBranchNode) {
            var input = ResolveInput(index.PortOf(boolBranchNode, PortKind.Data, PortDirectionType.Input, 1));
            return () => ToBoolean(input());
        }

        /// <summary>Builds the integer selector of a conditional branch node from its data input (position 1).</summary>
        public Func<int> BuildSelector(Node conditionalBranchNode) {
            var input = ResolveInput(index.PortOf(conditionalBranchNode, PortKind.Data, PortDirectionType.Input, 1));
            return () => ToInteger(input());
        }

        /// <summary>
        /// Reads the argument values for an entity node by name, taking each from its connected data output
        /// or, when the input is unconnected, from the literal value stored at the parameter position.
        /// </summary>
        /// <param name="parameters">Parameter signature of the entity, in position order.</param>
        /// <param name="node">Entity node carrying the literal parameter values and data inputs.</param>
        public DialogueArguments BuildArguments(IReadOnlyList<Parameter> parameters, Node node) {
            var arguments = new DialogueArguments();
            if (parameters != null)
                for (int position = 0; position < parameters.Count; position++)
                    arguments.Set(parameters[position].Name, ResolveParameterValue(node, position, parameters[position].Type));

            return arguments;
        }
        #endregion

        #region Private methods
        private object ResolveParameterValue(Node node, int position, ParameterType type) {
            var inputPort = index.PortOf(node, PortKind.Data, PortDirectionType.Input, position);
            if (inputPort != null) {
                var outputs = index.OutputsOf(inputPort.Id);
                if (outputs.Count > 0) return ResolveOutput(outputs[0])();
            }

            return LiteralParameterValue(node, position, type);
        }

        private Func<object> ResolveInput(Port inputPort) {
            if (inputPort != null) {
                var outputs = index.OutputsOf(inputPort.Id);
                if (outputs.Count > 0) return ResolveOutput(outputs[0]);
            }

            Debug.LogError("A data input is not connected; it evaluates to null.");
            return () => null;
        }

        private Func<object> ResolveOutput(int outputPortId) {
            if (outputEvaluators.TryGetValue(outputPortId, out var existing)) return existing;

            var evaluator = BuildOutputEvaluator(index.NodeOfPort(outputPortId));
            outputEvaluators[outputPortId] = evaluator;
            return evaluator;
        }

        private Func<object> BuildOutputEvaluator(Node node) {
            if (node == null) return () => null;

            switch (node.Type) {
                case NodeType.BooleanLiteral: { var value = node.Content?.ValueBoolean ?? false; return () => value; }
                case NodeType.IntegerLiteral: { var value = node.Content?.ValueInteger ?? 0; return () => value; }
                case NodeType.FloatLiteral: { var value = node.Content?.ValueFloat ?? 0f; return () => value; }
                case NodeType.StringLiteral: { var value = node.Content?.ValueString ?? string.Empty; return () => value; }
                case NodeType.Function: return BuildFunctionEvaluator(node);
                case NodeType.LogicAnd:
                case NodeType.LogicOr:
                case NodeType.LogicXor: return BuildLogicEvaluator(node);
                case NodeType.Equal:
                case NodeType.Difference:
                case NodeType.BiggerThan:
                case NodeType.BiggerEqualThan:
                case NodeType.LessEqualThan:
                case NodeType.LessThan: return BuildComparatorEvaluator(node);
                default:
                    Debug.LogError($"Node type '{node.Type}' is not a data source.");
                    return () => null;
            }
        }

        private Func<object> BuildComparatorEvaluator(Node node) {
            var inputA = ResolveInput(index.PortOf(node, PortKind.Data, PortDirectionType.Input, 0));
            var inputB = ResolveInput(index.PortOf(node, PortKind.Data, PortDirectionType.Input, 1));

            switch (node.Type) {
                case NodeType.Equal: return () => ValuesEqual(inputA(), inputB());
                case NodeType.Difference: return () => !ValuesEqual(inputA(), inputB());
                case NodeType.BiggerThan: return () => ToDouble(inputA()) > ToDouble(inputB());
                case NodeType.BiggerEqualThan: return () => ToDouble(inputA()) >= ToDouble(inputB());
                case NodeType.LessEqualThan: return () => ToDouble(inputA()) <= ToDouble(inputB());
                default: return () => ToDouble(inputA()) < ToDouble(inputB());
            }
        }

        private Func<object> BuildLogicEvaluator(Node node) {
            var inputA = ResolveInput(index.PortOf(node, PortKind.Data, PortDirectionType.Input, 0));
            var inputB = ResolveInput(index.PortOf(node, PortKind.Data, PortDirectionType.Input, 1));

            switch (node.Type) {
                case NodeType.LogicAnd: return () => ToBoolean(inputA()) && ToBoolean(inputB());
                case NodeType.LogicOr: return () => ToBoolean(inputA()) || ToBoolean(inputB());
                default: return () => ToBoolean(inputA()) ^ ToBoolean(inputB());
            }
        }

        private Func<object> BuildFunctionEvaluator(Node node) {
            var function = index.GetFunction(node.Content?.EntityId ?? -1);
            if (function == null) {
                Debug.LogError($"Function node {node.Id} references an unknown function entity.");
                return () => null;
            }

            switch (function.ReturnType) {
                case FunctionReturnType.Boolean: return () => InvokeFunction<bool>(function, node);
                case FunctionReturnType.Integer: return () => InvokeFunction<int>(function, node);
                case FunctionReturnType.String: return () => InvokeFunction<string>(function, node);
                case FunctionReturnType.Float: return () => InvokeFunction<float>(function, node);
                default:
                    Debug.LogError($"Function '{function.Name}' has an unsupported return type.");
                    return () => null;
            }
        }

        // Evaluated at call time, so the arguments are read live from the current data subgraph.
        private object InvokeFunction<T>(Function function, Node node) {
            var arguments = BuildArguments(function.Parameters, node);
            return registry.ProcessFunction<T>(function.Name, arguments, out var result) ? result : default(T);
        }

        private object LiteralParameterValue(Node node, int position, ParameterType type) {
            ParameterValue stored = null;
            if (node.Content?.ParameterValues != null)
                foreach (var value in node.Content.ParameterValues)
                    if (value.Position == position) { stored = value; break; }

            switch (type) {
                case ParameterType.Boolean: return stored?.ValueBoolean ?? false;
                case ParameterType.Integer: return stored?.ValueInteger ?? 0;
                case ParameterType.Float: return stored?.ValueFloat ?? 0f;
                case ParameterType.String: return stored?.ValueString ?? string.Empty;
                default: return null;
            }
        }
        #endregion

        #region Auxiliar functions
        private static bool ValuesEqual(object left, object right) {
            if (left == null || right == null) return Equals(left, right);
            if (IsNumeric(left) && IsNumeric(right)) return ToDouble(left) == ToDouble(right);

            return left.Equals(right);
        }

        private static bool IsNumeric(object value) {
            return value is int || value is float || value is double || value is long || value is short || value is decimal;
        }

        private static bool ToBoolean(object value) {
            if (value is bool typed) return typed;
            if (value == null) return false;

            try { return Convert.ToBoolean(value); }
            catch (Exception) { return false; }
        }

        private static int ToInteger(object value) {
            if (value is int typed) return typed;
            if (value == null) return 0;

            try { return Convert.ToInt32(value); }
            catch (Exception) { return 0; }
        }

        private static double ToDouble(object value) {
            if (value is double typed) return typed;
            if (value == null) return 0d;

            try { return Convert.ToDouble(value); }
            catch (Exception) { return 0d; }
        }
        #endregion
    }
}
