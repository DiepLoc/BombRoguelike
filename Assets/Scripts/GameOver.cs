using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void OnMenu()
    {
        TransitionManager.Instance.LoadSceneWithTransition("Menu");
    }

    public void OnReplay()
    {
        TransitionManager.Instance.LoadSceneWithTransition("Gameplay");
    }
}
