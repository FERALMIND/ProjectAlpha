using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuControls : MonoBehaviour
{
    public void PlayPressed()
    {
       
        SceneManager.LoadScene("GameScene");
    }

    public void goToMenu()
    {

        SceneManager.LoadScene("Menu");
    }
    public void ExitPressed()
    {
       
        Application.Quit();
        
        
    }
}
