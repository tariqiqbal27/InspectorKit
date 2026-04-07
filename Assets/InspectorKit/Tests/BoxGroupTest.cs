using UnityEngine;

namespace InspectorKit.Tests {
    public class BoxGroupTest : MonoBehaviour {

        [BoxGroup("References")]
        public AudioSource audioSource;

        [BoxGroup("References")]
        public Transform spawnPoint;

        // Hide the label
        [BoxGroup("_hidden_", showLabel: false)]
        public float internalValue;

        // Centered title
        [BoxGroup("Combat Stats", centerTitle: true)]
        public float damage;

        [BeginBoxGroup("BoxGroup A")]
        public float A;
        public float B;
        public float C;
        [EndBoxGroup]

        // Does not require [EndBoxGroup] 
        [BeginBoxGroup("BoxGroup B")]
        public float D;
        public float E;
        public float F;

    }

}