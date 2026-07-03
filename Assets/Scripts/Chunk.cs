 using UnityEngine;
 using System.Collections.Generic;

public class Chunk : MonoBehaviour
{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] float appleSpawnChance = .3f;
    [SerializeField] float coinSpawnChance = .5f;
    [SerializeField] float coinSeperationLength = 2f;
    [SerializeField] float[] lanes = {-4.3f, -1.65f, 1.15f};
    List<int> availableLanes = new List<int>{0,1,2};

    LevelGenerator levelGenerator;
    ScoreManager scoreManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnFences();
        SpawnApples();
        SpawnCoins();
    }

    public void Init(LevelGenerator levelGenerator, ScoreManager scoreManager)
    {
        this.levelGenerator = levelGenerator;
        this.scoreManager = scoreManager;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void SpawnFences()
    {
        
        int fencesToSpawn = Random.Range(0,lanes.Length);
        for(int i = 0; i < fencesToSpawn;i++)
        {
            if(availableLanes.Count <= 0) break;

            int randomLaneIndex = Random.Range(0, lanes.Length);
            int selectedLane = SelectedLane(); //availableFences[randomLaneIndex];
            //availableLanes.RemoveAt(randomLaneIndex);
            Vector3 spawnPosition = new Vector3(lanes[randomLaneIndex], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, spawnPosition, Quaternion.identity, this.transform);
        }
        
      
        
    }
    void SpawnApples()
    {
        if(Random.value > appleSpawnChance || availableLanes.Count <= 0) return;

        int selectedLane = SelectedLane();

        Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
        Instantiate(applePrefab, spawnPosition, Quaternion.identity, this.transform);
    }

    void SpawnCoins()
    {
        if(Random.value > coinSpawnChance || availableLanes.Count <= 0) return;

        int selectedLane = SelectedLane();

        int maxCoinsToSpawn = 6;
        int coinsToSpawn = Random.Range(1, maxCoinsToSpawn);

        float topOfChunkZPos = transform.position.z + (coinSeperationLength*2f);

        for(int i = 0; i < coinsToSpawn; i++)
        {
            float spawnPositionZ = topOfChunkZPos -(i * coinSeperationLength);
            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, spawnPositionZ);
            Instantiate(coinPrefab, spawnPosition, Quaternion.identity, this.transform);
        }
    }
    int SelectedLane()
    {
        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }
}
