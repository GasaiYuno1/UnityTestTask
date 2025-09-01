using UnityEngine;

public class MultimeterModel
{
    private WorkModes currentWorkModes = WorkModes.Neutral;
    private float _r = 1000;
    private float _p = 400;
    
    public WorkModes CurrentWorkModes => currentWorkModes;
    public float CurrentValue => CalculateValue();
    
    private float CalculateValue()
    {
        return currentWorkModes switch
        {
            WorkModes.Neutral => 0f,
            WorkModes.Power => Mathf.Sqrt(_p / _r),
            WorkModes.AlternatingCurrent => 0.01f,
            WorkModes.DirectCurrent => Mathf.Sqrt(_p * _r),
            WorkModes.Resistance => _r,
            _ => 0f
        };
    }
    
    public void ChangeToNextMode()
    {
        int newWorkMode = ((int)currentWorkModes + 1) % 5;
        currentWorkModes = (WorkModes)newWorkMode;
    }
    
    public void ChangeToPreviousMode()
    {
        int newWorkMode = ((int)currentWorkModes - 1);
        if (newWorkMode < 0) newWorkMode = 4;
        currentWorkModes = (WorkModes)newWorkMode;
    }
}
