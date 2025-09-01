using System;

public class MultimeterController
{
    private MultimeterModel _model;
    
    public event Action<WorkModes, float> OnDataUpdated;
    
    public MultimeterController()
    {
        _model = new MultimeterModel();
    }

    public void HandleRotateClockwise()
    {
        _model.ChangeToNextMode();
        NotifyViews();
    }

    public void HandleRotateCounterClockwise()
    {
        _model.ChangeToPreviousMode();
        NotifyViews();
    }
    
    private void NotifyViews()
    {
        OnDataUpdated?.Invoke(_model.CurrentWorkModes, _model.CurrentValue);
    }
    
    public void Initialize()
    {
        NotifyViews();
    }
}
