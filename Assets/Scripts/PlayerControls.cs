using System.Collections;
using UnityEngine;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotateSpeed;
    private CharacterController  characterController;

    private const float gravity = 9.81f;
    private Vector3 velocity;
    private bool isGrounded;
    private float currentSpeed;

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

        transform.Rotate(0, _horizontal * rotateSpeed * Time.deltaTime, 0);

        Vector3 _move = transform.forward * (_vertical * currentSpeed * Time.deltaTime);
        characterController.Move(_move);

        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    public void Boost()
    {
        StopAllCoroutines();
        StartCoroutine(boost());
    }

    private IEnumerator boost()
    {
        currentSpeed+=10;
        yield return new WaitForSeconds(5);
        currentSpeed-=10;
    }
}
