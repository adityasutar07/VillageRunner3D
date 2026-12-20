using UnityEngine;
using System.Collections.Generic;

public class LevelSpawner : MonoBehaviour
{
    public Transform player;
    public GameObject roadPrefab;
    public GameObject obstaclePrefab;
    public GameObject coinPrefab;

    public float roadLength = 30f;
    public float laneDistance = 2f;
    public int tilesOnScreen = 4;

    private float spawnZ = 0f;
    private List<GameObject> activeTiles = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < tilesOnScreen; i++)
        {
            SpawnTile(i > 0);
        }
    }

    void Update()
    {
        if (player == null) return;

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

        if (spawnObstacles)
        {
            if (obstaclePrefab != null)
            {
                int randomLane = Random.Range(0, 3);
                float xPos = (randomLane - 1) * laneDistance;
                float zPos = spawnZ + Random.Range(-roadLength * 0.25f, roadLength * 0.25f);

                GameObject obs = Instantiate(obstaclePrefab, new Vector3(xPos, 1f, zPos), Quaternion.identity);
                obs.transform.SetParent(tile.transform);
            }

            if (coinPrefab != null)
            {
                int coinLane = Random.Range(0, 3);
                float coinX = (coinLane - 1) * laneDistance;
                for (int c = 0; c < 3; c++)
                {
                    float coinZ = spawnZ - 6f + (c * 2.5f);
                    GameObject coin = Instantiate(coinPrefab, new Vector3(coinX, 1.2f, coinZ), coinPrefab.transform.rotation);
                    coin.transform.SetParent(tile.transform);
                }
            }
        }

        spawnZ += roadLength;
    }

    void DeleteOldTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}