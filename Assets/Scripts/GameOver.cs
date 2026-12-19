using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void OnMenu()
    {
        SceneManager.LoadSceneAsync("Menu");
    }

    public void OnReplay()
    {
        SceneManager.LoadSceneAsync("Gameplay");
    }
}
