using UnityEngine;

namespace InspectorKit.Tests {
    public class MinMaxSliderTest : MonoBehaviour {
        [MinMaxSlider(0f, 100f)]
        public Vector2 healthRange = new Vector2(20f, 80f);

        // Hide the numeric value fields for a cleaner look
        [MinMaxSlider(0f, 1f, showValues: false)]
        public Vector2 spawnProbability;
    }
}
