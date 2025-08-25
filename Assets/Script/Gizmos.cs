using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gizmos : MonoBehaviour
{
    //public atributes
    public Vector2 point1;
    public Vector2 point2;
    public Transform cubo;

    // Start is called before the first frame update
    void Start()
    {
        //cubo.position = new Vector2(5, 5);
        point1 = new Vector2(0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.DrawLine(point1, point2, Color.white);
        //Debug.DrawLine(new Vector2(0, 0), new Vector2(10, 10), Color.red);
        //Debug.DrawLine(new Vector2(2, 0), new Vector2(0, 2), Color.red);

        //Debug.DrawRay(point1, point2 - point1, Color.green);
        Debug.DrawRay(transform.position, transform.up, Color.yellow);
    }
}
