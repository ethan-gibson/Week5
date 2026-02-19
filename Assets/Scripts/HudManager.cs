using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class HudManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text endScoreText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private PlayerControls playerControls;
    [SerializeField] private GameObject ammoIndicator;
    [SerializeField] private int roundLength;
    
    public static HudManager Instance;
    
    private float score = 10000;
    private bool gameOver;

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
        if(gameOver) {return;}
        score -= 100 * Time.deltaTime;
        scoreText.text = new string($"Score: {score:N0}");
    }

    public void ToggleBoostIndicator(bool _toggle)
    {
        ammoIndicator.SetActive(_toggle);
    }

    public void EndGame()
    {
        gameOver = true;
        gameOverPanel.SetActive(true);
        endScoreText.text = "Final Score: " + score;
    }
}
