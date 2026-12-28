using System;
using System.Collections.Generic;
using WealksPlayground.Components.Flocking.Runtime.Agents;

namespace WealksPlayground.Components.Flocking.Runtime.POCOs {
    /// <summary>
    /// Serializable batch describing a pool of <see cref="FlockingAgent"/> prefabs and how many
    /// instances the hive should spawn from it. Each instance is picked at random from the pool.
    /// </summary>
    [Serializable]
    internal struct HiveAgents {
        /// <summary>Candidate agent prefabs; one is chosen at random per spawned instance.</summary>
        public List<FlockingAgent> Agents;
        /// <summary>Number of agents to instantiate from this batch.</summary>
        public int Count;
    }
}
