/*
***Script about stats Elemental and his behavior***
*/

using UnityEngine;

public class ElementalBehavior : MonoBehaviour
{

    public int elemHp;
    public int elemDamage;
    public int elemFreezing;
    GameObject[] elemEnemy;
    GameObject closest;
     
    //Attack to near enemy
    public void ElemAttack()
    {
        float distanse = Mathf.Infinity;
        Vector3 position = transform.position;
        //elemEnemy = new GameObject[0];
        elemEnemy = GameObject.FindGameObjectsWithTag("elementalEnemy");
        if (elemEnemy.Length != 0)
        {
            foreach (GameObject en in elemEnemy)
            {
                Vector3 diff = en.transform.position - position;
                float curDistance = diff.sqrMagnitude;
                if (curDistance < distanse)
                {
                    closest = en;
                    distanse = curDistance;
                }
            }
            closest.GetComponent<ElementalBehavior>().ElemCousDamage(elemDamage);
        }
        else
        {
            closest= GameObject.FindGameObjectWithTag("enemy");
            closest.GetComponent<Stats>().CousDamage(elemDamage);
            closest.GetComponent<Stats>().PlusFreeze(elemFreezing);
        }
    }

    public void ElemCousDamage(int damage)
    {
        elemHp -= damage;
    }

    public void DelElemental(GameObject elem)
    {
        if (elem.GetComponent<ElementalBehavior>().elemHp <= 0)
        {
            Destroy(elem);
        }
    }

}
