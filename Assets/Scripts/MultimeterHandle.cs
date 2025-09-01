using UnityEngine;

public class MultimeterHandle : MonoBehaviour
{
    readonly float[] _workModeAngles = { 0f, -45f, -135f, -225f, -315f };

    void Start()
    {
        MultimeterApp.Controller.OnDataUpdated += UpdateVisualRotation;
        MultimeterApp.Controller.Initialize();
    }

    void Update()
    {
        if (IsHovered())
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll < 0)
            {
                MultimeterApp.Controller.HandleRotateClockwise();
            }
            else if (scroll > 0)
            {
                MultimeterApp.Controller.HandleRotateCounterClockwise();
            }
        }
    }
    
    bool IsHovered()
    {
        Camera cam = Camera.main;
        if (cam == null) return false;
        
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            return hit.collider.GetComponentInParent<MultimeterHandle>() == this;
        }
        return false;
    }

    void UpdateVisualRotation(WorkModes workMode, float value)
    {
        float angle = _workModeAngles[(int)workMode];
        transform.localRotation = Quaternion.Euler(angle, 0, 0);
    }
    
}
