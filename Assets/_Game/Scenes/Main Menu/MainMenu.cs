using UnityEngine;
using PL.Transitions;

public class MainMenu : MonoBehaviour
{
    [Header("Play Button")]
    public string playerSetupScene = "Player Setup";
    public TransitionEffect transitionEffect;

    public void LoadPlayerSetup()
    {
        SceneTransitioner.Instance.LoadScene(playerSetupScene, transitionEffect);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}