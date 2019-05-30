using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuControls : MonoBehaviour
{
    //public MenuCollectionManager menuCollectionMan;

    public void PlayPressed()
    {
        //menuCollectionMan.SendCards();
        AudioControl.PlaySound("ButtonSound");
        SceneManager.LoadScene("GameScene");
    }

    public void goToMenu()
    {
        AudioControl.PlaySound("ButtonSound");
        SceneManager.LoadScene("Menu");
    }
    public void ExitPressed()
    {
        AudioControl.PlaySound("ButtonSound");
        Application.Quit();
        
        
    }
}
