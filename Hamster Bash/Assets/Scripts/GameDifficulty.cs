
public static class GameDifficulty
{
    public enum Mode
    {
        Easy,
        Normal,
        Hard
    }

    public static Mode SelectedMode = Mode.Normal;

    public static int StartingDifficulty
    {
        get
        {
            switch (SelectedMode)
            {
                case Mode.Easy:
                    return 1;

                case Mode.Normal:
                    return 1;

                case Mode.Hard:
                    return 2;

                default:
                    return 1;
            }
        }
    }

    public static int MaximumDifficulty
    {
        get
        {
            switch (SelectedMode)
            {
                case Mode.Easy:
                    return 2;

                case Mode.Normal:
                    return 3;

                case Mode.Hard:
                    return 3;

                default:
                    return 3;
            }
        }
    }
}
