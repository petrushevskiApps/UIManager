using System;
using TMPro;
using UnityEngine;

namespace TwoOneTwoGames.UIManager.Effects
{
    [Serializable]
    public struct LabelState
    {
        [SerializeField]
        public TMP_Text Label;

        [SerializeField]
        public Color ActiveColor;

        [SerializeField]
        public Color InactiveColor;
    }
}
