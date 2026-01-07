using UnityEngine;

public class SpawnObstacle : MonoBehaviour
{
    private float limitTop;
    private float limitLeft;
    private float limitRight;

    public GameObject SpikePrefab;
    public GameObject HealPrefab;
    public GameObject SpeedPrefab;

    private float currentDeltaTime = 0;
    public float spawnInterval = 2f;

    public int spikeChance = 60; 

    void Start()
    {
        float height = Camera.main.orthographicSize;
        float width = height * Camera.main.aspect;

        limitTop = height;

        SpriteRenderer SpikeRender = SpikePrefab.GetComponent<SpriteRenderer>();
        float spikeSize = SpikeRender.bounds.size.x / 2;

        limitLeft = -width + spikeSize;
        limitRight = width - spikeSize;
    }

    void Update()
    {
        currentDeltaTime += Time.deltaTime;
        if (currentDeltaTime >= spawnInterval)
        {
            SpawnRandomObject();
            currentDeltaTime = 0; 
        }
    }

    void SpawnRandomObject()
    {
        int randomIndex = Random.Range(0, 100);
        GameObject prefabToSpawn;

        if (randomIndex < spikeChance)
        {
            prefabToSpawn = SpikePrefab;
        }
        else if (randomIndex < (spikeChance + (100-spikeChance)/2))
        {
            prefabToSpawn = HealPrefab;
        }
        else
        {
            prefabToSpawn = SpeedPrefab;
        }

        Instantiate(prefabToSpawn, GeneratePosition(), Quaternion.identity);
    }

    public Vector3 GeneratePosition()
    {
        float randomX = Random.Range(limitLeft, limitRight);
        return new Vector3(randomX, limitTop, 0);
    }
}