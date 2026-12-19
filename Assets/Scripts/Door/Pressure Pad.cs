using UnityEngine;

public class PressurePad : MonoBehaviour
{
    [SerializeField] private PressurePadDoor door;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Moving Box"))
        {
            float distance = Vector3.Distance(transform.position, other.transform.position);

            if (distance < 0.2f)
            {
                Rigidbody box = other.GetComponent<Rigidbody>();
                if (box != null)
                {
                    box.isKinematic = true;
                }

                MeshRenderer renderer = GetComponentInChildren<MeshRenderer>();
                if (renderer != null)
                {
                    renderer.material.color = Color.blue;
                }

                if (door != null)
                {
                    Debug.Log("Calling Open on " + door.name);
                    door.Open();
                }
                else
                {
                    Debug.LogWarning("PressurePad: Door reference is not assigned!");
                }

                Destroy(this);
            }
        }
    }
}