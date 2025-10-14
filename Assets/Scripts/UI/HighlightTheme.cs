using UnityEngine;

[CreateAssetMenu(menuName = "Theme/Highlight")]
public class HighlightTheme : ScriptableObject {
    public HighlightSprite highlightSpirtes;

    public Sprite GetHighlightSprite(int i) {
        return highlightSpirtes[i - 1];
    }

    [System.Serializable]
    public class HighlightSprite {
        public Sprite redHighlight, blueHighlight, sourceHighlight, attackingHighlight;

        public Sprite this[int i] {
            get {
                return new Sprite[] { redHighlight, blueHighlight, sourceHighlight, attackingHighlight }[i];
            }
        }
    }
}