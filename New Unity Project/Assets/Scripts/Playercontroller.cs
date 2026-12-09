using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Playercontroller : MonoBehaviour
{
    public float speed = 0; 
    private Rigidbody rb;
    private float movementX;
    private float movementY;
    private float rotaZ;
    public float stepAngle = 90;
    Vector3 currentEuler;
    Vector3 destinationEuler;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent <Rigidbody>(); 
        currentEuler = transform.rotation.eulerAngles;
        destinationEuler = currentEuler;
    }
    
    void Update ()
    {
        if(Input.GetKeyDown(KeyCode.P)){
            destinationEuler.z += stepAngle;
        }
        if(Input.GetKeyDown(KeyCode.O)){
            destinationEuler.z -= stepAngle;
        }
        currentEuler = Vector3.Lerp(currentEuler , destinationEuler , Time.deltaTime * 2);
        transform.rotation = Quaternion.Euler(currentEuler);
    } 

        void OnMove (InputValue movementValue)
    {
   	Vector2 movementVector = movementValue.Get<Vector2>(); 
   	movementX = movementVector.x; 
	movementY = movementVector.y; 
    }
    private void FixedUpdate() 
   {
   	
   	Vector3 movement = new Vector3 (movementX, 0.0f, movementY);
   	rb.AddForce(movement * speed);
   }
}
