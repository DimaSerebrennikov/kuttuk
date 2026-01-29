using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class balkScript : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 lastSavedVelocity;
    public static float forceJump;
    float frictionKBounce;
    float sideForce;
    //=========================================================== Редактор
    public ToucherGroupScript toucherGroupScript;
    //=========================================================== Редактор
    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        sideForce = 0.8f;
        frictionKBounce = 0.9f;
        lastSavedVelocity = new Vector2();
        forceJump = 14f * rb.gravityScale;
    }
    private void FixedUpdate()
    {
        lastSavedVelocity = rb.velocity;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "floor")
        {
            ContactPoint2D contactPoint = collision.GetContact(0); // Получаем первую точку соприкосновения
            Vector2 contactPointPosition = contactPoint.point; // Получаем позицию точки соприкосновения
            float a = 0f;
            int randomDirectionForAngVel = Random.Range(0, 2);
            float angularVelocity = toucherGroupScript.spamScript.angularVelocity;
            if (contactPointPosition.x < 0)
            {
                a = sideForce + Random.Range(-0.15f, 0.15f);
                if (randomDirectionForAngVel == 0)
                {
                    rb.angularVelocity = angularVelocity;
                }
                else
                {
                    rb.angularVelocity = -angularVelocity;
                }
            }
            else
            {
                a = -sideForce + Random.Range(-0.15f, 0.15f);
                if (randomDirectionForAngVel == 0)
                {
                    rb.angularVelocity = angularVelocity;
                }
                else
                {
                    rb.angularVelocity = -angularVelocity;
                }
            }
            rb.velocity = new Vector2(0, 0);
            rb.AddForce(new Vector2 (a, forceJump), ForceMode2D.Impulse);
        }
        if (collision.gameObject.tag == "wall")
        { 
            Vector3 bounceDirection = Vector3.Reflect(lastSavedVelocity, collision.contacts[0].normal);
            rb.velocity = new Vector2(0, 0);
            rb.AddForce(bounceDirection * frictionKBounce, ForceMode2D.Impulse);
        }

    }  
}
