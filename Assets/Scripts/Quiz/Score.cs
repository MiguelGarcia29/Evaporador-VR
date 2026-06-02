using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score;
    // public int errores;
    public TextMeshProUGUI scoreText;
    // public TextMeshProUGUI errorText; 

    public const string ScoreKey = "Score";

    void Start(){
        score = 0;
        // errores = 0;
        UpdateScoreText();
    }

    public void AddScore(){
        score++;
        UpdateScoreText();
    }

    // public void AddError(){
    //     errores++;
    //     UpdateScoreText();
    // }

    void UpdateScoreText(){
        scoreText.text = "" + score.ToString();
        // errorText.text = "Fallos: " + errores.ToString();
    }
}
