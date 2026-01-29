using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdaptationScript : MonoBehaviour
{
    float aspect;
    float ortoCam;
    float ortoAspect;
    private void Awake()
    {
        ortoCam = Camera.main.orthographicSize;
        aspect = (float)Screen.height / (float)Screen.width;
        ortoAspect = ortoCam / (float)2.16f;
        if (aspect > 2.16f)
        {
            Camera.main.orthographicSize = aspect * ortoAspect;
        }
    }
}
