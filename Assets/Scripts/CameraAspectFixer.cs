using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraAspectFixer : MonoBehaviour
{
    public float targetOrthoSize = 10f;


    public float referenceAspect = 1.5625f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        AdjustCamera();
    }

    void Update()
    {
        if (cam.orthographicSize != targetOrthoSize || Mathf.Abs(cam.aspect - referenceAspect) > 0.01f)
        {
            AdjustCamera();
        }
    }

    void AdjustCamera()
    {
        float newSize = targetOrthoSize * (referenceAspect / cam.aspect);
        cam.orthographicSize = newSize;
    }
}