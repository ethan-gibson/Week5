using System;
using System.Collections;
using System.IO.Ports;
using UnityEngine;

namespace DefaultNamespace
{
	public class ArduinoPlayerControls : MonoBehaviour
	{
		[SerializeField] private float moveSpeed;
		[SerializeField] private float rotateSpeed;
		private CharacterController  characterController;

		private const float gravity = 9.81f;
		private Vector3 velocity;
		private bool isGrounded;
		private float currentSpeed;
		
		private SerialPort serialPort;
		[SerializeField] private string portName = "COM3";
		[SerializeField] private int baudRate = 9600;

		private float arduinoHorizontal;
		private float arduinoVertical;

		private bool hasBoost;

		private void Start()
		{
			characterController = GetComponent<CharacterController>();
			currentSpeed = moveSpeed;
			
			serialPort = new SerialPort(portName, baudRate);
			serialPort.ReadTimeout = 50;

			try { serialPort.Open(); }
			catch (Exception _e)
			{
				Debug.Log($"Failed to open serial port {portName}. Error: {_e}");
			}
		}

		private void Update()
		{
			if (serialPort is not { IsOpen: true }) { return; }
			try
			{
				string _data = serialPort.ReadLine(); 
				string[] _dataSplit = _data.Split(' ');
				if (_dataSplit.Length == 2)
				{
					arduinoHorizontal = float.Parse(_dataSplit[0]);
					arduinoVertical = float.Parse(_dataSplit[1]);
				}
				else if (_data.Trim() == "BOOST")
				{
					Boost();
				}
			}
			catch (TimeoutException){}
			catch (Exception _e)
			{
				Debug.Log($"Serial port {portName} failed. Error: {_e}");
				throw;
			}
		}

		private void FixedUpdate()
		{
			isGrounded = characterController.isGrounded;

			if (!isGrounded)
			{
				velocity.y = -2;
			}

			float _horizontal = arduinoHorizontal;
			float _vertical = arduinoVertical;

			transform.Rotate(0, _horizontal * rotateSpeed * Time.deltaTime, 0);

			Vector3 _move = transform.forward * (_vertical * currentSpeed * Time.deltaTime);
			characterController.Move(_move);

			velocity.y += gravity * Time.deltaTime;
			characterController.Move(velocity * Time.deltaTime);
		}
		
		public void AddBoost()
		{
			Debug.Log("AddBoost");
			hasBoost = true;
			HudManager.Instance.ToggleBoostIndicator(true);
		}

		public void Boost()
		{
			if (!hasBoost) { return;}
			StopAllCoroutines();
			StartCoroutine(boost());
		}

		private IEnumerator boost()
		{
			currentSpeed += 10;
			yield return new WaitForSeconds(5);
			currentSpeed -= 10;
		}
	}
}