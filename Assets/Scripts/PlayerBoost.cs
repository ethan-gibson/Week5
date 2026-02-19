using System;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace
{
	public class PlayerBoost : MonoBehaviour
	{
		private bool hasBoost;
		private PlayerControls controls;

		private void Awake()
		{
			controls = GetComponent<PlayerControls>();
		}

		private void Update()
		{
			if (!Input.GetKeyDown(KeyCode.Space)) { return; }
			if (!hasBoost) { return;}
			hasBoost = false;
			HudManager.Instance.ToggleBoostIndicator(false);
			controls.Boost();
		}

		public void AddBoost()
		{
			Debug.Log("AddBoost");
			hasBoost = true;
			HudManager.Instance.ToggleBoostIndicator(true);
		}
	}
}