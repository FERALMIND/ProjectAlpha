/*
***Script about spawn Elemental***
*/

using UnityEngine;

public class ElementalSpawnBehavior : MonoBehaviour
{
    public GameObject elemental;
    public Transform elementalPos;


    public void SpawnElemental(int hp, int damage, int freezing)
    {
        elemental.GetComponent<ElementalBehavior>().elemHp = hp;
        elemental.GetComponent<ElementalBehavior>().elemDamage = damage;
        elemental.GetComponent<ElementalBehavior>().elemFreezing = freezing;
        Instantiate(elemental, elementalPos.localPosition, elementalPos.rotation);
    }

    public void DelElemental(GameObject elem)
    {
        if (elem.GetComponent<ElementalBehavior>().elemHp <= 0)
        {
            Destroy(elem);
        }
        
    }


}
