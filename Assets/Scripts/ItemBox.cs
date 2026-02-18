using UnityEngine;

namespace DefaultNamespace
{
	public class ItemBox : MonoBehaviour
	{
		[SerializeField] private float moveSpeed;
		private void FixedUpdate()
		{
			transform.Translate(Vector3.back * (moveSpeed * Time.fixedDeltaTime));
		}

		private void OnTriggerEnter(Collider _other)
		{
			if (_other.gameObject.CompareTag("Player"))
			{
				_other.gameObject.GetComponent<PlayerShoot>().AddAmmo();
				Destroy(gameObject);
			}
			if (_other.gameObject.CompareTag("Wall"))
			{
				Destroy(gameObject);
			}
		}
	}
}