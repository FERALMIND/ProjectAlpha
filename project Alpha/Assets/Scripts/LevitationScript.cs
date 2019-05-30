using System.Collections;
using UnityEngine;
using DG.Tweening;

public class LevitationScript : MonoBehaviour
{

    private IEnumerator Start()
    {
        while (true)
        {
            float randomY = 10f;
            float randomTime = 2f;

            transform.DOMoveY(transform.position.y + randomY, randomTime);
            yield return new WaitForSeconds(randomTime);
            transform.DOMoveY(transform.position.y - randomY, randomTime);
            yield return new WaitForSeconds(randomTime);
        }
    }
}
