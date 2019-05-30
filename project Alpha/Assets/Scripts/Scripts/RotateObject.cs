using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateObject : MonoBehaviour
{

    public bool CanRotate;

    public void Update()
    {
        if (CanRotate)
            StartCoroutine(Rotate(Vector3.up, 180, 0.5f));
    }

    public void StartRotation()
    {
        CanRotate = true;
    }

    IEnumerator Rotate(Vector3 axis, float angle, float duration = 0.5f)
    {
        Quaternion from = transform.rotation;
        Quaternion to = transform.rotation;

        to *= Quaternion.Euler(axis * angle);

        float elapsed = 0.0f;

        while (elapsed < duration && CanRotate)
        {
            transform.rotation = Quaternion.Slerp(from, to, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = to;
        CanRotate = false;
    }

}
