using TMPro;
using UnityEngine;

public class MainMenuHighScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private string highScoreFormat = "Récord: {0}";

    private void Start()
    {
        int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);

        if (highScoreText != null)
        {
            highScoreText.text = string.Format(highScoreFormat, savedHighScore);
        }
    }
}
