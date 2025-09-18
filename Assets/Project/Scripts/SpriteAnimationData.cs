using UnityEngine;

[CreateAssetMenu(fileName = "SpriteAnimationData", menuName = "Sprite Animations/Animation Data")]
public class SpriteAnimationData : ScriptableObject
{
    // Accept an array of sprites
    public Sprite[] Sprites;
}
