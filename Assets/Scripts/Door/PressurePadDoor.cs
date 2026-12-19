using System.Collections;
using UnityEngine;

public class PressurePadDoor : MonoBehaviour
{
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 3f, 0f); // How far the door moves when open
    [SerializeField] private float openSpeed = 2f;

    private bool isOpen = false;

    public void Open()
    {
        Debug.Log("Door.Open() called on " + gameObject.name);
        if (isOpen) return;
        isOpen = true;
        StartCoroutine(SlideOpen());
    }

    private IEnumerator SlideOpen()
    {
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + openOffset;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * openSpeed;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.position = targetPos;
    }
}