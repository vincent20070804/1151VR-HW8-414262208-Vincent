using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 在 ClearScene 建立空物件 ClearDirector，把這支腳本掛上去
public class ClearDirector : MonoBehaviour
{
    void Update()
    {
        bool clicked =
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
            (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);

        // 點一下過關畫面 → 回到遊戲場景
        if (clicked)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}
