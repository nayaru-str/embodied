using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 结果页面控制器
/// 点击"完成"回到 Start 场景的 Cover
/// 点击"再来一次"暂不做
/// </summary>
public class ResultPanel : MonoBehaviour
{
    [Header("完成按钮：返回到哪个场景（填 Start 场景名）")]
    public string returnSceneName = "StartScene";

    [Header("按钮引用")]
    public Button completeButton;
    public Button retryButton; // 暂时不用，预留

    private void Start()
    {
        if (completeButton != null)
            completeButton.onClick.AddListener(OnCompleteClicked);
        else
            Debug.LogWarning("ResultPanel: completeButton 为空，请在 Inspector 绑定！");

        // 暂时不做，留空接口
        if (retryButton != null)
            retryButton.onClick.AddListener(OnRetryClicked);
    }

    private void OnDestroy()
    {
        if (completeButton != null) completeButton.onClick.RemoveListener(OnCompleteClicked);
        if (retryButton != null) retryButton.onClick.RemoveListener(OnRetryClicked);
    }

    /// <summary>
    /// 点击"完成" → 回到 Start 场景的 Cover
    /// </summary>
    public void OnCompleteClicked()
    {
        Debug.Log($"ResultPanel: 点击完成，返回场景 '{returnSceneName}'");
        if (string.IsNullOrEmpty(returnSceneName))
        {
            Debug.LogWarning("ResultPanel: returnSceneName 为空，请检查 Inspector 配置！");
            return;
        }
        SceneManager.LoadScene(returnSceneName);
    }

    /// <summary>
    /// 点击"再来一次" → 暂不做，预留
    /// </summary>
    public void OnRetryClicked()
    {
        Debug.Log("ResultPanel: 点击再来一次，暂未实现");
        // TODO: 重新加载当前关卡
    }
}
