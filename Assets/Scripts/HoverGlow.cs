using UnityEngine;

public class HoverGlow : MonoBehaviour
{
    public Color glowColor;
    public float glowIntensity ;
    public LayerMask hoverLayers;
    public float maxDistance;

    Camera _cam;
    Renderer _current;
    Color _originalColor;
    bool _isGlowing;
    
    void Awake()
    {
        _cam = GetComponent<Camera>() ?? Camera.main;
    }

    void Update()
    {
        if (_cam == null) return;
        
        Ray ray = _cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hoverLayers))
        {
            var rend = hit.collider.GetComponentInParent<Renderer>();
            if (rend != null && rend != _current)
            {
                ClearCurrent();
                SetNew(rend);
            }
        }
        else
        {
            ClearCurrent();
        }
    }

    void SetNew(Renderer rend)
    {
        if (rend == null) return;
        
        _current = rend;
        var mat = _current.material;
        
        if (mat.HasProperty("_Color"))
        {
            _originalColor = mat.color;
            mat.color = Color.Lerp(_originalColor, glowColor, glowIntensity * 0.5f);
            _isGlowing = true;
        }
    }

    void ClearCurrent()
    {
        if (_current == null || !_isGlowing) return;
        
        var mat = _current.material;
        if (mat.HasProperty("_Color"))
        {
            mat.color = _originalColor;
        }
        
        _current = null;
        _isGlowing = false;
    }

}