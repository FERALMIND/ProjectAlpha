using System.Collections.Generic;
using UnityEngine;

public class CollectionManager : MonoBehaviour
{

    public static Dictionary<string, int> playerStartPack = new Dictionary<string, int>();

    private void Awake()
    {
        playerStartPack.Add("Шквал", 4);
        playerStartPack.Add("Ледяной выстрел", 4);
        playerStartPack.Add("Зелье лечения", 4);
        playerStartPack.Add("Невидимость", 4);
        playerStartPack.Add("Ледяное копьё", 4);
        playerStartPack.Add("Ледяная броня", 4);
        playerStartPack.Add("Зелье маны", 4);
        playerStartPack.Add("Кометный дождь", 4);
        playerStartPack.Add("Звезда льда", 4);
    }

    public static void AddCards(string name, int num)
    {
        playerStartPack[name] = num;
        
    }


}
