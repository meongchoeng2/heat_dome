using UnityEngine;

public class CoolSpawner : MonoBehaviour
{
    public GameObject CoolAirPrefab;

    private float spawnRate = 3f;
    private float timeAfterSpawn;

    float x, y, z;

    void Start()
    {
        timeAfterSpawn = 0f;

        x = transform.position.x;
        y = transform.position.y;
        z = transform.position.z;
    }

    // Update is called once per frame
    void Update()
    {
        timeAfterSpawn += Time.deltaTime;

        if (GameManager.Instance.isCoolSpawn && timeAfterSpawn >= spawnRate)
        {
            timeAfterSpawn = 0f;

            for (int i = 0; i < 7; i++)
            {
                float new_z = -300 + 100 * i;
                for (int j = 0; j < 5; j++)
                {
                    float new_y = 150 + 100 * j;
                    Vector3 place = new Vector3(x, new_y, new_z);
                    GameObject air = Instantiate(CoolAirPrefab, place, transform.rotation);
                }
            }
        }
    }
}
