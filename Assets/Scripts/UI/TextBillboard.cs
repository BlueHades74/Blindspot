using UnityEngine;

public class TextBillboard : MonoBehaviour
{
    private Transform camTransform;
    private bool visible;

    private void Start()
    {
        camTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (camTransform != null)
        {
            transform.LookAt(camTransform.position);
        }
    }

    private void OnBecameVisible()
    {
        visible = true;
    }

    private void OnBecameInvisible()
    {
        visible = false;
    }
}
