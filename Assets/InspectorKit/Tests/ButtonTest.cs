using UnityEngine;
using InspectorKit;
using System.Globalization;


namespace InspectorKit.Tests {
    public class ButtonTest : MonoBehaviour {

        public enum AttackMode { Melee, Ranged, Magic }

        [EnumToggleButtons]
        public AttackMode attackMode;

        [SerializeField] private int number = 1;

        [Button]
        private void Increase() {
            number++;
        }

        [Button]
        private void Decrease() {
            number--;
        }

        [Button("Reset to 0",ButtonSize.Large)]
        private void Reset() {
            number = 0;
        }

        
    }

}