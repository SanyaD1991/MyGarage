using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComponentDestroy : MonoBehaviour
{
    public void DestroyThis(float time = 0)
    {
        Destroy(gameObject, time);
    }
}
