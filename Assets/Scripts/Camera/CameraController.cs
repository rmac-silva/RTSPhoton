/// --------------------------------------------------
/// CameraController.cs
/// Responsible for moving the camera around
/// --------------------------------------------------

using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{

    [SerializeField] private float cameraMoveSpeed;
    private void Update() {
        ProcessCameraMove();
    }

    private void ProcessCameraMove()
    {
        Vector3 movedir = Vector3.zero;
        if(Keyboard.current.aKey.isPressed)
        {
            movedir += Vector3.left;
        }
        if(Keyboard.current.dKey.isPressed)
        {
            movedir += Vector3.right;
        }
        if(Keyboard.current.wKey.isPressed)
        {
            movedir += Vector3.forward;
        }
        if(Keyboard.current.sKey.isPressed)
        {
            movedir += Vector3.back;
        }

        //Move the camera transform
        transform.position += movedir * cameraMoveSpeed * Time.deltaTime;
    }
}
