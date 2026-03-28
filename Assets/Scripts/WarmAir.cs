using UnityEngine;

public class WarmAir : MonoBehaviour
{
    private Rigidbody rigid;

    private float r = 100f;
    private float power = 2500f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigid = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 pos = transform.position;

        float x = pos.x;
        float y = pos.y;
        float z = pos.z;

        if (y < 0)
        {
            Destroy(gameObject);
        }

        Vector3 dir = -pos;
        dir.y = 0f;
        dir = dir.normalized;

        rigid.AddForce(dir * 3f);

        if (x * x + z * z < r * r && GameManager.Instance.isPlaying)
        {
            float dist = pos.magnitude;
            if (dist < 1) dist = 1;
            float f = power / dist;

            if (y < 350)
            {
                rigid.AddForce(0f, f, 0f);
            }
            else
            {
                rigid.AddForce(dir * -15f);
            }

        }
    }
}
