using System;
using UnityEngine;

public class NpcCar : MonoBehaviour
{
    [SerializeField] private Vector2 speedRange;
    private float selectedSpeed;

    private void Awake()
    {
        selectedSpeed = UnityEngine.Random.Range(speedRange.x, speedRange.y);
    }

    private void FixedUpdate()
    {
        transform.Translate(Vector3.back * (selectedSpeed * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter(Collider _other)
    {
        if (_other.gameObject.CompareTag("Player"))
        {
            _other.gameObject.GetComponent<PlayerControls>().SlowDown();
            Destroy(gameObject);
        }
        if (_other.gameObject.CompareTag("Wall") || _other.gameObject.CompareTag("Projectile"))
        {
            Destroy(gameObject);
        }
    }
}
