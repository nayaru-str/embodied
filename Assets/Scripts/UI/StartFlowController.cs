using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Start 场景页面跳转主控制器
/// 流程：CoverPanel → IntroVideoPanel → IntroPanel → IntroPanel2 → SelectPanel
/// </summary>
public class StartFlowController : MonoBehaviour
{
    [Header("=== Panel 引用 ===")]
    [Tooltip("起始页：start icon / start button")]
    public GameObject coverPanel;
    [Tooltip("视频介绍页")]
    public GameObject introVideoPanel;
    [Tooltip("介绍页：视频播完后显示，有 start journey 按钮")]
    public GameObject introPanel;
    [Tooltip("介绍页2：假加载进度条页")]
    public GameObject introPanel2;
    [Tooltip("关卡选择页（目前是 Panel）")]
    public GameObject selectPanel;

    [Header("=== VideoPlayer 引用 ===")]
    [Tooltip("IntroVideoPanel 上的 VideoPlayer 组件")]
    public VideoPlayer videoPlayer;

    [Header("=== Loading Slider 引用 ===")]
    [Tooltip("IntroPanel2 上的 Slider")]
    public Slider loadingSlider;

    [Header("=== 假加载参数 ===")]
    [Tooltip("假加载总耗时（秒）")]
    public float loadingDuration = 3f;

    [Header("=== 场景切换（Select 改为 Scene 时启用） ===")]
    [Tooltip("如果 Select 是单独 Scene，在此填场景名（留空则不切换）")]
    public string selectSceneName = "";

    private void Start()
    {
        HideAllPanels();
        coverPanel.SetActive(true);
    }

    // ──────────────────────────────────────────────
    //  按钮回调（供 UI Button OnClick 直接拖入）
    // ──────────────────────────────────────────────

    /// <summary>
    /// CoverPanel 上的 start button 点击后进入视频页
    /// </summary>
    public void OnStartButtonClicked()
    {
        Debug.Log("✅ 按钮被触发了！");
        StartCoroutine(CR_EnterIntroVideo());
    }

    /// <summary>
    /// IntroPanel 上的 start journey button 点击后进入假加载页
    /// </summary>
    public void OnStartJourneyClicked()
    {
        StartCoroutine(CR_EnterIntroPanel2());
    }

    // ──────────────────────────────────────────────
    //  内部协程
    // ──────────────────────────────────────────────

    private IEnumerator CR_EnterIntroVideo()
    {
        Debug.Log("🔄 切到 IntroVideoPanel...");
        HideAllPanels();
        introVideoPanel.SetActive(true);

        if (videoPlayer != null && videoPlayer.clip != null)
        {
            Debug.Log("▶ VideoPlayer 开始播放");
            videoPlayer.Play();

            // 用 loopPointReached 事件等待播放结束，比 isPlaying 更可靠
            bool videoFinished = false;
            VideoPlayer.EventHandler onFinished = (vp) =>
            {
                Debug.Log("📺 视频播放完毕");
                videoFinished = true;
            };
            videoPlayer.loopPointReached += onFinished;

            yield return new WaitUntil(() => videoFinished);
        }
        else
        {
            Debug.LogWarning("⚠ VideoPlayer 没有设置视频，跳过等待，直接进入 IntroPanel");
            yield return new WaitForSeconds(1f);
        }

        ShowIntroPanel();
    }

    private void ShowIntroPanel()
    {
        HideAllPanels();
        introPanel.SetActive(true);
    }

    private IEnumerator CR_EnterIntroPanel2()
    {
        HideAllPanels();
        introPanel2.SetActive(true);

        if (loadingSlider != null)
        {
            loadingSlider.value = 0f;
            float elapsed = 0f;
            while (elapsed < loadingDuration)
            {
                elapsed += Time.deltaTime;
                loadingSlider.value = Mathf.Clamp01(elapsed / loadingDuration);
                yield return null;
            }
            loadingSlider.value = 1f;
        }
        else
        {
            yield return new WaitForSeconds(loadingDuration);
        }

        // 加载完毕 → SelectPanel（或切 Scene）
        ShowSelect();
    }

    private void ShowSelect()
    {
        if (!string.IsNullOrEmpty(selectSceneName))
        {
            // Select 是单独 Scene 方案
            SceneManager.LoadScene(selectSceneName);
        }
        else
        {
            // Select 是 Panel 方案（当前默认）
            HideAllPanels();
            selectPanel.SetActive(true);
        }
    }

    // ──────────────────────────────────────────────
    //  工具
    // ──────────────────────────────────────────────

    private void HideAllPanels()
    {
        if (coverPanel      != null) coverPanel.SetActive(false);
        if (introVideoPanel != null) introVideoPanel.SetActive(false);
        if (introPanel      != null) introPanel.SetActive(false);
        if (introPanel2     != null) introPanel2.SetActive(false);
        if (selectPanel     != null) selectPanel.SetActive(false);
    }

    /// <summary>
    /// 直接加载指定 Scene（供其他按钮直接调用）
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
            SceneManager.LoadScene(sceneName);
    }
}
