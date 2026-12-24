namespace ShiftRun.Input
{
    /// <summary>Gameplay commands produced by the input layer, independent of the physical source.</summary>
    public enum RunnerCommand
    {
        MoveLaneLeft = 0,
        MoveLaneRight = 1,
        Jump = 2,
        Slide = 3,
        Shift = 4
    }
}
