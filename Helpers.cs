namespace Expedition33_ModCreator;

public static class Helpers
{
    public static string GetRowNameTrimmed(string rowName)
    {
        return rowName.Split("_")[0];
    }
}
