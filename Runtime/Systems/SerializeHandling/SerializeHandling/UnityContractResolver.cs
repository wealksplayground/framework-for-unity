using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling {
    /// <summary>
    /// Contract resolver that limits Unity value types to their stored values. Computed properties such as
    /// <c>Vector3.normalized</c> return the same type again, which Newtonsoft rejects as a self-referencing loop.
    /// </summary>
    internal sealed class UnityContractResolver : DefaultContractResolver {
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization) {
            var properties = base.CreateProperties(type, memberSerialization);
            if (!type.IsValueType || type.Namespace != "UnityEngine")
                return properties;

            // Types that keep their fields private, such as Bounds or Vector2Int, expose them as writable properties.
            var hasPublicFields = type.GetFields(BindingFlags.Instance | BindingFlags.Public).Length > 0;
            var storedProperties = new List<JsonProperty>();
            foreach (var property in properties)
                if (hasPublicFields ? IsField(type, property) : property.Writable)
                    storedProperties.Add(property);

            return storedProperties;
        }

        #region Auxiliar functions
        private static bool IsField(Type type, JsonProperty property) {
            return type.GetField(property.UnderlyingName, BindingFlags.Instance | BindingFlags.Public) != null;
        }
        #endregion
    }
}
