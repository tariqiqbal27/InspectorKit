using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests {
    class FoldoutGroupTest : MonoBehaviour {

        [FoldoutGroup("Combat")]
        public float damage = 10f;

        [FoldoutGroup("Combat")]
        public float attackSpeed = 1.5f;

        [FoldoutGroup("Combat")]
        public LayerMask hitLayers;

        // Closed by default
        [FoldoutGroup("Advanced Settings", defaultOpen: false)]
        public float unusedExperimentalValue;

        [BeginFoldoutGroup("Audio")]
        public AudioClip clip;
        public float volume;
        [EndFoldoutGroup]
        public float outsideField;
    }
}
