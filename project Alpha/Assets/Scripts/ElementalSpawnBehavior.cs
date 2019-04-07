/*
***Script about spawn Elemental***
*/

using UnityEngine;

public class ElementalSpawnBehavior : MonoBehaviour
{
    public GameObject elemental;
    public Transform elementalPos;


    public void SpawnElemental()
    {
        Instantiate(elemental, elementalPos.localPosition, elementalPos.rotation);
    }
}
