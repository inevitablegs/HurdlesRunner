using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] int startingChunksAmount = 10; // Keep exactly 10 chunks
    [SerializeField] Transform chunkParent;
    [SerializeField] float chunkLength = 10f;
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float minMoveSpeed = 2f;

    [SerializeField] CameraController cameraController;

    private Queue<GameObject> chunks = new Queue<GameObject>();
    private Transform mainCamera;

    void Start()
    {
        mainCamera = Camera.main.transform; // Cache Camera.main reference
        SpawnStartingChunks();
    }

    void Update()
    {
        MoveChunks();
        RecycleChunks();
    }

    public void ChangeChunkMoveSpeed(float speedAmount)
    {
        moveSpeed += speedAmount;

        if (moveSpeed < minMoveSpeed)
        {
            moveSpeed = minMoveSpeed;
        }

        Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, Physics.gravity.z - speedAmount);
        // Adjust camera FOV based on speed amount
        cameraController.ChangeCameraFOV(speedAmount);
        
    }


    void SpawnStartingChunks()
    {
        for (int i = 0; i < startingChunksAmount; i++)
        {
            Vector3 chunkSpawnPos = new Vector3(0, 0, i * chunkLength);
            GameObject newChunk = Instantiate(chunkPrefab, chunkSpawnPos, Quaternion.identity, chunkParent);
            chunks.Enqueue(newChunk);
        }
    }

    void MoveChunks()
    {
        foreach (GameObject chunk in chunks)
        {
            chunk.transform.Translate(-Vector3.forward * (moveSpeed * Time.deltaTime));
        }
    }

    void RecycleChunks()
    {
        // Get front (oldest) and last (newest) chunk in the queue
        GameObject firstChunk = chunks.Peek(); // The oldest chunk
        GameObject lastChunk = chunks.ToArray()[chunks.Count - 1]; // The newest chunk

        // Check if the player has moved past the front chunk (out of view)
        if (mainCamera.position.z > firstChunk.transform.position.z + chunkLength)
        {
            // Remove and destroy the front chunk
            chunks.Dequeue();
            Destroy(firstChunk);

            // Spawn a new chunk BEHIND the last chunk
            float newZPos = lastChunk.transform.position.z + chunkLength;
            SpawnChunkAt(newZPos);
        }
    }

    private void SpawnChunkAt(float zPos)
    {
        Vector3 chunkSpawnPos = new Vector3(0, 0, zPos);
        GameObject newChunk = Instantiate(chunkPrefab, chunkSpawnPos, Quaternion.identity, chunkParent);
        chunks.Enqueue(newChunk);
    }
}
