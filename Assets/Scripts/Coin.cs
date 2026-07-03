using UnityEngine;

public class Coin : Pickup
{
    [SerializeField] int scoreAmount = 100;
    ScoreManager scoreManager;

    void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }
    protected override void OnPickup()
    {
        Debug.Log("Picked up coin/s");
        scoreManager.increaseScore(scoreAmount);
    }
}
