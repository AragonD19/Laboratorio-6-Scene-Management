using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        // Asegura que solo exista un GameManager en todas las escenas
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // persiste entre escenas
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadLevel(string sceneName)
    {
        // Carga asíncrona con pantalla de carga
        StartCoroutine(LoadAsync(sceneName));
    }

    private System.Collections.IEnumerator LoadAsync(string sceneName)
    {
        // Carga la pantalla de carga primero
        AsyncOperation loadingScene = SceneManager.LoadSceneAsync("LoadingScreen");
        while (!loadingScene.isDone)
            yield return null;

        // Espera un segundo opcional (para animaciones)
        yield return new WaitForSeconds(1f);

        // Empieza a cargar el nivel deseado
        AsyncOperation loadScene = SceneManager.LoadSceneAsync(sceneName);
        loadScene.allowSceneActivation = false;

        // Espera hasta que esté casi lista
        while (loadScene.progress < 0.9f)
            yield return null;

        // Espera un poco o usa una animación
        yield return new WaitForSeconds(2f);

        loadScene.allowSceneActivation = true;
    }
}
