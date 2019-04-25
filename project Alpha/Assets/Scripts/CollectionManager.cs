using System.Collections.Generic;
using UnityEngine;

public class CollectionManager : MonoBehaviour
{

    public static Dictionary<string, int> playerStartPack = new Dictionary<string, int>();

    private void Awake()
    {
        playerStartPack.Add("flurry", 9);
        playerStartPack.Add("frost bolt", 9);
        playerStartPack.Add("heal potion", 9);
        playerStartPack.Add("invisibility", 4);
        playerStartPack.Add("ice lance", 5);
    }

    public static void AddCards(string name, int num)
    {
        playerStartPack[name] = num;
        
    }


}
