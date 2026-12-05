using UnityEngine;

public class PenisSpawnerScript : MonoBehaviour
{
    public GameObject Penis;
    public float MaxLeftPos = -8f;
    public float MaxRightPos = 8f;
    public float SpawnRate = 1.0f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= SpawnRate)
        {
            SpawnPenis();
            timer = 0f;
        }
    }

    void SpawnPenis()
    {
        float spawnX = Random.Range(MaxLeftPos, MaxRightPos);
        Vector3 spawnPosition = new Vector3(spawnX, transform.position.y, 0f);
        Instantiate(Penis, spawnPosition, Quaternion.identity);
    }
}