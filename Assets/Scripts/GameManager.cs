using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int Life {get; private set;} = 3;
    public static int Score {get; private set;} = 0;
    public static int HiScore {get; private set;}
    public static List<int> Bricks = new List<int>(){ 0, 24, 15 };
    
    public static void SetScore(int newscore) { Score = newscore; }
    public static void UpdateScore(int newscore) { Score += newscore; }
    public static void SetLifes(int newlife) { Life = newlife; }
    public static void UpdateLifes(int newlife) { Life += newlife; }
    public static void CheckHiScore() { if (Score > HiScore) { HiScore = Score; } }
}
