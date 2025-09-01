public static class MultimeterApp
{
    private static MultimeterController _controller;
    
    public static MultimeterController Controller
    {
        get { return _controller ??= new MultimeterController(); }
    }
}

