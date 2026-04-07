using UnityEngine;

namespace InspectorKit.Tests {
    public class BeginTabGroupTest : MonoBehaviour {
        [BeginTabGroup("Settings")]
        [Tab("Combat")]
        [SerializeField] private float damage = 10f;
        [SerializeField] private float range = 5f;

        [Tab("Movement")]
        public float speed = 5f;
        public float acceleration = 2f;

        [Tab("Ability")]
        [SerializeField] private float magic = 5f;
        [SerializeField] private float rechangeRate = 1f;
        // Does not require [EndTabGroup] as no other member below it
    }

}