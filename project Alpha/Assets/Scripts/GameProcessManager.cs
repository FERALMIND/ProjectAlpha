//Script about Game manager

using UnityEngine;
using UnityEngine.UI;

public class GameProcessManager : MonoBehaviour
{

    public MoveButton moveBtn;
    public DeckManager deck;
    public Text gameTime;

    private static float currentTime;
    private const float START_TIME = 120f;

    private void Start()
    {
        SetStartTime();
    }

    private void Update()
    {
       // GameReverseTimer();
    }

    private void GameReverseTimer()
    {
        currentTime -= Time.deltaTime;
        int minutes = (int)currentTime / 60;
        int seconds = (int)currentTime % 60;
        gameTime.text = (minutes + ":" + seconds);
    }

    public static void SetStartTime()
    {
        currentTime = START_TIME;
    }  
}
