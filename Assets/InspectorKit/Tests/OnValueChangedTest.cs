using InspectorKit;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class OnValueChangedTest : MonoBehaviour
    {
        public AudioSource audioSource;

        [OnValueChanged("OnVolumeChanged")]
        public float volume = 1f;

        private void OnVolumeChanged() {
            audioSource.volume = volume;
        }
    }
}
