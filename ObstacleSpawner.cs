using UnityEngine;
using System.Collections.Generic;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] regularObstaclePrefabs; // Kwa WallObstacle, JumpObstacle, LowBarrierObstacle
    public GameObject fullWidthJumpObstaclePrefab; // Kwa kikwazo kikubwa cha kuruka
    public GameObject coinPrefab; // Kwa sarafu

    [Header("References")]
    public Transform playerTransform;

    [Header("Spawn Settings")]
    public float spawnDistance = 10f; // Umbali kati ya vizuizi
    public float despawnDistance = 10f; // Umbali wa kufuta vikwazo vilivyopita

    // Lane width inapaswa kulingana na PlayerController.laneOffset
    public float laneWidth = 4f; // Kila lane ni upana wa units 4 (kwa kawaida)

    [Range(0, 1)] public float fullWidthObstacleChance = 0.15f; // 15% chance for full-width
    [Range(0, 1)] public float coinSpawnChance = 0.2f; // 20% chance for coin

    private float lastSpawnZ = 0f; // Z-position ya mwisho ya object iliyozalishwa
    private int[] lanes = { -1, 0, 1 }; // Lanes zinazowezekana (-1=kushoto, 0=kati, 1=kulia)

    void Update()
    {
        // Zalisha kikwazo kipya kama mchezaji amesonga mbele vya kutosha
        if (playerTransform.position.z + spawnDistance > lastSpawnZ)
        {
            SpawnObstacle();
        }

        // Futa vikwazo vya zamani ambavyo mchezaji amevipita
        DespawnOldObstacles();
    }

    void SpawnObstacle()
    {
        GameObject prefabToSpawn = null;
        int lane = 0; // Lane default (kati)
        float rand = Random.value; // Nambari ya bahati nasibu kati ya 0 na 1

        // Amua ni object gani itazalishwa kulingana na uwezekano
        if (rand < fullWidthObstacleChance && fullWidthJumpObstaclePrefab != null)
        {
            // Zalisha kikwazo kikubwa cha kuruka
            prefabToSpawn = fullWidthJumpObstaclePrefab;
            lane = 0; // Kikwazo hiki kinatokea katikati tu
        }
        else if (rand < fullWidthObstacleChance + coinSpawnChance && coinPrefab != null)
        {
            // Zalisha sarafu
            prefabToSpawn = coinPrefab;
            lane = lanes[Random.Range(0, lanes.Length)]; // Sarafu inaweza kutoka lane yoyote
        }
        else
        {
            // Zalisha kikwazo cha kawaida (Wall, Jump, Low Barrier)
            if (regularObstaclePrefabs == null || regularObstaclePrefabs.Length == 0)
            {
                Debug.LogWarning("Regular Obstacle Prefabs array is empty! Please assign prefabs.");
                return; // Usiendelee kama hakuna cha kuzalisha
            }
            prefabToSpawn = regularObstaclePrefabs[Random.Range(0, regularObstaclePrefabs.Length)];
            lane = lanes[Random.Range(0, lanes.Length)]; // Inaweza kutoka lane yoyote
        }

        // Kama kuna kitu cha kuzalisha
        if (prefabToSpawn != null)
        {
            float yOffset = 0.0f; // Default Y position

            // Kulingana na prefab, weka Y-position sahihi
            if (prefabToSpawn.CompareTag("Coin"))
            {
                yOffset = 0.7f; // Coins zinakaa juu kidogo ili zikusanyike vizuri
            }
            else if (prefabToSpawn.name.Contains("LowBarrierObstacle"))
            {
                // LowBarrierObstacle ina Y scale ya 0.5, hivyo katikati yake ni 0.25
                yOffset = 0.25f;
            }
            else if (prefabToSpawn == fullWidthJumpObstaclePrefab)
            {
                // FullWidthJumpObstacle (kama ina Y scale ya 2), katikati yake ni 1.0f
                yOffset = 1.0f;
            }
            else
            {
                // Kwa WallObstacle na JumpObstacle (kama zina Y scale ya 1), katikati yake ni 0.5
                yOffset = 0.5f;
            }

            Vector3 spawnPosition = new Vector3(lane * laneWidth, yOffset, lastSpawnZ + spawnDistance);
            GameObject newItem = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
            newItem.transform.SetParent(this.transform); // Weka kama mtoto wa spawner kwa usimamizi rahisi
        }

        lastSpawnZ += spawnDistance; // Sasisha Z-position kwa ajili ya object inayofuata
    }

    void DespawnOldObstacles()
    {
        // Pitia watoto wote wa spawner na ufute wale walio nyuma ya player
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (playerTransform.position.z - despawnDistance > child.position.z)
            {
                Destroy(child.gameObject);
            }
        }
    }
}