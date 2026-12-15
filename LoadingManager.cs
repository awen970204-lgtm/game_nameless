// using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using Unity.Mathematics;

public class LoadingManager : MonoBehaviour
{
    public Image background;
    public Image progressBar;
    public TMP_Text progressText;
    public AudioSource audioSource;
    private Coroutine loading = null;

    void Start()
    {
        background.GetComponent<Button>().onClick.AddListener(()=> StartLoadingGame());
    }

    public void StartLoadingGame()
    {
        if (loading == null)
        {
            background.transform.GetChild(0).gameObject.SetActive(true);
            background.transform.GetChild(1).gameObject.SetActive(false);
            if (audioSource != null)
                audioSource.Play();
            loading = StartCoroutine(LoadingGame());
        }
    }

    private IEnumerator LoadingGame()
    {
        Debug.Log("LoadingGame");
        AsyncOperation operation = SceneManager.LoadSceneAsync(1);
        operation.allowSceneActivation = false;
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            progressBar.fillAmount = progress;
            progressText.text = $"{math.ceil(progress * 10000) / 100f}%";

            if (operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.5f);
                operation.allowSceneActivation = true;
            }
            yield return null;
        }
    }
}
