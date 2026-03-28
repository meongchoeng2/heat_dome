using UnityEngine;

public class SpawnButton : MonoBehaviour
{
    public void ChangeSpawning()
    {
        if (GameManager.Instance.isSpawning)
        {
            GameManager.Instance.isSpawning = false;
        }
        else
        {
            GameManager.Instance.isSpawning = true;
        }

        Debug.Log("spawn 상대 변경 완료");
        Debug.Log(GameManager.Instance.isSpawning);
    }
}
