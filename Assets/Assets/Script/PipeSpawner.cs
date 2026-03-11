using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject pipePrefab;
    public float spawnInterval = 2f;
    public float minY = -2f;
    public float maxY = 2f;

    [Header("Pipe Settings")]
    public float pipeSpeed = 3f;

    private float timer;

    void Update()
    {
        // Only spawn if game has started
        if (GameManager.Instance == null || !GameManager.Instance.IsGameStarted())
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnPipe();
            timer = 0f;
        }
    }

    void SpawnPipe()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(transform.position.x, randomY, 0);

        GameObject newPipe = Instantiate(pipePrefab, spawnPos, Quaternion.identity);

        Pipe pipe = newPipe.GetComponent<Pipe>();
        if (pipe != null)
            pipe.SetSpeed(pipeSpeed);
    }
}
