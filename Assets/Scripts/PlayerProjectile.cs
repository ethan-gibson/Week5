using UnityEngine;

namespace DefaultNamespace
{
	public class PlayerProjectile : MonoBehaviour
	{
		[SerializeField] private float moveSpeed;
		private void FixedUpdate()
		{
			transform.Translate(Vector3.forward * (moveSpeed * Time.fixedDeltaTime));
		}

		private void OnTriggerEnter(Collider _other)
		{
			if (_other.gameObject.CompareTag("NpcCar"))
			{
				Destroy(_other.gameObject);
				Destroy(gameObject);
			}
			if (_other.gameObject.CompareTag("Wall"))
			{
				Destroy(gameObject);
			}
		}
	}
}