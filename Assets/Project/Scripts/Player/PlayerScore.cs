using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerScore : MonoBehaviour
{
    [Header("Required Components")]
    [SerializeField] private TextMeshProUGUI ScoreTextComponent;
    private int Score;
    public void IncreaseScore(int value)
    {
        Score += value;
        UpdateUI();
    }
    private void UpdateUI()
    {
        ScoreTextComponent.text = $"Score: {Score}";
    }


}
