using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputManager : MonoBehaviour
{
    #region Atributes
    //Public Atributes
    public Transform PlayerTransform;
    public Transform CameraTransform;
    public float Speed = 10f;
    public float Sensitivity = 20f;
    public float ZoomSpeed = 20f;
    public float cooldownTime = 2f;
    public float dashDistance = 2f;

    //Private Atributes
    private float cooldownDash = 1f;
    private float cooldownTeleport = 5f;

    #endregion

    // Start is called before the first frame update
    void Start()
    {
        //Eesto no se inicia en la emulacion si no clicas en la pantalla del emulador
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        #region Debug
        /*
        //Mouse and Keyboard Debug
        Debug.DrawRay(PlayerTransform.position, Vector3.right * Input.GetAxis("Horizontal"), Color.red);
        Debug.DrawRay(PlayerTransform.position, Vector3.forward * Input.GetAxis("Vertical"), Color.blue);
        Debug.DrawRay(PlayerTransform.position, Vector3.right * Input.GetAxis("Mouse X"), Color.red);
        Debug.DrawRay(PlayerTransform.position, Vector3.forward * Input.GetAxis("Mouse Y"), Color.blue);

        //Button
        print("Horizontal: " + Input.GetAxis("Horizontal"));
        if (Input.GetButtonUp("Fire1"))
        {
            print("Fire");
        }

        //Mouse Wheel and Mouse Position
        print("MouseWheel: " + Input.GetAxis("Mouse ScrollWheel"));

        print("Mouse X: " + Input.GetAxis("Mouse X"));
        print("Mouse Y: " + Input.GetAxis("Mouse Y"));

        //Player Movement Mouse
        PlayerTransform.Translate(Vector3.right * Input.GetAxis("Mouse X") * Time.deltaTime * Speed);
        PlayerTransform.Translate(Vector3.forward * Input.GetAxis("Mouse Y") * Time.deltaTime * Speed);

        //Player Movement Keyboard
        PlayerTransform.Translate(Vector3.right * Input.GetAxis("Horizontal") * Time.deltaTime * Speed);
        PlayerTransform.Translate(Vector3.forward * Input.GetAxis("Vertical") * Time.deltaTime * Speed);
        */

        /*//Touch Debug
        if (Input.touchCount > 0)//Cantidad de dedos en la pantalla
        {
        }
        Input.GetTouch(0);//Un dedo en la pantalla (Toque)
        TouchPhase.Began;//Cuando se toca la pantalla
        TouchPhase.Moved;//Cuando se mueve el dedo en la pantalla
        TouchPhase.Stationary;//Cuando el dedo esta quieto en la pantalla
        TouchPhase.Ended;//Cuando se quita el dedo de la pantalla
        TouchPhase.Canceled;//Cuando el sistema cancela el toque (Llamada, Notificacion, etc)
        Input.GetTouch(0).position;//Posicion del toque en la pantalla (0,0) esquina inferior izquierda y (Screen.width, Screen.height) esquina superior derecha
        Input.GetTouch(0).deltaPosition;//Posicion del toque en la pantalla desde el ultimo frame
        Input.GetTouch(0).tapCount;//Cantidad de toques en la pantalla (Doble toque, Triple toque, etc
        
        Debug.DrawRay(CameraTransform.position, CameraTransform.forward * 100, Color.green, 2f);

        */
        #endregion

        #region Muvement
        
        //Camera Rotation
        CameraTransform.RotateAround(PlayerTransform.position, Vector3.up, Input.GetAxis("Mouse X") * Time.deltaTime * Sensitivity);
        CameraTransform.RotateAround(PlayerTransform.position, CameraTransform.right, Input.GetAxis("Mouse Y") * Time.deltaTime * Sensitivity * -1);

        //Camera axes
        Vector3 camForward = CameraTransform.forward;
        Vector3 camRight = CameraTransform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        //Player Movement
        Vector3 moveDir = (camForward * Input.GetAxis("Vertical") + camRight * Input.GetAxis("Horizontal")).normalized;
        PlayerTransform.position += moveDir * Speed * Time.deltaTime;
        

        /*
        //Opcion que podria funcionar correctamente con mando
        Vector3 look = new Vector3(CameraTransform.forward.x, 0, CameraTransform.forward.z);
        PlayerTransform.forward = look.normalized;
        */

        //Camera Zoom
        CameraTransform.LookAt(PlayerTransform.position);
        CameraTransform.Translate(Vector3.forward * Input.GetAxis("Mouse ScrollWheel") * Time.deltaTime * ZoomSpeed * -1);
        #endregion

        #region Ejercicios
        //Ejercicio 1: Boton Dash (Barra espaciadora)
        if (Input.GetKeyDown(KeyCode.Space) && cooldownDash >= cooldownTime)
        {
            Vector3 dashDir = CameraTransform.forward;
            dashDir.y = 0;
            dashDir.Normalize();

            PlayerTransform.Translate(dashDir * 200 * dashDistance * Time.deltaTime);
            cooldownDash = 0;
        }
        else
        {
            cooldownDash += Time.deltaTime;
        }

        //Ejercicio 2: Boton Teleport (Clic izquierdo raton)
        if (Input.GetMouseButtonDown(0) && cooldownTeleport >= cooldownTime)
        {
            print("Teleport");
            
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            int layerMask = ~(1 << LayerMask.NameToLayer("Ignore Raycast"));

            if (Physics.Raycast(ray, out hit, 100f, layerMask))
            {
                PlayerTransform.position = hit.point;
                cooldownTeleport = 0;
            }
           
        }
        else
        {
            cooldownTeleport += Time.deltaTime;
        }
        #endregion

    }
}
