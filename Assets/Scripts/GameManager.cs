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

        UpdateTextUI(score);
    }


    private void UpdateTextUI(int value)
    {
        scoreText.text = value.ToString();
    }
}
