using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 掛在 cat 上
public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    Animator animator;

    public float jumpForce = 680f;    // 跳躍力道
    public float walkForce = 30f;     // 左右移動力道
    public float maxWalkSpeed = 2f;   // 最高走路速度

    void Start()
    {
        Application.targetFrameRate = 60;
        rigid2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // Space 跳躍（只有站在雲上、垂直速度接近 0 時才能跳）
        if (kb.spaceKey.wasPressedThisFrame && Mathf.Abs(rigid2D.linearVelocity.y) < 0.05f)
        {
            rigid2D.AddForce(transform.up * jumpForce);
        }

        // 左右方向鍵移動
        int key = 0;
        if (kb.rightArrowKey.isPressed) key = 1;
        if (kb.leftArrowKey.isPressed) key = -1;

        float speedx = Mathf.Abs(rigid2D.linearVelocity.x);
        if (speedx < maxWalkSpeed)
        {
            rigid2D.AddForce(transform.right * key * walkForce);
        }

        // 依方向翻轉角色
        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }

        // 依移動速度播放走路動畫（停下來時動畫也停）
        if (animator != null)
        {
            animator.speed = speedx / 2.0f;
        }

        // 掉出畫面就重新開始
        if (transform.position.y < -10)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    // 碰到終點旗（flag 的 Collider 要勾 Is Trigger）→ 切換到過關畫面
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "flag")
        {
            SceneManager.LoadScene("ClearScene");
        }
    }
}
