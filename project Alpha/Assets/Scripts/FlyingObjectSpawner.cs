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
        Vector3 spawnPos = transform.position;
        GameObject temp = Instantiate(flyingObject, spawnPos, transform.rotation);
        temp.GetComponent<FlyingObjectBehavior>().SetFly(target);
        yield return new WaitForSeconds(0.1f);
        spawnPos.x -= 1f;
        spawnPos.y += 1f;
        temp = Instantiate(flyingObject, spawnPos, transform.rotation);
        temp.GetComponent<FlyingObjectBehavior>().SetFly(target);
        yield return new WaitForSeconds(0.1f);
        spawnPos.x += 2f;
        spawnPos.y -= 1f;
        temp = Instantiate(flyingObject, spawnPos, transform.rotation);
        temp.GetComponent<FlyingObjectBehavior>().SetFly(target);
        yield return new WaitForSeconds(0.1f);
    }

}
