using UnityEngine;
using System.Collections.Generic;
using System;

public class RandomSpawner : MonoBehaviour
{
    [SerializeField]
    private List<Vector3> buttonPosition; // position for button
    public List<GameObject> button; //actual button
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < button.Count; i++)
        {
            buttonPosition.Add(button[i].transform.position);
        }
        if (buttonPosition.Count == 0 || button.Count == 0)
        {
            Debug.LogWarning("buttonPosition or button is not assigned in the inspector.");
        }
        for (int i = 0; i < button.Count; i++)
        {
            int buttonPositionnumber = UnityEngine.Random.Range(0, buttonPosition.Count);
            button[i].transform.position = buttonPosition[buttonPositionnumber];
            buttonPosition.RemoveAt(buttonPositionnumber);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
