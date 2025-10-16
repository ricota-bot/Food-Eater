using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private int score;

    [Header("Elements")]
    [SerializeField] private TextMeshProUGUI scoreText;

    private void Awake()
    {
        #region SINGLETON
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        #endregion
    }

    public void AddScore(int score)
    {
        this.score += score;

        UpdateTextUI(score.ToString());
    }


    private void UpdateTextUI(string value)
    {
        scoreText.text = value;
    }
}
