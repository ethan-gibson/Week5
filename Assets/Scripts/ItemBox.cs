using UnityEngine;

namespace DefaultNamespace
{
	public class ItemBox : MonoBehaviour
	{
		private void OnTriggerEnter(Collider _other)
		{
			if (!_other.gameObject.CompareTag("Player")) { return; }
			_other.TryGetComponent<ArduinoPlayerControls>(out var _playerControls);
			if (_playerControls)
			{
				_other.GetComponent<ArduinoPlayerControls>().AddBoost();
				Destroy(gameObject);
				return;
			}
			_other.GetComponent<PlayerBoost>().AddBoost();
			Destroy(gameObject);
		}
	}
}