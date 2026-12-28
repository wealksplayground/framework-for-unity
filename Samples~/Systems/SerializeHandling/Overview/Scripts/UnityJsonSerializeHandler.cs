using System;
using UnityEngine;
using WealksPlayground.Systems.SerializeHandling.Runtime;

namespace WealksPlayground.Systems.SerializeHandling.Samples {
    /// <summary>Format of its own: another handler only has to say how it writes and reads the content.</summary>
    public class UnityJsonSerializeHandler : SerializeHandler {
        #region Private methods
        protected override string SerializeContent<T>(T data) {
            return JsonUtility.ToJson(data, true);
        }

        protected override T DeserializeContent<T>(string content) {
            return JsonUtility.FromJson<T>(content);
        }
        #endregion
    }
}
