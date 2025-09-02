using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    #region public variables
    //Iniciar sistema solar
    public bool iniciarSistemaSolar = false;

    //public transform
    public Transform sol;
    public Transform mercurio;
    public Transform venus;
    public Transform tierra;
    public Transform marte;
    public Transform jupiter;
    public Transform saturno;
    public Transform urano;
    public Transform neptuno;

    //public float
    public float velocidadRotacion;
    public float velocidadTraslacion;
    #endregion

    #region private variables
    //private float distancia de los planetas al sol
    private float distanciaMercurio = 0.644f;
    private float distanciaVenus = 1.2f;
    private float distanciaTierra = 1.67f;
    private float distanciaMarte = 2.53f;
    private float distanciaJupiter = 8.64f;
    private float distanciaSaturno = 15.89f;
    private float distanciaUrano = 31.89f;
    private float distanciaNeptuno = 50f;

    //pivate float velocidad de rotacion planetas
    private float velocidadRotacionMercurio = 0.0355f;
    private float velocidadRotacionVenus = -0.00858f;
    private float velocidadRotacionTierra = 2.094f;
    private float velocidadRotacionMarte = 2.034f;
    private float velocidadRotacionJupiter = 5.07f;
    private float velocidadRotacionSaturno = 4.70f;
    private float velocidadRotacionUrano = -2.91f;
    private float velocidadRotacionNeptuno = 3.11f;

    //private float veelocidad traslacion planetas
    private float velocidadTraslacionMercurio = 0.56f;
    private float velocidadTraslacionVenus = 0.4f;
    private float velocidadTraslacionTierra = 0.3f;
    private float velocidadTraslacionMarte = 0.28f;
    private float velocidadTraslacionJupiter = 0.15f;
    private float velocidadTraslacionSaturno = 0.11f;
    private float velocidadTraslacionUrano = 0.07f;
    private float velocidadTraslacionNeptuno = 0.06f;
    #endregion

    #region Start and Update methods
    // Start usado para preparar la simulacion del sistema solar
    void Start()
    {
        //preparar sistema solar
        iniciarSistemaSolar = false;
        velocidadRotacion = 10f;
        velocidadTraslacion = 100f;

        //Definir posicion inicial de los planetas
        mercurio.position = new Vector3(sol.position.x + 2.5f + distanciaMercurio, sol.position.y, sol.position.z);
        venus.position = new Vector3(sol.position.x + 2.5f + distanciaVenus, sol.position.y, sol.position.z);
        tierra.position = new Vector3(sol.position.x + 2.5f + distanciaTierra, sol.position.y, sol.position.z);
        marte.position = new Vector3(sol.position.x + 2.5f + distanciaMarte, sol.position.y, sol.position.z);
        jupiter.position = new Vector3(sol.position.x + 2.5f + distanciaJupiter, sol.position.y, sol.position.z);
        saturno.position = new Vector3(sol.position.x + 2.5f + distanciaSaturno, sol.position.y, sol.position.z);
        urano.position = new Vector3(sol.position.x + 2.5f + distanciaUrano, sol.position.y, sol.position.z);
        neptuno.position = new Vector3(sol.position.x + 2.5f + distanciaNeptuno, sol.position.y, sol.position.z);

    }

    // Update usado para la rotacion y traslacion de los planetas
    void Update()
    {
        if (iniciarSistemaSolar == true)
        {
            //Iniciar rotacion de los planetas
            sol.Rotate(0, velocidadRotacion * Time.deltaTime, 0);
            mercurio.Rotate(0, velocidadRotacionMercurio * velocidadRotacion * Time.deltaTime, 0);
            venus.Rotate(0, velocidadRotacionVenus * velocidadRotacion * Time.deltaTime, 0);
            tierra.Rotate(0, velocidadRotacionTierra * velocidadRotacion * Time.deltaTime, 0);
            marte.Rotate(0, velocidadRotacionMarte * velocidadRotacion * Time.deltaTime, 0);
            jupiter.Rotate(0, velocidadRotacionJupiter * velocidadRotacion * Time.deltaTime, 0);
            saturno.Rotate(0, velocidadRotacionSaturno * velocidadRotacion * Time.deltaTime, 0);
            urano.Rotate(0, velocidadRotacionUrano * velocidadRotacion * Time.deltaTime, 0);
            neptuno.Rotate(0, velocidadRotacionNeptuno * velocidadRotacion * Time.deltaTime, 0);

            //Iniciar traslacion de los planetas
            //velocidadTraslacion++;
            mercurio.RotateAround(sol.position, Vector3.up, velocidadTraslacionMercurio * velocidadTraslacion * Time.deltaTime);
            venus.RotateAround(sol.position, Vector3.up, velocidadTraslacionVenus * velocidadTraslacion * Time.deltaTime);
            tierra.RotateAround(sol.position, Vector3.up, velocidadTraslacionTierra * velocidadTraslacion * Time.deltaTime);
            marte.RotateAround(sol.position, Vector3.up, velocidadTraslacionMarte * velocidadTraslacion * Time.deltaTime);
            jupiter.RotateAround(sol.position, Vector3.up, velocidadTraslacionJupiter * velocidadTraslacion * Time.deltaTime);
            saturno.RotateAround(sol.position, Vector3.up, velocidadTraslacionSaturno * velocidadTraslacion * Time.deltaTime);
            urano.RotateAround(sol.position, Vector3.up, velocidadTraslacionUrano * velocidadTraslacion * Time.deltaTime);
            neptuno.RotateAround(sol.position, Vector3.up, velocidadTraslacionNeptuno * velocidadTraslacion * Time.deltaTime);

        }

    }
    #endregion
}
