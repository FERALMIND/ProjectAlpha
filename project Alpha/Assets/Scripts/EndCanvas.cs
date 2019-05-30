using UnityEngine;
using UnityEngine.SceneManagement;


public class EndCanvas : MonoBehaviour
{
    public Canvas endCanvas;
    public GameObject winObject;
    public GameObject loseObject;

    public void ifEndGame(float hp, string name)
    {
        if (hp < 0)
        {

            endCanvas.enabled = true;

            if (name.Equals("enemy"))
            {
                winObject.SetActive(true);
                AudioControl.PlaySound("WinSound");
            }
            else
            {
                loseObject.SetActive(true);
                AudioControl.PlaySound("LoseSound");
            }
        }
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(1);
    }
}
