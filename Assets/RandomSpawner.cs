using UnityEngine;
using System.Collections.Generic;
using System;

public class RandomSpawner : MonoBehaviour
{
    public List<GameObject> buttonPosition; // position for button
    public List<GameObject> button; //actual button
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (buttonPosition.Count == 0 || button.Count == 0)
        {
            Debug.LogWarning("buttonPosition or button is not assigned in the inspector.");
        }
        for (int i = 0; i < buttonPosition.Count; i++)
        {
            int buttonnumber = UnityEngine.Random.Range(0, button.Count);
            int buttonPositionnumber = UnityEngine.Random.Range(0, buttonPosition.Count);
            button[buttonnumber].transform.position = buttonPosition[buttonPositionnumber].transform.position;
            buttonPosition.RemoveAt(buttonPositionnumber);
            button.RemoveAt(buttonnumber);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
