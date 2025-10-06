using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class customFPController : MonoBehaviour
{
    [Header("Camera controls")]
    public float sensitivity;
    float yRotation;
    float xRotation;
    public float xLimit;
    public Transform camPos;
    public GameObject camObj;
    public int speed;

    public bool lockCam;



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        CameraControls();
    }

    void Move()
    {
        Debug.Log("Pos1:" + transform.position);
        Vector3 fwd = Input.GetAxisRaw("Vertical") * transform.forward;
        Vector3 right = Input.GetAxisRaw("Horizontal") * transform.right;

        Vector3 dir = (fwd + right).normalized;

        transform.position += dir * speed * Time.deltaTime;
        Debug.Log("Pos2:" + transform.position);
    }

    void CameraControls()
    {
        if (!lockCam)
        {
            Debug.Log("CamObj1:" + camObj.transform.position);
            float mouseX = Time.deltaTime * sensitivity * Input.GetAxisRaw("Mouse X");
            float mouseY = Time.deltaTime * sensitivity * Input.GetAxisRaw("Mouse Y");

            yRotation += mouseX;
            xRotation -= mouseY;

            xRotation = Mathf.Clamp(xRotation, -xLimit, xLimit);

            transform.rotation = Quaternion.Euler(0, yRotation, 0);
            camObj.transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);

            //camObj.transform.position = camPos.position;

            Debug.Log("CamObj2:" + camObj.transform.position);
        }
    }
}
