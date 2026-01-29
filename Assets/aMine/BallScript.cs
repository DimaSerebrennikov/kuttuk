using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    //=========================================================== Редактор
    public SimulationScript simulationScript;
    //=========================================================== Редактор
    public Rigidbody2D rb;
    public float velocity;
    bool needToCompress;
    public Vector3 lastPosition;
    delegate void delegateInt(int a);
    delegateInt OnAddMagicVelocity;
    int oamvA;


    private void Awake()
    {
        OnAddMagicVelocity = (_) => { };
        needToCompress = false;
        velocity = 670f;
        rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        lastPosition = transform.position;
        InvokeOnAddMagicVelocity();
    }
    public void SetOnAddMagicVelocity(int oamvA_)
    {
        OnAddMagicVelocity = addToBallForce;
        oamvA = oamvA_;
    }
    public void InvokeOnAddMagicVelocity()
    {
        compressAddToBallForce();
        OnAddMagicVelocity(oamvA);
        OnAddMagicVelocity = (_) => { };
    }
    public void addToBallForce(int a)
    {
        rb.AddForce(new Vector2(velocity * a * Time.fixedDeltaTime, 0), ForceMode2D.Impulse);
        needToCompress = true;
    }
    public void compressAddToBallForce()
    {
        if (needToCompress)
        {
            needToCompress = false;
            rb.velocity = simulationScript.rb.velocity;
        }
    }
}
