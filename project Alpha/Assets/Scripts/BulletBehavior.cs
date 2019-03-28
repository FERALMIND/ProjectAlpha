//Script about shooting cards

using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public GameObject sphere;
    public GameObject currentSphere;
    public GameObject enemy;

    void FixedUpdate()
    {
        if (currentSphere != null)
         currentSphere.transform.localPosition = new Vector3(currentSphere.transform.localPosition.x, currentSphere.transform.localPosition.y, currentSphere.transform.localPosition.z - 0.01f);
    }

    public void ThrowSphere()
    {
        currentSphere = Instantiate(sphere, transform.position, transform.localRotation);
    }

    void Update()
    {
        
    }
}
