using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class InlineEditorTest:MonoBehaviour
    {

        [InlineEditor]
        [SerializeField] private GameSettings gameSettings;

    }
}
