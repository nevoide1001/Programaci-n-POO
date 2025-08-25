using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    //public atributes
    public Vector2 point1;
    public Vector2 point2;
    public Vector2 point3;
    public Vector2 point4;
    public Vector3 point5;
    public Vector3 point6;
    public Vector3 point7;
    public Vector3 point8;
    public bool DrawCube;

    // Start is called before the first frame update
    void Start()
    {
        DrawCube = false;
        point1 = new Vector2(0, 0);
        point2 = new Vector2(10, 0);
        point3 = new Vector2(10, 10);
        point4 = new Vector2(0, 10);
        point5 = new Vector3(0, 0, 10);
        point6 = new Vector3(10, 0, 10);
        point7 = new Vector3(10, 10, 10);
        point8 = new Vector3(0, 10, 10);
    }

    // Update is called once per frame
    void Update()
    {
        if (DrawCube == true)
        {
            Debug.DrawLine(point1, point2, Color.white);
            Debug.DrawLine(point2, point3, Color.white);
            Debug.DrawLine(point3, point4, Color.white);
            Debug.DrawLine(point4, point1, Color.white);
            Debug.DrawLine(point1, point5, Color.white);
            Debug.DrawLine(point2, point6, Color.white);
            Debug.DrawLine(point3, point7, Color.white);
            Debug.DrawLine(point4, point8, Color.white);
            Debug.DrawLine(point5, point6, Color.white);
            Debug.DrawLine(point6, point7, Color.white);
            Debug.DrawLine(point7, point8, Color.white);
            Debug.DrawLine(point8, point5, Color.white);
        }
        
    }
}
