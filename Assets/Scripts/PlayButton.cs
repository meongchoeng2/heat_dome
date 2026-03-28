using UnityEngine;

public class PlayButton : MonoBehaviour
{
    public void ChangePlaying()
    {
        if (GameManager.Instance.isPlaying)
        {
            GameManager.Instance.isPlaying = false;
        }
        else
        {
            GameManager.Instance.isPlaying = true;
        }

        Debug.Log("play 상대 변경 완료");
        Debug.Log(GameManager.Instance.isPlaying);
    }
}
