using System.Collections;
using UnityEngine;

public class OneFrameFlash : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return null;
        Destroy(gameObject);
    }
}