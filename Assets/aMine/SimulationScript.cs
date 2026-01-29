using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimulationScript : MonoBehaviour
{
    public GameObject ball;
    public Rigidbody2D rb;
    private void FixedUpdate()
    {
        gameObject.transform.position = ball.transform.position;   
    }
    public void NewGravitation(float gravitation)
    {
        rb.gravityScale = gravitation;
    }
}
