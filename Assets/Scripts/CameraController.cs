using UnityEngine;

// 掛在 Main Camera 上，並把 cat 拖到 Player 欄位
public class CameraController : MonoBehaviour
{
    public GameObject player;

    void Update()
    {
        // 相機的 y 座標跟隨玩家（直接同步，不做平滑）
        Vector3 playerPos = player.transform.position;
        transform.position = new Vector3(
            transform.position.x, playerPos.y, transform.position.z);
    }
}
