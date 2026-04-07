using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class InfoBoxTest : MonoBehaviour {

        // Info (default)
        [InfoBox("This affects all instances globally.")]
        public float globalMultiplier;

        // Warning
        [InfoBox("Performance-heavy on mobile.", InfoBoxType.Warning)]
        public float shadowDistance;

        // Error
        [InfoBox("Do NOT change after first release!", InfoBoxType.Error)]
        public string saveKey;

        // Conditional — only show when another member is true
        [InfoBox("Stamina disabled — value is ignored.", InfoBoxType.Warning, "!enableStamina")]
        public float staminaValue;

    }
}
