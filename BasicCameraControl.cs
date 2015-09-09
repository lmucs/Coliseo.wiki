using UnityEngine;
using System.Collections;

public class BasicCameraControl : MonoBehaviour
{
    
    // Movement speed
    public float speed = 10.0F;

    // Controller sensitivity
    public float rotationSpeed = 100.0F;

    // Mouse sensitivity
    public float horizontalSpeed = 4.0F;
    public float verticalSpeed = 4.0F;

    void Update() {

        // Controller input, specifically XBONE controller
        float translationX = Input.GetAxis("LeftStickX") * speed;
        float translationZ = Input.GetAxis("LeftStickY") * speed;
        float rotationX = Input.GetAxis("RightStickX") * rotationSpeed;
        float rotationY = Input.GetAxis("RightStickY") * rotationSpeed;

        // Keyboard and mouse input, for those who lack an XBONE controller
        float h = horizontalSpeed * Input.GetAxis("Mouse X");
        float v = verticalSpeed * Input.GetAxis("Mouse Y");

        // The keyboard overrides the controller if a key is pressed down
        translationX = (Input.GetKey("a") ? -speed : translationX);
        translationX = (Input.GetKey("d") ?  speed : translationX);
        translationZ = (Input.GetKey("s") ? -speed : translationZ);
        translationZ = (Input.GetKey("w") ?  speed : translationZ);

        // Scaled down for time
        translationZ *= Time.deltaTime;
        translationX *= Time.deltaTime;
        rotationX *= Time.deltaTime;
        rotationY *= Time.deltaTime;

        // From controller
        transform.Rotate(0, rotationX, 0);
        transform.Rotate(rotationY, 0, 0);

        // From mouse
        transform.Rotate(v, h, 0);

        // To prevent the camera from rolling 
        transform.Rotate(0, 0, -transform.eulerAngles.z);

        // Translation, placed after rotation to ensure accurate movement
        transform.Translate(0, 0, translationZ);
        transform.Translate(translationX, 0, 0);

        /*
           Input name    -> Axis Name in Unity  =>  Description
         * LeftStickX    ->  Joystick X axis    =>  x axis of left stick of XBONE controller
         * LeftStickY    ->  Joystick Y axis    =>  y axis of left stick of XBONE controller
         * LeftTrigger   ->  Joystick 3rd axis  =>  left trigger of XBONE controller
         * RightStickX   ->  Joystick 4th axis  =>  x axis of right stick of XBONE controller
         * RightStickY   ->  Joystick 5th axis  =>  y axis of right stick of XBONE controller
         * RightTrigger  ->  Joystick 6th axis  =>  right trigger of XBONE controller
         */
    }
}