using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class scoreController : MonoBehaviour
{
    // Start is called before the first frame update
    public int score = 0;
    [SerializeField] TMP_Text scoreText;
    string tmp = "goal : ";
    public void AddScore(int amount = 1)
    {
        score += amount;
        Refresh();
    }
    void Refresh()
    {
        if (scoreText != null)
            scoreText.text = tmp + score.ToString();
    }
}
