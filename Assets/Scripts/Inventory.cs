using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }
    public int Wood {get; private set; }

    void Awake()
    {
        Instance = this;
    }

    public  void AddWood(int amount)
    {
        Wood += amount;
    }

    public bool SpendWood(int amount)
    {
        if (Wood < amount) return false;
        Wood -= amount;
        return true;
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(10, 10, 300, 40), "Drewno: " + Wood);
    }
}