using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndOfDemoToMenu : MonoBehaviour
{
    public void ToMenu()
    {
        MusicManager.Instance.PlayMenuMusic();
        SceneManager.LoadScene("MainMenu");
    }
}
