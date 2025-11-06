using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] obstacles;
    public GameObject bonus;
    public GameObject road;

    [Header("Game References")]
    [SerializeField] private GameObject gameUI;
    [SerializeField] private Transform player;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnDelay = 1f; 
    [SerializeField] private int count = 3;          
    [SerializeField] private float spawnHeight = 2f; 
    [SerializeField] private float spawnDistance = 20f;   
    private float nextSpawn = 0;
    private float roadLength;
    private int clock = 0;
    private float Z = 0;

    public HashSet<GameObject> allObjects = new HashSet<GameObject>();

    private void Start()
    {
        // вычисляем половину длины дороги
        roadLength = road.transform.position.z / 2;
        Z = -roadLength;
    }

    /// <summary>
    /// Продлевает дорогу, если игрок приблизился к концу участка
    /// </summary>
    private void IncreaseRoad()
    {
        if (player.position.z >= Z)
        {
            Z = player.position.z + roadLength / 2;
            allObjects.Add(Instantiate(road, new Vector3(0, 0, Z + roadLength), Quaternion.identity));
        }
    }

    private void FixedUpdate()
    {
        
        if (!gameUI.activeSelf) return;

        // если пора спавнить
        if (Time.time > nextSpawn)
        {
            // периодически удаляем старые объекты
            if (clock % 10 == 0)
                DeleteInvisible();

            clock++;

            // обновляем время следующего спавна
            nextSpawn = Time.time + spawnDelay;

            // спавним препятствия и бонусы
            for (int i = 1; i <= count; i++)
            {
                SpawnObstacle(i);
                SpawnBonus(i);
            }
            IncreaseRoad();
        }
    }
    private void DeleteInvisible()
    {
        HashSet<GameObject> remainingObjects = new HashSet<GameObject>();

        foreach (var obj in allObjects)
        {
            if (obj == null) continue;

            // если объект далеко позади игрока — удаляем
            if (player.position.z - obj.transform.position.z > 0)
            {
                Destroy(obj);
            }
            else remainingObjects.Add(obj);
        }
        allObjects = remainingObjects;
    }

    /// <summary>
    /// Создает препятствие впереди игрока
    /// </summary>
    private void SpawnObstacle(int i)
    {
        int j = Random.Range(0, obstacles.Length);
        float height = Random.Range(spawnHeight / 2f, spawnHeight);
        float X = Random.Range(-3f, 3f);

        var position = new Vector3(X, height, player.position.z + spawnDistance * i * 4);
        var obstacle = Instantiate(obstacles[j], position, Quaternion.identity);
        obstacle.SetActive(true);
        allObjects.Add(obstacle);
    }
    private void SpawnBonus(int i)
    {
        float height = Random.Range(spawnHeight / 2f, spawnHeight);
        float bonusOffset = Random.Range(spawnDistance, spawnDistance * count);

        float X = Random.Range(-3f, 3f);
        var position = new Vector3(X, height, player.position.z + bonusOffset + i * spawnDistance * 2f);
        var newBonus = Instantiate(bonus, position, Quaternion.identity);
        newBonus.SetActive(true);
        allObjects.Add(newBonus);
    }
}
