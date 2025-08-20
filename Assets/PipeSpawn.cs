using UnityEngine;

public class PipeSpawn : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 1;
    private float timer = 0;
    public float heightOffset = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
void Update()
{
    timer += Time.deltaTime;
    if (timer >= spawnRate)
    {
        spawnPipe();
        timer = 0;
    }
}


    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint  = transform.position.y + heightOffset;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0) , transform.rotation);
    }
}
