using UnityEngine;

public class RoomBoxSpawner : MonoBehaviour
{
    [Header("Box Count (inclusive)")]
    [SerializeField] private int minBoxes = 4;
    [SerializeField] private int maxBoxes = 20;

    [Header("Room Area (local to this object)")]
    [SerializeField] private Vector3 roomSize = new Vector3(10f, 0f, 10f);
    [SerializeField] private float floorY = 0f;

    [Header("Box Settings")]
    [Tooltip("Optional prefab. If left empty, a default cube is created.")]
    [SerializeField] private GameObject boxPrefab;
    [SerializeField] private Vector3 boxSize = Vector3.one;
    [SerializeField] private int maxPlacementAttempts = 30;

    private void Start()
    {
        SpawnBoxes();
    }

    public void SpawnBoxes()
    {
        int lower = Mathf.Max(4, minBoxes);
        int upper = Mathf.Min(20, maxBoxes);
        if (upper < lower) upper = lower;

        int boxCount = Random.Range(lower, upper + 1);

        int spawned = 0;
        for (int i = 0; i < boxCount; i++)
        {
            if (TryGetFreePosition(out Vector3 position))
            {
                CreateBox(position, i);
                spawned++;
            }
        }

        Debug.Log($"RoomBoxSpawner: requested {boxCount} boxes, spawned {spawned}.");
    }

    private bool TryGetFreePosition(out Vector3 position)
    {
        Vector3 halfRoom = roomSize * 0.5f;
        Vector3 halfBox = boxSize * 0.5f;

        for (int attempt = 0; attempt < maxPlacementAttempts; attempt++)
        {
            float x = Random.Range(-halfRoom.x + halfBox.x, halfRoom.x - halfBox.x);
            float z = Random.Range(-halfRoom.z + halfBox.z, halfRoom.z - halfBox.z);

            position = transform.position + new Vector3(x, 0f, z);
            position.y = floorY + halfBox.y; 

            if (!Physics.CheckBox(position, halfBox * 0.99f))
                return true;
        }

        position = Vector3.zero;
        return false;
    }

    private void CreateBox(Vector3 position, int index)
    {
        Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        GameObject box;
        if (boxPrefab != null)
        {
            box = Instantiate(boxPrefab, position, rotation, transform);
        }
        else
        {
            box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.transform.SetPositionAndRotation(position, rotation);
            box.transform.localScale = boxSize;
            box.transform.SetParent(transform);
        }

        box.name = $"Box_{index + 1}";
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 center = new Vector3(transform.position.x, floorY, transform.position.z);
        Gizmos.DrawWireCube(center, new Vector3(roomSize.x, 0.05f, roomSize.z));
    }
}