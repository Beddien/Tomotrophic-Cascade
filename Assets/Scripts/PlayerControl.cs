using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    public float speed = 5.0f;

    public GameObject target;
    public GameObject followRegion;
    public int aimRadius = 100;
    public Camera mainCamera;
    public int cameraState = 0;
    public GameObject endScreen;

    // Update is called once per frame
    void Update()
    {
    


    // Basic movement along the x and z axes
    transform.Translate(Vector2.right * Input.GetAxis("Horizontal") * speed * Time.deltaTime);
	transform.Translate(Vector3.forward * Input.GetAxis("Vertical") * speed * Time.deltaTime);

    // Follow region positioning, making sure to always keep it behind the player as the player moves
    followRegion.transform.position = new Vector3((float)(Input.GetAxis("Horizontal") * -3.25 + transform.position.x),
    transform.position.y, (float)(-1.5 + transform.position.z));

    // Decision logic for choosing the next tomotroph to be thrown


    // Target positioning
    // Draws rays from the camera and places the target on the hit point when ray collides
    // With a 'Ground' object. If the hit point is beyond the aim radius' limit,
    // Clamps the target's position to the edge of the circle.
    
    Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
    Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f);
    if (Physics.Raycast(ray, out RaycastHit hit)) 
        {
        if (hit.collider.CompareTag("Ground"))
            {
                target.GetComponent<MeshRenderer>().enabled = true;
                UnityEngine.Vector3 offset = hit.point - transform.position;
                
                UnityEngine.Vector3 clamped = UnityEngine.Vector3.ClampMagnitude(offset, aimRadius);
                target.transform.position = new Vector3(transform.position.x + clamped.x, hit.point.y, transform.position.z + clamped.z);
                
            }


        else
            {
                target.GetComponent<MeshRenderer>().enabled = false;
            }
        }
    
    if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TomotrophBehavior closest = TomotrophManager.GetClosest(transform.position);
            if (closest != null)
            {
                closest.Throw(target.transform.position);
                Debug.Log("tomotroph thrown");
                
            }
            closest = null;
        }

    if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            TomotrophManager.RecallAll(transform.position);
        }
        
    if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            if (cameraState == 2)
            {
                cameraState = 0;
                mainCamera.transform.position = transform.position + new Vector3(0.08f, 3.34f, -6.02f);
            }
            else if (cameraState == 1)
            {
                cameraState++;
                mainCamera.transform.position = transform.position + new Vector3(0.08f, 7.46f, -13.62f);
            }
            else if (cameraState == 0)
            {
                
                cameraState++; // ||||||
                // Bug where this \/\/\/ doesn't activate the first time it is pressed
                mainCamera.transform.position = transform.position + new Vector3(0.08f, 3.94f, -7.46f);
            }
        }
    if (Input.GetKeyDown(KeyCode.Space)){
        
            if (speed == 5.0)
            {
                speed = 7.5f;
            }
            else if (speed == 7.5)
            {
                speed = 5;
            }
                
        }
        

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Tomotroph"))
        {
            Physics.IgnoreCollision(GetComponent<CapsuleCollider>(), other, true);
        }

        if (other.gameObject.CompareTag("End"))
        {
            EndTheGame();
        }
    }

    void EndTheGame()
    {
        endScreen.SetActive(true);
        Time.timeScale = 0;
    }
}