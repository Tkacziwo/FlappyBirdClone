using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject obstaclePrefab;

    [SerializeField] private float Delay = 2.5f;

    private float Timer = 0f;

    void Update()
    {
        Timer += Time.deltaTime;

        if(Timer >= Delay)
        {
            Timer = 0f;

            SpawnObstacle();
        }
    }

    private void SpawnObstacle()
    {
        var height = Random.Range(0f, 2f);

        var obstacle = Instantiate(obstaclePrefab, new Vector3(10f, height, 0), Quaternion.identity);
        Destroy(obstacle, 5f);
    }
}
