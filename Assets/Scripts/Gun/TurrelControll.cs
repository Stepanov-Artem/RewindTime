using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurrelControll : MonoBehaviour
{
    private TurrelBase turrel;

    void Start()
    {
        turrel = GetComponent<TurrelBase>();
    }
    
    void Update()
    {
        RaycastHit hit = GameRaycaster.RaycastHitFromCamera();
        if (hit.transform)
        {
            turrel.Rotate(hit.point);
        }
    }
}
