using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    public class DropDownTest : MonoBehaviour
    {

        [Dropdown("GetWeaponNames")]
        public string selectedWeapon;

        private IEnumerable<string> GetWeaponNames() =>
            new[] { "Sword", "Bow", "Staff" };

        // Works with int indices too
        [Dropdown("GetDifficultyLevels")]
        public int difficulty;

        private IEnumerable<string> GetDifficultyLevels() =>
            new[] { "Easy", "Normal", "Hard", "Nightmare" };

    }
}
