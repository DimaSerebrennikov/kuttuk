using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetFPSScript : MonoBehaviour
{
    private void Awake()
    {
        if (!Application.isEditor)
        {
            Application.targetFrameRate = 65;
        }
    }
}
