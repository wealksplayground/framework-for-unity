using Newtonsoft.Json;

namespace WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling {
    /// <summary>
    /// <see cref="SerializeHandler"/> that converts object graphs to and from compact JSON using
    /// <see cref="JsonConvert"/>. Unity value types such as <c>Vector3</c> are reduced to their stored values.
    /// </summary>
    public class JsonSerializeHandler : SerializeHandler {
        // Private variables
        private static readonly JsonSerializerSettings settings = new JsonSerializerSettings { ContractResolver = new UnityContractResolver() };

        protected override string SerializeContent<T>(T data) {
            return JsonConvert.SerializeObject(data, settings);
        }

        protected override T DeserializeContent<T>(string content) {
            return JsonConvert.DeserializeObject<T>(content, settings);
        }
    }
}
