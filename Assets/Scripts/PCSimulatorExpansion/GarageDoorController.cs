using System.Collections;
using UnityEngine;

/// <summary>Attach to a garage door object. Assign a pivot or this transform.</summary>
public class GarageDoorController : MonoBehaviour
{
    [SerializeField] private Transform door;
    [SerializeField] private Vector3 openLocalOffset = new Vector3(0f, 3f, 0f);
    [SerializeField] private float moveDuration = 2f;
    [SerializeField] private bool startOpen;
    private Vector3 closedPosition;
    private Coroutine motion;
    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (door == null) door = transform;
        closedPosition = door.localPosition;
        IsOpen = startOpen;
        if (startOpen) door.localPosition = closedPosition + openLocalOffset;
    }
    public void Toggle() { SetOpen(!IsOpen); }
    public void Open() { SetOpen(true); }
    public void Close() { SetOpen(false); }
    public void SetOpen(bool open)
    {
        IsOpen = open;
        if (motion != null) StopCoroutine(motion);
        motion = StartCoroutine(Animate(open ? closedPosition + openLocalOffset : closedPosition));
    }
    private IEnumerator Animate(Vector3 target)
    {
        Vector3 from = door.localPosition;
        float elapsed = 0f;
        float duration = Mathf.Max(0.05f, moveDuration);
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            door.localPosition = Vector3.LerpUnclamped(from, target, t);
            yield return null;
        }
        door.localPosition = target;
        motion = null;
    }
}
