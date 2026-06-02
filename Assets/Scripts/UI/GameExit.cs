using UnityEngine;

/// <summary>
/// 挂在一个 GameObject 上，绑定按钮 OnClick → QuitGame() 即可退出程序
/// </summary>
public class GameExit : MonoBehaviour
{
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
