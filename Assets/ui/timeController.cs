using UnityEngine;
using TMPro;

public class TimeController : MonoBehaviour
{
    [SerializeField] float gameTime = 30f;
    [SerializeField] TMP_Text timeText;

    float timeLeft;
    public bool IsGameOver { get; private set; }

    void Start()
    {
        timeLeft = gameTime;
        IsGameOver = false;
        UpdateUI();
    }

    void Update()
    {
        if (IsGameOver) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            IsGameOver = true;
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (timeText != null)
            timeText.text = Mathf.CeilToInt(timeLeft).ToString();
    }
}
