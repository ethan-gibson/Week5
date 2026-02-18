using System;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace
{
	public class PlayerShoot : MonoBehaviour
	{
		[SerializeField] private GameObject shotPrefab;
		private bool hasShot = true;

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				if (!hasShot) { return;}
				hasShot = false;
				HudManager.Instance.ToggleAmmoIndicator(false);
				Instantiate(shotPrefab, transform.position, Quaternion.identity);
			}
		}

		public void AddAmmo()
		{
			Debug.Log("AddAmmo");
			hasShot = true;
			HudManager.Instance.ToggleAmmoIndicator(true);
		}
	}
}