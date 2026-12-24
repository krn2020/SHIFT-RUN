namespace ShiftRun.Core
{
    /// <summary>Gameplay flow states owned by <see cref="GameFlow"/>.</summary>
    public enum GameState
    {
        MainMenu = 0,
        Countdown = 1,
        Running = 2,
        Paused = 3,
        GameOver = 4
    }

    /// <summary>Why the current run ended.</summary>
    public enum RunEndReason
    {
        None = 0,
        Collision = 1,
        Fell = 2,
        Completed = 3
    }

    /// <summary>Cause passed with the runner killed event.</summary>
    public enum DeathCause
    {
        Collision = 0,
        Fell = 1
    }

    /// <summary>Result of a SHIFT attempt.</summary>
    public enum ShiftOutcome
    {
        Success = 0,
        Perfect = 1,
        RejectedCooldown = 2,
        RejectedSegment = 3,
        RejectedUnsafe = 4,
        RejectedNotRunning = 5
    }
}
