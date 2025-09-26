using System;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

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
    private GameObject Winpanel;
    [SerializeField]
    private TextMeshProUGUI timerText;

    private List<GameObject> cards;
    private bool iscompleted;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        timer = timeLimit;
        cards = gameObject.GetComponent<RandomSpawner>().button;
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
        if (Index_firstcard != 0 && Index_secondcard != 0)
        {
            if (Index_firstcard + 100 == Index_secondcard || Index_firstcard == Index_secondcard + 100)
            {
                Debug.Log("Match");
                Destroy(GameObject.Find(Index_firstcard.ToString()), 0.2f);
                Destroy(GameObject.Find(Index_secondcard.ToString()), 0.2f);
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
            }
            Index_firstcard = 0;
            Index_secondcard = 0;

        }
    }
    void LateUpdate()
    {
        if (!isGameOver)
        {
            iscompleted = true;
            foreach (GameObject item in cards)
            {
                if (item != null)
                {
                    iscompleted = false;
                    break;
                }
            }
            if (iscompleted)
            {
                isGameOver = true;
                Winpanel.SetActive(true);
                Debug.Log("You Win");
            }
        }
    }

    public void SetIndex(int index)
    {
        Index_firstcard = Index_secondcard;
        Index_secondcard = index;
        
    }
}
