using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleScript : MonoBehaviour
{
    private void FixedUpdate()
    {
        if (gameObject.transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }
}
