using UnityEngine;

public class pipespownerscript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2;
    private float timer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }
    }

    void spawnPipe()
    {
        // Spawn pipes in a fixed range between Y=12 and Y=21.
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(10, 23), 0), transform.rotation);
    }
}
