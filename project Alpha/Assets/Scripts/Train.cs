using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Train : MonoBehaviour
{
    public int trainSize;
    public string[] trainArray;
    public GameObject trainText;
    public GameObject butTrainText;
    public int trainInd;
    public GameObject CanvasCard;
    public GameObject MoveButton;
    void Start()
    {
        trainSize = 7;
        trainArray = new string[trainSize];
        trainArray[0] = "У тебя и у противника есть по 100 очков здоровья. Проигрывает тот, чье здоровье опуститься до нуля первым";
        trainArray[1] = "В верхнем левом углу - характерсики противника. В нижнем левом углу - твои характерсики.";
        trainArray[2] = "Когда заморозка достигает 100%, пропускается ход";
        trainArray[3] = "Для использования карты тратиться мана. В начале нового хода она поднимится на 5";
        trainArray[4] = "Для использования карты, потяни за нее";
        trainArray[5] = "Для завершения хода нажми кнопку";
        trainArray[6] = "Удачи!";
        trainInd = 0;
        CanvasCard.SetActive(false);
        MoveButton.SetActive(false);
    }

    
    void Update()
    {
        
    }
    public void TrainClick()
    {
        if (trainInd != trainSize)
        {
            trainText.GetComponent<Text>().text = trainArray[trainInd];
            
             if(trainInd == 4)
                CanvasCard.SetActive(true);
            if (trainInd == 5)
            {
                CanvasCard.SetActive(false);
                MoveButton.SetActive(true);
            }
            trainInd++;
            if (trainInd == trainSize)
                butTrainText.GetComponent<Text>().text = "В меню";
        }
        else
        {
            SceneManager.LoadScene("Menu");
        }
    }
}
