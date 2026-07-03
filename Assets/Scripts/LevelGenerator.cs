using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    
    [Header("References")]
    [SerializeField] GameObject checkpointChunkPrefab;
    [SerializeField] Transform chunkParent;
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] CameraController cameraController;
    [SerializeField] ScoreManager scoreManager;
    [Header("Level Settings")]
    [Tooltip("The amount of chunks we start with")]
    [SerializeField] int startingChunkAmount = 10;
    [SerializeField] int checkpointChunkInterval = 8;
    //[SerializeField] Transform chunkParent;
    [SerializeField] float chunkLength = 6f;
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float minMoveSpeed = 2f;
    [SerializeField] float maxMoveSpeed = 20f;
    [SerializeField] float minGravityZ = -22f;
    [SerializeField] float maxGravityZ = -2f;
    //GameObject[] chunks = new GameObject[10]; //using array
    List<GameObject> chunks = new List<GameObject>();
    int chunksSpawned = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartSpawningChunks();
    }
    void StartSpawningChunks()
    {
        for(int i = 0; i < startingChunkAmount; i++)
        {
            SpawnChunks();
        }
    }
    public void ChangeChunkMoveSpeed(float speedAmount)
    {
        float newMoveSpeed = moveSpeed + speedAmount;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxMoveSpeed);
        //moveSpeed += speedAmount;
        if(newMoveSpeed != moveSpeed)
        {
            moveSpeed = newMoveSpeed;

            float newGravityZ = Physics.gravity.z - speedAmount;
            newGravityZ = Mathf.Clamp(newGravityZ, minGravityZ, maxGravityZ);
            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, newGravityZ);

            cameraController.ChangeCameraFOV(speedAmount);
        }
        //Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, Physics.gravity.z-speedAmount);
        //cameraController.ChangeCameraFOV(speedAmount);
    }
    void SpawnChunks()
    {
        
        float spawnPositionZ = CalculateSpawnPositionZ();

        Vector3 chunkSpawnPosition = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);
        GameObject chunkToSpawn = ChooseChunkToSpawn();
        GameObject newChunkGO = Instantiate(chunkToSpawn, chunkSpawnPosition, Quaternion.identity, chunkParent);
        chunks.Add(newChunkGO);
        Chunk newChunk = newChunkGO.GetComponent<Chunk>();
        newChunk.Init(this, scoreManager);
        chunksSpawned++;
        //GameObject newChunk =  Instantiate(chunkPrefab, chunkSpawnPosition,Quaternion.identity, chunkParent);
        //chunks.Add(newChunk);
    }

    private GameObject ChooseChunkToSpawn()
    {
        GameObject chunkToSpwan;

        if(chunksSpawned % checkpointChunkInterval == 0 && chunksSpawned != 0)
        {
            chunkToSpwan = checkpointChunkPrefab;
        }
        else
        {
            chunkToSpwan = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];
        }
        return chunkToSpwan;
    }

    float CalculateSpawnPositionZ()
    {
        float spawnPositionZ;
        if(chunks.Count == 0)
        {
            spawnPositionZ = transform.position.z;
        }
        else
        {
            spawnPositionZ = chunks[chunks.Count-1].transform.position.z+chunkLength;
        }
        return spawnPositionZ;
    }

    // Update is called once per frame
    void Update()
    {
        MoveChunks();
    }
    void MoveChunks()
    {
        for(int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i];
            chunks[i].transform.Translate(-transform.forward * moveSpeed * Time.deltaTime);

            if(chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
            {
                chunks.Remove(chunk);
                Destroy(chunk);
                SpawnChunks();
            }
        }
    }
}
