using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{

    [CreateAssetMenu(fileName = "GameSettings", menuName = "Game/Game Settings")]
    class GameSettings : ScriptableObject {

        public int health;
        public int attackPower;
    }
}
