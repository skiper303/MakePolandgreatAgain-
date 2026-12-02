using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject treePrefab;
    [SerializeField] private int treeCount = 20;
    [SerializeField] private Vector2 areaCenter = Vector2.zero;
    [SerializeField] private Vector2 areaSize = new Vector2(30f, 20f);
    [SerializeField] private float minDistance = 1.5f;
    [SerializeField] private LayerMask blockingLayers;
    [SerializeField] private Transform player;
    [SerializeField] private float playerSafeRadius = 2f;

    void Start()
    {
        SpawnTrees();
    }

    void SpawnTrees()
    {
        int spawned = 0;
        int attempts = 0;

        while (spawned < treeCount && attempts < treeCount * 20)
        {
            attempts++;

            Vector2 pos = areaCenter + new Vector2(
                Random.Range(-areaSize.x / 2f, areaSize.x / 2f),
                Random.Range(-areaSize.y / 2f, areaSize.y / 2f));

            if (Physics2D.OverlapCircle(pos, minDistance, blockingLayers) != null) continue;
            if (player != null && Vector2.Distance(pos, player.position) < playerSafeRadius) continue;

            Instantiate(treePrefab, pos, Quaternion.identity);
            Physics2D.SyncTransforms();
            spawned++;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }
}