using UnityEngine;

namespace InspectorKit.Tests {

    public class ProgressBarTest : MonoBehaviour {

        // Static max
        [ProgressBar("Health", 0f, 100f)]
        public float health;

        // Custom colour (r, g, b in 0–1 range)
        [ProgressBar("Mana", 0f, 100f, r: 0.3f, g: 0.4f, b: 1f)]
        public float mana;

        // Dynamic max — reads from another field on the same component
        [ProgressBar("Stamina", 0f, maxFieldName: "maxStamina")]
        public float stamina;
        public float maxStamina = 100f;

    }

}