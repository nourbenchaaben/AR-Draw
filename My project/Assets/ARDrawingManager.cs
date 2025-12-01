using UnityEngine;
using System.Collections.Generic;

public class ARDrawingManager : MonoBehaviour
{
    [Header("Drawing Settings")]
    public Material drawingMaterial;
    public float lineWidth = 0.002f; // AR scale
    public Color drawingColor = Color.black;
    public Transform imageTarget;     // The paper / AR surface
    public Vector2 referenceResolution = new Vector2(720, 1616); // phone screen

    private LineRenderer currentLine;
    private List<Vector3> currentPoints = new List<Vector3>();
    private bool isDrawing = false;
    private Camera arCamera;

    void Start()
    {
        arCamera = Camera.main;
        if (arCamera == null)
            Debug.LogWarning("AR Camera not assigned!");
    }

    void Update()
    {
        // --- TOUCH INPUT (mobile) ---
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

#if UNITY_EDITOR
            if (UnityEngine.EventSystems.EventSystem.current != null && 
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(-1))
#else
            if (UnityEngine.EventSystems.EventSystem.current != null && 
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(touch.fingerId))
#endif
                return;

            if (touch.phase == TouchPhase.Began)
                StartDrawing(touch.position);
            else if (touch.phase == TouchPhase.Moved && isDrawing)
                ContinueDrawing(touch.position);
            else if (touch.phase == TouchPhase.Ended)
                StopDrawing();
        }

        // --- MOUSE INPUT (Editor testing) ---
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
            StartDrawing(Input.mousePosition);

        if (Input.GetMouseButton(0) && isDrawing)
            ContinueDrawing(Input.mousePosition);

        if (Input.GetMouseButtonUp(0))
            StopDrawing();
#endif
    }

    void StartDrawing(Vector2 screenPos)
    {
        isDrawing = true;
        currentPoints.Clear();

        GameObject lineObj = new GameObject("DrawLine");
        lineObj.transform.SetParent(imageTarget);
        lineObj.transform.localPosition = Vector3.zero;

        currentLine = lineObj.AddComponent<LineRenderer>();
        if (drawingMaterial != null)
            currentLine.material = drawingMaterial;

        currentLine.startWidth = lineWidth;
        currentLine.endWidth = lineWidth;
        currentLine.positionCount = 0;
        currentLine.startColor = drawingColor;
        currentLine.endColor = drawingColor;
        currentLine.useWorldSpace = false;
        currentLine.numCapVertices = 5;
    }

    void ContinueDrawing(Vector2 screenPos)
    {
        if (currentLine == null || arCamera == null) return;

        Ray ray = arCamera.ScreenPointToRay(screenPos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Vector3 localPos = imageTarget.InverseTransformPoint(hit.point);
            localPos.y = 0.001f;

            if (currentPoints.Count == 0 || 
                Vector3.Distance(currentPoints[currentPoints.Count - 1], localPos) > 0.001f)
            {
                currentPoints.Add(localPos);
                currentLine.positionCount = currentPoints.Count;
                currentLine.SetPosition(currentPoints.Count - 1, localPos);
            }
        }
    }

    void StopDrawing()
    {
        isDrawing = false;
    }

    // --- UI FUNCTIONS ---
    public void ClearAllDrawings()
    {
        List<GameObject> toDestroy = new List<GameObject>();

        foreach (Transform child in imageTarget)
        {
            if (child.name.Contains("DrawLine"))
                toDestroy.Add(child.gameObject);
        }

        foreach (GameObject go in toDestroy)
            Destroy(go);
    }

    public void ChangeColor(Color newColor)
    {
        drawingColor = newColor;
    }
}
