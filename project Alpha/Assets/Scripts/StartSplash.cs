using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class StartSplash : MonoBehaviour {

    public Image logo;
    public Image gameName;
    //public LoaderScript loader;


	IEnumerator Start() {
        logo.canvasRenderer.SetAlpha(0.0f);

        FadeIn(logo);
        yield return new WaitForSeconds(1.5f);
        FadeOut(logo);
        yield return new WaitForSeconds(1f);

        /*
        gameName.enabled = true;
        gameName.canvasRenderer.SetAlpha(0.0f);
        FadeIn(gameName);
        yield return new WaitForSeconds(1.5f);
        FadeOut(gameName);
        yield return new WaitForSeconds(1f);
        */

        SceneManager.LoadScene(1);
    }
	

    void FadeIn(Image img)
    {
        img.CrossFadeAlpha(1.0f, 1.5f, false);
    }

    void FadeOut(Image img)
    {
        img.CrossFadeAlpha(0.0f, 1f, false);
    }
}
