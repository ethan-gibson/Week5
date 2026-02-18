using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float slowSpeed;
    [SerializeField] private float timeSlowed;
    private CharacterController  characterController;

    private const float gravity = 9.81f;
    private Vector3 velocity;
    private bool isGrounded;
    private float currentSpeed;
    
    public float CurrentSpeed => currentSpeed;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        currentSpeed = moveSpeed;
    }

    private void FixedUpdate()
    {
        isGrounded = characterController.isGrounded;

        if (!isGrounded)
        {
            velocity.y = -2;
        }
        
        float _horizontal = Input.GetAxis("Horizontal");
        float _vertical = Input.GetAxis("Vertical");
        
        Vector3 _move = new Vector3(_horizontal, 0, _vertical);
        characterController.Move(_move * (currentSpeed * Time.deltaTime));
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    public void SlowDown()
    {
        currentSpeed = moveSpeed;
        StopAllCoroutines();
        StartCoroutine(slowDownTemp());
    }
    
    private IEnumerator slowDownTemp()
    {
        currentSpeed = slowSpeed;
        Debug.Log(currentSpeed);
        yield return new WaitForSeconds(timeSlowed);
        currentSpeed = moveSpeed;
        Debug.Log(currentSpeed);
    }
}
