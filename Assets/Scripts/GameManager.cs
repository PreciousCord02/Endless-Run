using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] TMP_Text timeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] float startTime = 5f;
    float timeLeft;
    bool GameOver = false;
    public bool gameOver => GameOver;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeLeft = startTime;
    }

    public void IncreaseTime(float amount)
    {
        timeLeft += amount;
    } 
    // Update is called once per frame
    void Update()
    {
        //decrease time
        if(GameOver) return;
        timeLeft -= Time.deltaTime;
        timeText.text = timeLeft.ToString("F2");

        if(timeLeft <= 0f)
        {
            playergameOver();
        } 
    }

    void playergameOver()
    {
        GameOver = true;
        gameOverText.SetActive(true);
        Time.timeScale = .1f;
        playerController.enabled = false;
    }
}
