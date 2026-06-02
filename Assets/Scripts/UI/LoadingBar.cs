using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingBar : MonoBehaviour
{
    [Header("进度条")]
    public Slider slider;

    [Header("假加载总耗时（秒）")]
    public float loadingDuration = 3f;

    [Header("加载完毕后要进入的 Scene 名称")]
    public string nextSceneName = "SelectScene";

    [Header("完成后是否自动跳转（true=自动，false=等按钮）")]
    public bool autoTransition = true;

    [Header("完成后显示的【进入】按钮（可选）")]
    public GameObject enterButton;

    private bool loadingDone = false;
    private Coroutine loadingCoroutine;

    private void Start()
    {
        if (enterButton != null)
            enterButton.SetActive(false);

        loadingDone = false;
        loadingCoroutine = StartCoroutine(FakeLoadingCoroutine());
    }

    private IEnumerator FakeLoadingCoroutine()
    {
        if (slider == null) yield break;

        slider.value = 0f;
        float elapsed = 0f;

        while (elapsed < loadingDuration)
        {
            elapsed += Time.deltaTime;
            slider.value = Mathf.Clamp01(elapsed / loadingDuration);
            yield return null;
        }

        slider.value = 1f;
        loadingDone = true;

        if (enterButton != null)
            enterButton.SetActive(true);

        if (autoTransition)
            EnterNextScene();
    }

    /// <summary>
    /// 供按钮 OnClick 直接调用的入口
    /// </summary>
    public void EnterNextScene()
    {
        if (!loadingDone)
        {
            Debug.Log("LoadingBar: 加载尚未完成，忽略点击。");
            return;
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
    }

    /// <summary>
    /// 手动跳过当前协程，直接标记完成并显示按钮
    /// </summary>
    public void SkipToDone()
    {
        if (loadingCoroutine != null)
            StopCoroutine(loadingCoroutine);

        if (slider != null) slider.value = 1f;
        loadingDone = true;

        if (enterButton != null)
            enterButton.SetActive(true);
    }
}
