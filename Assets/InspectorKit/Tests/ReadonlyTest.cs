using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests {
    public class ReadOnlyTest : MonoBehaviour {

        [ReadOnly]
        [SerializeField] private float _currentHealth;

        // shown as tooltip
        [ReadOnly("Controlled by the animation system")]
        public Vector3 animatedPosition;

    }
}
