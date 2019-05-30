using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuControls : MonoBehaviour
{
    //public MenuCollectionManager menuCollectionMan;

    public Canvas mainMenuCanvas;
    public Canvas settingsCanvas;
    public Canvas playCanvas;

    public void SetPlayCanvas()
    {
        SetCanvas(playCanvas);
    }

    public void SetMenuCanvas()
    {
        SetCanvas(mainMenuCanvas);
    }

    public void SetSettingsCanvas()
    {
        SetCanvas(settingsCanvas);
    }

    public void PlaySingle()
    {
        //menuCollectionMan.SendCards();
        SceneManager.LoadScene("GameScene");
    }

    public void PlayMultyiplayer()
    {
        //menuCollectionMan.SendCards();
        SceneManager.LoadScene("GameScene");
    }

    public void TrainPressed()
    {
        //menuCollectionMan.SendCards();
        SceneManager.LoadScene("training");
    }


    public void ExitPressed()
    {
        Application.Quit();
    }

    private void SetCanvas(Canvas activeCanvas)
    {
        AudioControl.PlaySound("ButtonSound");
        mainMenuCanvas.enabled = false;
        settingsCanvas.enabled = false;
        playCanvas.enabled = false;
        activeCanvas.enabled = true;
    }
}
