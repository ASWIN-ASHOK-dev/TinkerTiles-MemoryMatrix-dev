using UnityEngine;
using UnityEngine.UI;

public class ClickManager : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;
    public Image img;
    public void OnClick(int index)
    {
        Debug.Log("Button Clicked");
        Debug.Log(index);
        Debug.Log(img);
        img.color = Color.white;
        Invoke("ColorReset", 1f);
        gameManager.SetIndex(index);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        img = gameObject.GetComponent<Image>();
    }

    // Update is called once per frame
    void ColorReset()
    {
        print("Color Reset");
        img.color = Color.black;
    }
}
