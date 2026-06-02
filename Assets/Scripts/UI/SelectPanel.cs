using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectPanel : MonoBehaviour
{
    [Header("场景名称（需与 Build Settings 一致）")]
    public string level1SceneName = "Level1Scene";
    public string level2SceneName = "Level2Scene";

    [Header("按钮引用（可选，也可直接在 Inspector 拖入）")]
    public Button level1Button;
    public Button level2Button;

    private void Start()
    {
        Debug.Log($"SelectPanel Start: level1Button={level1Button}, level2Button={level2Button}");
        Debug.Log($"SelectPanel: level1SceneName='{level1SceneName}', level2SceneName='{level2SceneName}'");

        // 动态绑定（如果 Inspector 没拖入）
        if (level1Button != null)
            level1Button.onClick.AddListener(OnLevel1Clicked);
        else
            Debug.LogWarning("⚠ SelectPanel: level1Button 为空，请在 Inspector 绑定！");

        if (level2Button != null)
            level2Button.onClick.AddListener(OnLevel2Clicked);
        else
            Debug.LogWarning("⚠ SelectPanel: level2Button 为空，请在 Inspector 绑定！");
    }

    private void OnDestroy()
    {
        if (level1Button != null) level1Button.onClick.RemoveListener(OnLevel1Clicked);
        if (level2Button != null) level2Button.onClick.RemoveListener(OnLevel2Clicked);
    }

    public void OnLevel1Clicked()
    {
        LoadLevel(level1SceneName);
    }

    public void OnLevel2Clicked()
    {
        Debug.Log($"🎮 OnLevel2Clicked 被触发，尝试加载场景：'{level2SceneName}'");
        LoadLevel(level2SceneName);
    }

    private void LoadLevel(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("SelectPanel: 场景名为空，请检查 Inspector 配置。");
            return;
        }
        SceneManager.LoadScene(sceneName);
    }
}
