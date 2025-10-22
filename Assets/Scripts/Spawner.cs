using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject[] obstacles;
    public GameObject bonus;
    public GameObject road;
    public Transform player;
    private float Z = 0;
    public float spawnDelay;
    public PlayerController playerMovement;
    public float count;
    public float spawnHeight;
    private float nextSpawn = 0;
    private float roadLength;
    private int clock = 0;
    public HashSet<GameObject> allObjects = new HashSet<GameObject>();
    private void Start()
    {
        roadLength = road.transform.position.z / 2;
        Z = -roadLength;
    }
    void increaseRoad()
    {
        if (player.position.z >= Z)
        {
            Z = player.position.z + roadLength / 2;
            allObjects.Add(Instantiate(road, new Vector3(0, 0, Z + roadLength), Quaternion.identity));
        }
    }
    void FixedUpdate()
    {
        int delay = (int)(spawnDelay / playerMovement.speed * 10);
        if (delay < 2) delay = 2;
        if (Time.time > nextSpawn)
        {
            if (clock % delay == 0) DeleteOldObjects();//Удаление объектов за кадром
            clock++;
            if (delay < 10) delay = 10;
            nextSpawn = Time.time + delay / 10;
            for (int i = 1; i <= count; i++)
            {
                SpawnObstacle(i);//Спавн препятствия
                SpawnBonus(i);//Спавн бонуса            
            }
            increaseRoad();//Продление трассы
        }
    }
    private void DeleteOldObjects()
    {//Удаление объектов за кадром
        foreach (var obj in allObjects) 
        {
            if (obj != null) Destroy(obj);
        }
        allObjects.Clear();
    }
    private void SpawnObstacle(int i)
    {
        int j = Random.Range(0, obstacles.Length);
        float height = Random.Range(spawnHeight / 2f, spawnHeight);
        float X = Random.Range(-3f, 3f);
        allObjects.Add(Instantiate(obstacles[j], new Vector3(X, height, player.position.z + playerMovement.speed * i * 4), Quaternion.identity));
    }
    private void SpawnBonus(int i)
    {
        float height = Random.Range(spawnHeight / 2f, spawnHeight);
        float bonus_offset = Random.Range(playerMovement.speed, playerMovement.speed * count);
        for (int k = 0; k < 2; k++)
        {
            float X = Random.Range(-3f, 3f);
            allObjects.Add(Instantiate(bonus, new Vector3(X, height, player.position.z + bonus_offset + playerMovement.speed * (i + k) * 2), Quaternion.identity));
        }
    }
}
