using System;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int Index_firstcard;
    public int Index_secondcard;
    private Image finalimg;
    public float timeLimit = 300f; // seconds
    private float timer;
    private bool isGameOver = false;

    [SerializeField]
    private GameObject gameOverPanel;
    [SerializeField]
    private TextMeshProUGUI timerText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
            timer = timeLimit;
    }
    void Update()
    {  
        if (isGameOver) return;
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = 0f;
            isGameOver = true;
            gameOverPanel.SetActive(true);
            Debug.Log("Game Over");
        }
        timerText.text = "Time: " + Mathf.Ceil(timer).ToString();
    }

    public void SetIndex(int index)
    {
        if (isGameOver) return;
        Index_firstcard = Index_secondcard;
        Index_secondcard = index;
        if (Index_firstcard != 0 && Index_secondcard != 0)
        {
            if (Index_firstcard + 100 == Index_secondcard || Index_firstcard == Index_secondcard + 100)
            {
                Debug.Log("Match");
                Destroy(GameObject.Find(Index_firstcard.ToString()),0.3f);
                Destroy(GameObject.Find(Index_secondcard.ToString()),0.3f);
                if (Index_firstcard > 100)
                {
                    Index_firstcard -= 100;
                }
                Debug.Log("First Card Index is: " + Index_firstcard);
                finalimg = GameObject.Find("Img" + Index_firstcard.ToString()).GetComponent<Image>();
                Debug.Log("Final Image is: " + finalimg);
                finalimg.color = Color.white;
            }
            else
            {
                Debug.Log("Not Match");
                Index_firstcard = 0;
                Index_secondcard = 0;
            }

        }
   }
}
