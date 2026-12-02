using UnityEngine;

public class ChoppableTree : MonoBehaviour
{
    [SerializeField] private int hitsToChop = 3;
    [SerializeField] private int woodDrop = 1;
    private int hits;
    
    public void Hit()
    {
        hits++;
        if (hits >= hitsToChop)
        {
        Inventory.Instance.AddWood(woodDrop);
        Destroy(gameObject);
        }
    }

}