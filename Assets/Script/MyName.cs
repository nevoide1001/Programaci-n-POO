using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyName : MonoBehaviour
{
    public bool DrawMyName;
    // Start is called before the first frame update
    void Start()
    {
        DrawMyName = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (DrawMyName == true) {
            //Draw the letter "I"
            Debug.DrawLine(new Vector2(1, 1), new Vector2(1, 3), Color.cyan);

            //Draw the letter "Z"
            Debug.DrawLine(new Vector2(2, 3), new Vector2(4, 3), Color.cyan); 
            Debug.DrawLine(new Vector2(2, 1), new Vector2(4, 3), Color.cyan); 
            Debug.DrawLine(new Vector2(2, 1), new Vector2(4, 1), Color.cyan);

            //Draw the letter "A"
            Debug.DrawLine(new Vector2(5, 1), new Vector2(6, 3), Color.cyan); 
            Debug.DrawLine(new Vector2(6, 3), new Vector2(7, 1), Color.cyan); 
            Debug.DrawLine(new Vector2(5, 2), new Vector2(7, 2), Color.cyan);

            //Draw the letter "N"
            Debug.DrawLine(new Vector2(8, 1), new Vector2(8, 3), Color.cyan); 
            Debug.DrawLine(new Vector2(8, 3), new Vector2(10, 1), Color.cyan); 
            Debug.DrawLine(new Vector2(10, 1), new Vector2(10, 3), Color.cyan); 
        }
    }
}
