using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{

    /// <summary>
    /// Загружает сцену по имени
    /// </summary>
    /// <param name="sceneName">Имя сцены</param>
    public void LoadScene(string sceneName) =>
        StartCoroutine(LoadSceneAsync(sceneName));

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        if(GetComponent<GameBehavior>() != null)
            GetComponent<GameBehavior>().SavePoints();
        try
        {
            SceneManager.LoadScene(sceneName);
        }
        catch(System.Exception ex)
        {
            Debug.LogError($"Возникла ошибка при попытке загрузить сцену: {ex}");
        }

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.completed += a => Debug.Log($"Загрузка сцены \"{sceneName}\" завершена");

        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}