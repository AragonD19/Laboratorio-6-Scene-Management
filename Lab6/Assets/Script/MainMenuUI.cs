using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public void PlayLevel1() => GameManager.Instance.LoadLevel("Level1");
    public void PlayLevel2() => GameManager.Instance.LoadLevel("Level2");
    public void PlayLevel3() => GameManager.Instance.LoadLevel("Level3");

    public void QuitGame() => Application.Quit();
}
