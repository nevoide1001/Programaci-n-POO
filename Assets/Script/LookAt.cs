using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAt : MonoBehaviour
{
    //public atributes
    public Transform target;

    // Start is called before the first frame update
    void Start()
    {
        print("Target x:" + target.position.x + "/ target y:" + target.position.y);
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(target);
    }
}
