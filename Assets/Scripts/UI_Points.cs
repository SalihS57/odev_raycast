using UnityEngine;

public class UI_Points : MonoBehaviour
{
    public static UI_Points instance;
    public TMPro.TextMeshProUGUI pointsText;
    public int points;
    private void Awake()
    {
        instance = this;
    }
    public void AddPoints(int amount)
    {
        points += amount;
        pointsText.text = "Points: " + points;
        Debug.Log("Points: " + points);
    }
}
