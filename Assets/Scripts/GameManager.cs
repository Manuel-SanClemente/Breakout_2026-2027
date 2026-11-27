using System;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    int score = 0;
    bool running = false;
    [SerializeField] int life = 3;
    [SerializeField] TextMeshProUGUI txtScore;
    [SerializeField] TextMeshProUGUI txtLife;

    void Start()
    {
        running = true;
    }

    void Update()
    {
        if (life == 0)
        {
            running = false;
        }
    }

    private void OnGUI()
    {
        txtScore.text = string.Format("{0,3:D3}", score);
        txtLife.text = string.Format("{0,2:D2}", life);
    }

    public void UpdateScore(int newscore)
    {
        score += newscore;
    }

    public void UpdateLifes(int newlife)
    {
        life += newlife;
    }

    public bool IsRunning()
    {
        return running;
    }
}
