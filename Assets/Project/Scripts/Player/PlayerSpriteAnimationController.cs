using UnityEngine;
using System.Collections;
using System.Linq;

public class PlayerSpriteAnimationController : MonoBehaviour
{
    [SerializeField] private SpriteAnimationData IdleAnimationData;
    [SerializeField] private float IdleDuration;
    [SerializeField] private SpriteAnimationData NavigationAnimationData;
    [SerializeField] private float NavigationDuration;
    [SerializeField] private SpriteAnimationData CombatAnimationData;
    [SerializeField] private float CombatDuration;
    [SerializeField] private SpriteAnimationData TakeDamageAnimationData;
    [SerializeField] private float TakeDamageDuration;
    [SerializeField] private SpriteAnimationData DeathAnimationData;
    [SerializeField] private float DeathDuration;

    // Ensure only one animation coroutine runs at a time
    private Coroutine activeAnimationRoutine;
    private int CurrentCaseIndex = -1;
    private int NextIndex = -1;

    public void PlayAnimation(int index)
    {
        NextIndex = index;

        // If the requested animation is already the one playing, deny the request
        if (activeAnimationRoutine != null && CurrentCaseIndex == NextIndex)
            return;

        // If something else is playing, stop it
        if (activeAnimationRoutine != null)
        {
            StopCoroutine(activeAnimationRoutine);
            activeAnimationRoutine = null;
        }

        // Start the requested animation and update CurrentCaseIndex
        switch (index)
        {
            case 0: // IdleCase
                CurrentCaseIndex = 0;
                activeAnimationRoutine = StartCoroutine(SpriteAnimationRoutine(IdleDuration, IdleAnimationData));
                break;
            case 1: // NavigationCase
                CurrentCaseIndex = 1;
                activeAnimationRoutine = StartCoroutine(SpriteAnimationRoutine(NavigationDuration, NavigationAnimationData));
                break;
            case 2: // CombatCase
                CurrentCaseIndex = 2;
                activeAnimationRoutine = StartCoroutine(SpriteAnimationRoutine(CombatDuration, CombatAnimationData));
                break;
            case 3: // TakeDamageCase
                CurrentCaseIndex = 3;
                activeAnimationRoutine = StartCoroutine(SpriteAnimationRoutine(TakeDamageDuration, TakeDamageAnimationData));
                break;
            case 4: // DeathCase
                CurrentCaseIndex = 4;
                activeAnimationRoutine = StartCoroutine(SpriteAnimationRoutine(DeathDuration, DeathAnimationData));
                break;
        }
    }

    private IEnumerator SpriteAnimationRoutine(float duration, SpriteAnimationData AnimationData)
    {
        // Access AnimationData which contains sprites
        if (AnimationData == null) yield break;
        var sprites = AnimationData.Sprites;
        if (sprites == null || sprites.Length == 0) yield break;

        // Create an index number based on the number of sprites inside the data (elements)
        // divided by duration should give us the required frequency that the sprites will change.
        if (duration <= 0f) yield break;
        float frameTime = duration / sprites.Length;

        // Change the main sprite in sprite renderer based on the sequence on Data
        var sr = GetComponent<SpriteRenderer>();
        if (sr == null) yield break;

        for (int i = 0; i < sprites.Length; i++)
        {
            sr.sprite = sprites[i];
            yield return new WaitForSeconds(frameTime);
        }

        // clear handle when naturally finished
        activeAnimationRoutine = null;
    }
    public float GetCombatLength()
    {
        return CombatDuration;
    }
}
