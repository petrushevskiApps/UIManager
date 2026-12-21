using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace TwoOneTwoGames.UIManager.Components.Interactive
{
    [CreateAssetMenu(
        fileName = "UIButtonStyle",
        menuName = "UI Manager/Button Style")]
    public class UIButtonStyle : ScriptableObject
    {
        [field: Header("Background")]
        [field: SerializeField]
        public Sprite BackgroundSprite { get; [UsedImplicitly] private set; }
        [field: SerializeField]
        public Color BackgroundColor { get; [UsedImplicitly] private set; } = Color.white;

        [field: Header("Label")]
        [field: SerializeField]
        public TMP_FontAsset Font { get; [UsedImplicitly] private set; }
        [field: SerializeField]
        public Material FontMaterial { get; [UsedImplicitly] private set; }
        [field: SerializeField]
        public float FontSize { get; [UsedImplicitly] private set; } = 60f;
        [field: SerializeField]
        public FontStyles FontStyle { get; [UsedImplicitly] private set; }
    }
}
