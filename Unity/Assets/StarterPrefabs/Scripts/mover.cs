using UnityEngine;
using UnityEngine.InputSystem;

public class mover : MonoBehaviour {
    //user variables
    public static bool enableMovement = true;     //other scripts can flip this so the sticks can be used for other things
    public Transform pivot;                         //pivot around the head/camera, but move this, the anchor point
   
    [Header("Movement Speed")]
    [Range(30, 90)] public float rotationSpeed = 60f;
    [Range(0, 30)] public float movementSpeed = 10f;

    //caches
    private Vector2 rotAxis = Vector2.zero;
    private Vector3 moveAxis = Vector3.zero;
    public static Gamepad controller;
    private Keyboard keys;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        keys = Keyboard.current;
        if (pivot == null) pivot = this.transform;
        mover.controller = Gamepad.current;
    }

    // Update is called once per frame
    void Update() {
        if (!mover.enableMovement) return;

        //gamepad
        mover.controller = Gamepad.current;
        if (mover.controller == null) {
            rotAxis = Vector2.zero;
            moveAxis = Vector3.zero;            
        } else {
            rotAxis = mover.controller.rightStick.ReadValue();
            if (mover.controller.leftShoulder.IsPressed()) 
                //alternative XY (altitude) movement
                moveAxis = new Vector3(mover.controller.leftStick.ReadValue().x * 0.333f, mover.controller.leftStick.ReadValue().y * 0.666f, 0f);
            else 
                //normal XZ plane movement
                moveAxis = new Vector3(mover.controller.leftStick.ReadValue().x * 0.75f, 0f, mover.controller.leftStick.ReadValue().y);
            
            if (mover.controller.leftStickButton.wasPressedThisFrame) restoreTransform();
            if (mover.controller.rightStickButton.wasPressedThisFrame) restoreTransform();
        }

        //keyboard
        if (keys.wKey.isPressed) moveAxis.z += 1f;        
        if (keys.sKey.isPressed) moveAxis.z += -1f;
        if (keys.dKey.isPressed) moveAxis.x += 0.75f;
        if (keys.aKey.isPressed) moveAxis.x += -0.75f;        
        if (keys.qKey.isPressed) moveAxis.y += 0.5f;
        if (keys.eKey.isPressed) moveAxis.y += -0.5f;        
        if (keys.rightArrowKey.isPressed) rotAxis.x += 1f;
        if (keys.leftArrowKey.isPressed)  rotAxis.x += -1f;
        if (keys.upArrowKey.isPressed) rotAxis.y += 0.75f;
        if (keys.downArrowKey.isPressed)  rotAxis.y += -0.75f;        
        if (keys.rKey.wasPressedThisFrame) restoreTransform();

        //apply
        if (rotAxis.sqrMagnitude > 0.01f) rotation(rotAxis);
        if (moveAxis.sqrMagnitude > 0.01f) movement(moveAxis);
    }

    void rotation(Vector2 axis) {
        //prevent device doubling
        if (axis.magnitude > 1f) axis = axis.normalized;

        //pivot around the head, not the anchor point
        transform.RotateAround(pivot.position, Vector3.up, axis.x * rotationSpeed * Time.deltaTime);
        transform.RotateAround(pivot.position, pivot.right, axis.y * -0.75f * rotationSpeed * Time.deltaTime);

        //limits
        //Vector3 finalRotation = transform.localEulerAngles;
        //if (finalRotation.y <= -90.0f) finalRotation.y = -90.0f;
        //if (finalRotation.y >= 90.0f) finalRotation.y = 90.0f;
        //if (transform.localEulerAngles != finalRotation) transform.localEulerAngles = finalRotation;       
    }

    void movement(Vector3 axis) {
        //prevent device doubling
        if (axis.magnitude > 1f) axis = axis.normalized;

        //boost
        if (keys.leftShiftKey.IsPressed()) axis = axis * 4f;

        if (mover.controller != null)
            if (mover.controller.rightShoulder.IsPressed()) axis = axis * 4f;

        //this keeps the altitude locked, regardless of camera tilt
        axis = Quaternion.AngleAxis(transform.localEulerAngles.y, Vector3.up) * axis;
        transform.Translate(axis * Time.deltaTime * movementSpeed, Space.World);

    }

    public void restoreTransform() {
        Quaternion fixedRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);        
        transform.rotation = fixedRotation;
        transform.Translate(new Vector3(0f, pivot.localPosition.y * -1f, 0f));

        mover.enableMovement = true;
    }
}
