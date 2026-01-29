using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControlScript : MonoBehaviour
{
    public GameObject floor;
    float maxAngle;
    public BallScript ballScript;
    float rotateStep;
    public MagicDifficultyScript magicDifficulty;
    private void Awake()
    {
        maxAngle = 10f;
        rotateStep = 28f;
    }
    void Update()
    {
        // Проверяем наличие касаний на экране
        if (Input.touchCount > 0 && Time.timeScale > 0)
        {
            Touch touch = Input.GetTouch(0); // Получаем первое касание
            Vector2 [] otherTouches = new Vector2[Input.touchCount - 1] ;
            bool oneLeft = false;
            bool oneRight = false;
            for (int i = 0; i < Input.touchCount - 1; i++)
            {
                Vector2 a = Input.GetTouch(i + 1).position;
                float curNorX = a.x / Screen.width;
                if (curNorX > 0.03f && curNorX < 0.97f)
                {
                    if (curNorX < 0.5f)
                    {
                        oneLeft = true;
                    }
                    else if (curNorX > 0.5f)
                    {
                        oneRight = true;
                    }
                }
            }

            
            magicDifficulty.LessGravitationBall();

            // Получаем позицию касания в пикселях
            Vector2 touchPosition = touch.position;

            // Преобразуем позицию в координаты от 0 до 1
            float normalizedX = touchPosition.x / Screen.width;


            float curAng = NormalizeAng(floor.transform.rotation.eulerAngles.z);
            if (normalizedX > 0.03f && normalizedX < 0.97f)
            {
                if (normalizedX < 0.5f && !oneRight) //лево
                {
                    if ((curAng <= maxAngle && curAng >= 0)
                        || (curAng >= 180 && curAng <= 360))
                    {
                        floor.transform.Rotate(0, 0, rotateStep * Time.deltaTime);
                    }
                    ballScript.SetOnAddMagicVelocity(-1);
                }
                else if (normalizedX > 0.5f && !oneLeft) //право
                {
                    if (curAng >= 360 - maxAngle || curAng <= 180)
                    {
                        floor.transform.Rotate(0, 0, -rotateStep * Time.deltaTime);
                    }
                    ballScript.SetOnAddMagicVelocity(1);
                }
            }
        }
        float NormalizeAng(float ang)
        {
            if (ang < 0)
            {
                ang = ang + 360;
            }
            return ang;
        }
    }
}
