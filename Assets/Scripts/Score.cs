using UnityEngine;
using TMPro; 

public class Score : MonoBehaviour
{
    [SerializeField] GameObject scoreBox;
    public static int totalScore = 0;
    
    void Start()
    {
        totalScore = 0;
    }
    void Update()
    {
        scoreBox.GetComponent<TMP_Text>().text = "SCORE: " + totalScore;
    }
}