//Script about shooting cards

using UnityEngine;

public class FlyingObjectBehavior : MonoBehaviour
{
    public Mesh flyingObject;
    public GameObject enemy;
    public float speed = 0.05f;

    public void SetFly(GameObject target)
    {
        enemy = target;
        transform.LookAt(enemy.transform);
    }

    void FixedUpdate()
    {
        transform.position += transform.forward * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(enemy.tag + ":" + other.tag);
        if(enemy.tag == other.tag)
        {
            Destroy(gameObject);
        }

    }
}
