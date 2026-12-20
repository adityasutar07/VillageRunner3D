using UnityEngine;
using System.Collections.Generic;

public class LevelSpawner : MonoBehaviour
{
    public Transform player;
    public GameObject roadPrefab;
    public GameObject obstaclePrefab;

    public float roadLength = 30f;      // Adjust to match your Greybox_Road Z scale
    public float laneDistance = 2f;
    public int tilesOnScreen = 4;

    private float spawnZ = 0f;
    private List<GameObject> activeTiles = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < tilesOnScreen; i++)
        {
            SpawnTile(i > 0); // No obstacles on the very first starting tile
        }
    }

    void Update()
    {
        if (player == null) return;

        // Spawn next road tile ahead and remove old one behind
        if (player.position.z - roadLength > spawnZ - (tilesOnScreen * roadLength))
        {
            SpawnTile(true);
            DeleteOldTile();
        }
    }

    void SpawnTile(bool spawnObstacles)
    {
        GameObject tile = Instantiate(roadPrefab, new Vector3(0f, 0f, spawnZ), Quaternion.identity);
        activeTiles.Add(tile);

        if (spawnObstacles && obstaclePrefab != null)
        {
            // Spawn 1 random obstacle per tile in Left (0), Middle (1), or Right (2) lane
            int randomLane = Random.Range(0, 3);
            float xPos = (randomLane - 1) * laneDistance;
            float zPos = spawnZ + Random.Range(-roadLength * 0.25f, roadLength * 0.25f);

            GameObject obs = Instantiate(obstaclePrefab, new Vector3(xPos, 1f, zPos), Quaternion.identity);
            obs.transform.SetParent(tile.transform); // Deletes automatically when the tile deletes
        }

        spawnZ += roadLength;
    }

    void DeleteOldTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}