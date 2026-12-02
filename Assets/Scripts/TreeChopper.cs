using UnityEngine;

public class TreeChopper : MonoBehaviour
{
    [SerializeField] private float range = 2f;
    private Camera cam;
    private BuildingPlacer placer;

    void Start()
    {
        cam = Camera.main;
        placer = GetComponent<BuildingPlacer>();
    }

    void Update()
    {
        if (placer != null && placer.IsBuilding) return;    
        if (!Input.GetMouseButtonDown(0)) return;

        Vector2 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        foreach (Collider2D col in Physics2D.OverlapPointAll(mouse))
        {
            ChoppableTree tree = col.GetComponent<ChoppableTree>();
            if (tree != null && Vector2.Distance(transform.position, tree.transform.position) <= range)
            {
                tree.Hit();
                return;
            }
        }
    }
}