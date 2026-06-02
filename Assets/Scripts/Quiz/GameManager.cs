using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject Game;
    public QuestionData[] sets;
    private QuestionData selectedSet;
    private int currentQuestionIndex = 0;
    public TMP_Text questionText;
    // public Image questionImage;
    public Button[] replyButtons;

    [Header("Score")]
    public ScoreManager score;

    [Header("Game Finished")]
    public GameObject GameFinished;
    public TextMeshProUGUI scoreText;

    void Start(){
        GameFinished.SetActive(false);
        selectSet(0);
    }

    public void selectSet(int setIndex){
        selectedSet = sets[setIndex];
        currentQuestionIndex = 0;
        DisplayQuestion();
    }

    public void DisplayQuestion(){
        if(selectedSet == null) return;
        
        var question = selectedSet.questions[currentQuestionIndex];
        questionText.text = question.questionText;
        // questionImage.sprite = question.questionImage;
        for(int i = 0; i < replyButtons.Length; i++){
            TMP_Text buttonText = replyButtons[i].GetComponentInChildren<TMP_Text>();
            buttonText.text = question.replies[i];
        }
    }

    public void onReplySelected(int replyIndex){
        if(replyIndex == selectedSet.questions[currentQuestionIndex].correctReplyIndex){
            score.AddScore();
            Debug.Log("Acierto");
        }
        else{
            // score.AddError();
            Debug.Log("Error");
        }
        currentQuestionIndex++;
        if(currentQuestionIndex < selectedSet.questions.Length){
            DisplayQuestion();
        }
        else{
            ShowFinished();
            Debug.Log("¡Cuestionario Finalizado!");
        }
    }

    public void ShowFinished(){
        GameFinished.SetActive(true);
        Game.SetActive(false);
        scoreText.text = score.score.ToString() + " / " + selectedSet.questions.Length;
    }

    public void RestartQuiz(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu(){
        score.score = 0;
        SceneManager.LoadScene("Inicio");
    }
}
