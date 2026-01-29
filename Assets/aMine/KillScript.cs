using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KillScript : MonoBehaviour
{
    //=========================================================== Редактор
    public Transform targeter;
    public ToucherGroupScript toucherGroupScript;
    //=========================================================== Редактор
    DieScreenScript dieScreenScript;
    Vector3 lastPosition;
    public LayerMask layerMask;
    private void Awake()
    {
        dieScreenScript = FindAnyObjectByType<DieScreenScript>();
    }
    private void FixedUpdate()
    {
        lastPosition = transform.position;
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == SS.ball)
        {
            Vector3 btwnPosition = (transform.position + lastPosition) / 2;

            Vector3 btwnCGposition = (collision.gameObject.transform.position
                + collision.gameObject.GetComponent<BallScript>().lastPosition) / 2;
            targeter.right = (Vector2)btwnCGposition - (Vector2)btwnPosition;
            float PAng = NormalizeAng(targeter.localRotation.eulerAngles.z);
            if (PAng <= 32f || PAng >= 328f)
            {
                toucherGroupScript.killerHappen = true;
                dieScreenScript.InitDie(collision.contacts[0].point);
            }
        }
    }
    float NormalizeAng(float ang)
    {
        while (ang < 0)
        {
            ang += 360;
        }
        while (ang > 360)
        {
            ang -= 360;
        }
        return ang;
    }
}
