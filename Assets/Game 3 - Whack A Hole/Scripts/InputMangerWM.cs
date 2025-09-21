using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class InputManagerWM : MonoBehaviour
{
    public static InputManagerWM Instance;

    public event Action<Vector2, GameObject> OnHit;
    public event Action<Vector2> OnTap;
    public event Action<int, Vector2, GameObject> OnHitWithFingerId; // Optional: includes finger ID
    public event Action<int, Vector2> OnTapWithFingerId; // Optional: includes finger ID

    [SerializeField] private Camera mainCamera;

    private Dictionary<int, bool> touchProcessed = new Dictionary<int, bool>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update()
    {
        ProcessTouches();

        // Keep mouse support for editor/testing
        #if UNITY_EDITOR
        ProcessMouseInput();
        #endif
    }

    private void ProcessTouches()
    {
        foreach (Touch touch in Input.touches)
        {
            if (touch.phase == TouchPhase.Began)
            {
                if (IsPointerOverUI(touch.fingerId))
                    continue;

                Vector2 pos = mainCamera.ScreenToWorldPoint(touch.position);
                RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);

                if (hit.collider != null)
                    OnHit?.Invoke(pos, hit.collider.gameObject);
                else
                    OnTap?.Invoke(pos);
            }
        }
    }


    private void ProcessMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (IsPointerOverUI())
                return;

            Vector2 pos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);

            if (hit.collider != null)
                OnHit?.Invoke(pos, hit.collider.gameObject);
            else
                OnTap?.Invoke(pos);
        }
    }


    // Optional: Helper method to check if a specific finger is currently touching
    public bool IsFingerTouching(int fingerId)
    {
        foreach (Touch touch in Input.touches)
        {
            if (touch.fingerId == fingerId && touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
            {
                return true;
            }
        }
        return false;
    }

    // Optional: Get all active touch positions
    public List<Vector2> GetAllTouchPositions()
    {
        List<Vector2> positions = new List<Vector2>();
        foreach (Touch touch in Input.touches)
        {
            if (touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
            {
                positions.Add(mainCamera.ScreenToWorldPoint(touch.position));
            }
        }
        return positions;
    }

    private bool IsPointerOverUI(int fingerId = -1)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current);

        if (fingerId == -1)
            eventData.position = Input.mousePosition;
        else
            eventData.position = Input.GetTouch(fingerId).position;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results.Count > 0;
    }
}