using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void ExitYes()
    {
        Application.Quit();
    }

    public void PlayButton()
    {
        MusicManager.Instance.PlayLevelMusic();
        SceneManager.LoadScene("GameScene");
    }
}
