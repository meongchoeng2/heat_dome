using UnityEngine;

public class WarmSpawner : MonoBehaviour
{
    public GameObject warmAirPrefab;

    private float spawnRate = 1f;
    private float timeAfterSpawn;

    float x, y, z;
    

    void Start()
    {
        timeAfterSpawn = 0f;

        x = transform.position.x;
        y = transform.position.y;
        z = transform.position.z;
    }

    private void Update()
    {
        timeAfterSpawn += Time.deltaTime;

        if (timeAfterSpawn >= spawnRate && GameManager.Instance.isSpawning)
        {
            timeAfterSpawn = 0f;

            for(int i = 0; i < 9; i++)
            {
                float new_x = i * 100 - 400;
                for(int j = 0; j < 9; j++)
                {
                    float new_z = j * 100 - 400;
                    Vector3 place = new Vector3(new_x, y, new_z);
                    GameObject warmAir = Instantiate(warmAirPrefab, place, transform.rotation);
                }
            }
        }
    }
}

