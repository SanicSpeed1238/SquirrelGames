using UnityEngine;
using PL.Transitions;

public class StartScreen : MonoBehaviour
{
    [Header("'Press Start' Components")]
    public string mainMenuSceneName = "Main Menu";
    public TransitionEffect transitionEffect;

    private void Update()
    {
        if (Input.GetButtonDown("Start"))
        {
            SceneTransitioner.Instance.LoadScene(mainMenuSceneName, transitionEffect);
        }
    }
}