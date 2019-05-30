using System.Collections.Generic;
using UnityEngine;

public class CollectionManager : MonoBehaviour
{

    public static Dictionary<string, int> playerStartPack = new Dictionary<string, int>();

    private void Awake()
    {
        playerStartPack.Add("flurry", 4);
        playerStartPack.Add("frost bolt", 4);
        playerStartPack.Add("heal potion", 4);
        playerStartPack.Add("invisibility", 4);
        playerStartPack.Add("ice lance", 4);
        playerStartPack.Add("frost armor", 4);
        playerStartPack.Add("mana potion", 4);
        playerStartPack.Add("comet rain", 4);
        playerStartPack.Add("ice nova", 2);
        playerStartPack.Add("summon water elemental", 2);
    }

    public static void AddCards(string name, int num)
    {
        playerStartPack[name] = num;
        
    }


}
