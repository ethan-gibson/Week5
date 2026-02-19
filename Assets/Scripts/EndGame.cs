using System;
using UnityEngine;

namespace DefaultNamespace
{
	public class EndGame : MonoBehaviour
	{
		private void OnTriggerEnter(Collider _other)
		{
			if (!_other.gameObject.CompareTag("Player")) { return; }
			HudManager.Instance.EndGame();
			Destroy(gameObject);
		}
	}
}