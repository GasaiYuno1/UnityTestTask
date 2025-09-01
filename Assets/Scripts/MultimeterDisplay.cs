using UnityEngine;
using TMPro;

public class MultimeterDisplay : MonoBehaviour
{
    [Header("Main Screen")]
    [SerializeField] private TextMeshPro mainScreenText3D;
    
    [Header("Reading Displays")]
    [SerializeField] private TextMeshProUGUI powerReading;
    [SerializeField] private TextMeshProUGUI alternatingCurrentReading;
    [SerializeField] private TextMeshProUGUI directCurrentReading;
    [SerializeField] private TextMeshProUGUI resistanceReading;

    void Start()
    {
        MultimeterApp.Controller.OnDataUpdated += UpdateDisplay;
        MultimeterApp.Controller.Initialize();
    }

    private void UpdateDisplay(WorkModes currentMode, float value)
    {
        UpdateMainScreen(value);
        UpdateReadings(currentMode, value);
    }

    private void UpdateMainScreen(float value)
    {
        string valueText = value.ToString("F2");
        
        if (mainScreenText3D != null)
            mainScreenText3D.text = valueText;
        
    }

    private void UpdateReadings(WorkModes currentMode, float value)
    {
        ClearAllReadings();
        
        switch (currentMode)
        {
            case WorkModes.Power:
                if (powerReading != null)
                    powerReading.text = "A " + value.ToString("F2");
                break;
            case WorkModes.AlternatingCurrent:
                if (alternatingCurrentReading != null)
                    alternatingCurrentReading.text = "~ " + value.ToString("F2");
                break;
            case WorkModes.DirectCurrent:
                if (directCurrentReading != null)
                    directCurrentReading.text = "V "+value.ToString("F2");
                break;
            case WorkModes.Resistance:
                if (resistanceReading != null)
                    resistanceReading.text = "Ω "+value.ToString("F2");
                break;
        }
    }

    private void ClearAllReadings()
    {
        if (powerReading != null) powerReading.text = "A 0.00";
        if (alternatingCurrentReading != null) alternatingCurrentReading.text = "~ 0.00";
        if (directCurrentReading != null) directCurrentReading.text = "V 0.00";
        if (resistanceReading != null) resistanceReading.text = "Ω 0.00";
    }
    
}
