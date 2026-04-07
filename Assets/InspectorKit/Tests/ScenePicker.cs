using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class ScenePicker : MonoBehaviour {

        [ScenePicker]
        public string nextScene;

        [ScenePicker]
        [SerializeField] private string _mainMenuScene;

    }
}
