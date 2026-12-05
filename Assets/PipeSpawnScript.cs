using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;


public class PipeSpawnScript : MonoBehaviour
{
    public GameObject Pipe;
    public float timer;
    public float SpawnRate;
    public float Offset;
    public float LowestPoint;
    public float HighestPoint;
    private float FinalLowestPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = 0;

    }

    // Update is called once per frame
    void Update()
    {

        if (timer < SpawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0;
        }
        
    }
    public void SpawnPipe()
    {
        
        float offset = Random.Range(FinalLowestPoint, HighestPoint);
        Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y + offset, 0f);
        Instantiate(Pipe, spawnPosition, Quaternion.identity);

        if (LowestPoint > 0 )
        {
            FinalLowestPoint = LowestPoint - LowestPoint * 2;
        }
    }
}
