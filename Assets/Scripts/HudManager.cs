using System;
using TMPro;
using UnityEngine;

public class HudManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private PlayerControls playerControls;
    [SerializeField] private GameObject ammoIndicator;
    
    public static HudManager Instance;
    
    private float score;

    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void FixedUpdate()
    {
        score += 100 * playerControls.CurrentSpeed * Time.deltaTime;
        scoreText.text = new string($"Score: {score}");
    }

    public void ToggleAmmoIndicator(bool _toggle)
    {
        ammoIndicator.SetActive(_toggle);
    }
}
