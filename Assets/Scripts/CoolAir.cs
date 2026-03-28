using Unity.VisualScripting;
using UnityEngine;

public class CoolAir : MonoBehaviour
{
    private Rigidbody rigid;
    public float CoolPower;

    void Start()
    {
        rigid = GetComponent<Rigidbody>();
        CoolPower = GameManager.Instance.CoolPower;

        rigid.mass = CoolPower;
    }

    
    void Update()
    {
        float x = transform.position.x;
        float y = transform.position.y;
        float z = transform.position.z;

        if (y < 0 || y > 700)
        {
            Destroy(gameObject);
        }
        if (z < -500 || z > 500)
        {
            Destroy(gameObject);
        }
        if (x > 500)
        {
            Destroy(gameObject);
        }

        if(x < -500)
        {
            rigid.AddForce(20f * CoolPower, 0, 0);
        }
    }
    
    

}
