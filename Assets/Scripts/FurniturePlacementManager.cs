using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class FurniturePlacementManager : MonoBehaviour
{

    [SerializeField] private GameObject[] furniturePrefab;
    [SerializeField] private XROrigin xrOrigin;
    [SerializeField] private ARPlaneManager arPlaneManager;
    [SerializeField] private ARRaycastManager arRaycastManager;
    [SerializeField] private LayerMask selectableLayerMask;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private static int _index = 0;
    private static int maxIndex = 0;

    [SerializeField]
    InputActionReference press;
    [SerializeField]
    InputActionReference point;


    public static int Index {
        get { return _index; }
         private  set {
            if (_index < 0) {_index=0; }
            if (_index > maxIndex) { _index = maxIndex; }
            _index = value;
        }
    }

    void Awake()
    {
        maxIndex = furniturePrefab.Length - 1;
    }


    void OnEnable()
    {
        //EnhancedTouchSupport.Enable();

        press.action.Enable();
        point.action.Enable();
        press.action.performed += TouchAction_performed;
    }

    private void TouchAction_performed(InputAction.CallbackContext obj)
    {
        Debug.Log("Pressed");
       Vector2 touchPoosition=point.action.ReadValue<Vector2>();
            Ray ray= xrOrigin.Camera.ScreenPointToRay(touchPoosition);
        var a = Physics.Raycast(ray, out RaycastHit hitInfo, 10f, selectableLayerMask);
        if (a) { 
            hitInfo.transform.gameObject.SetActive(false);
        }
        if (!a&&Physics.Raycast(ray,out  hitInfo,10f) && IsButtonPressed()==false) {
            Instantiate(furniturePrefab[Index], hitInfo.point,
        Quaternion.identity);
        }
        Debug.Log("UnDetected");

    }

    void OnDisable()
    {
        press.action.performed -= TouchAction_performed;

        //EnhancedTouchSupport.Disable();
    }
 

    void Update()
    {
        //Debug.Log("Update running");
        //if (Input.touchCount == 0) return;
        //if (Touch.activeTouches.Count ==0) return;


        //Touch touch = Touch.activeTouches[0];

        //if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began) {
        //    if (arRaycastManager.Raycast(touch.screenPosition, hits, TrackableType.PlaneWithinPolygon)) {
        //        Instantiate(furniturePrefab[Index], hits[0].pose.position, hits[0].pose.rotation);
        //    }
        //}
        //Touch touch = Input.GetTouch(0);

        //if (touch.phase == TouchPhase.Began)
        //{
        //    Debug.Log("Touch detected");

        //    if (arRaycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        //    {
        //        Debug.Log("Plane hit");

        //        Instantiate(furniturePrefab[Index],
        //            hits[0].pose.position,
        //            hits[0].pose.rotation);
        //    }
        //}

    }
    public void ChangeFurniture(int index)
    {
        Index = index;
    }

    public bool IsButtonPressed() {
        if (EventSystem.current.currentSelectedGameObject?.GetComponent<Button>() == null) return false;
        return true;
    }
}
