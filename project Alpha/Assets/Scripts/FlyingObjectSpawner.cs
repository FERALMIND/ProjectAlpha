using System.Collections;
using UnityEngine;

public class FlyingObjectSpawner : MonoBehaviour
{
    public GameObject flyingObject;
    public GameObject target;

    public void SpawnFlyingObject()
    {
        StartCoroutine(SpawnSomeObjects());
    }

    private IEnumerator SpawnSomeObjects()
    {
        GameObject temp = Instantiate(flyingObject, transform.position, transform.rotation);
        temp.GetComponent<FlyingObjectBehavior>().SetFly(target);
        yield return new WaitForSeconds(0.1f);
        temp = Instantiate(flyingObject, transform.position, transform.rotation);
        temp.GetComponent<FlyingObjectBehavior>().SetFly(target);
        yield return new WaitForSeconds(0.1f);
        temp = Instantiate(flyingObject, transform.position, transform.rotation);
        temp.GetComponent<FlyingObjectBehavior>().SetFly(target);
        yield return new WaitForSeconds(0.1f);
    }

}
