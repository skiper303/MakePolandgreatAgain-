using UnityEngine;
using UnityEngine.EventSystems;

public class BuildingPlacer : MonoBehaviour
{
    [SerializeField] private GameObject buildingPrefab;
    [SerializeField] private float gridSize = 1f;                // 0 = bez siatki
    [SerializeField] private Vector2 buildingSize = Vector2.one;  // rozmiar do sprawdzania kolizji
    [SerializeField] private LayerMask blockingLayers;            // warstwa z budynkami/przeszkodami
    [SerializeField] private float gap = 1f;

    public bool IsBuilding => buildMode;

    private Camera cam;
    private GameObject ghost;
    private bool buildMode;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
            ToggleBuildMode();

        if (!buildMode) return;

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            ToggleBuildMode();
            return;
        }

        Vector2 pos = GetMouseWorldPos();
        ghost.transform.position = pos;

        bool canPlace = CanPlace(pos);
        SetGhostColor(canPlace ? new Color(0f, 1f, 0f, 0.5f) : new Color(1f, 0f, 0f, 0.5f));

        if (Input.GetMouseButtonDown(0) && canPlace &&
            (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
        {
            Instantiate(buildingPrefab, pos, Quaternion.identity);
        }
    }

    void ToggleBuildMode()
    {
        buildMode = !buildMode;

        if (buildMode)
        {
            ghost = Instantiate(buildingPrefab);
            foreach (var col in ghost.GetComponentsInChildren<Collider2D>())
                col.enabled = false;
        }
        else if (ghost != null)
        {
            Destroy(ghost);
        }
    }

    Vector2 GetMouseWorldPos()
    {
        Vector3 p = cam.ScreenToWorldPoint(Input.mousePosition);
        if (gridSize > 0f)
        {
            p.x = Mathf.Round(p.x / gridSize) * gridSize;
            p.y = Mathf.Round(p.y / gridSize) * gridSize;
        }
        return p;
    }

    bool CanPlace(Vector2 pos)
    {
        Vector2 checkSize = buildingSize + Vector2.one * (gap * 2f) - Vector2.one * 0.1f;
        return Physics2D.OverlapBox(pos, checkSize, 0f, blockingLayers) == null;
    }

    void SetGhostColor(Color c)
    {
        foreach (var sr in ghost.GetComponentsInChildren<SpriteRenderer>())
            sr.color = c;
    }
}