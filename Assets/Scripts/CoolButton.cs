using UnityEngine;
using TMPro;

public class CoolButton : MonoBehaviour
{
    public TMP_InputField CoolPower_Input;

    public void ChangeCoolSpawn()
    {
        if (GameManager.Instance.isCoolSpawn)
        {
            GameManager.Instance.isCoolSpawn = false;
        }
        else
        {
            GameManager.Instance.isCoolSpawn = true;

            try
            {
                float CoolPower = float.Parse(CoolPower_Input.text);
                if (CoolPower < 1f) CoolPower = 1f;
                GameManager.Instance.CoolPower = CoolPower;
            }
            catch
            {
                GameManager.Instance.CoolPower = 1f;
            }
        }

        Debug.Log("CoolSpawn 상태 변경 완료");
        Debug.Log(GameManager.Instance.isCoolSpawn);
    }
}
