// ============================================================
//  InspectorKit — ScenePickerAttribute
//  Renders a string field as a dropdown of scenes registered
//  in the Build Settings.
//
//  Usage:
//      [ScenePicker]
//      public string nextSceneName;
//
//      [ScenePicker]
//      [SerializeField] private string _mainMenuScene;
// ============================================================
using System;
using UnityEngine;


namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class ScenePickerAttribute : PropertyAttribute { }
}
