using Expedition33_ModCreator.Edits;

namespace Expedition33_ModCreator.Mods;

public static class MainMenuMod
{
    private static readonly string filesPath = "C:\\Users\\jak-a\\Desktop\\legacy";

    private static readonly string modOutputPath = Path.Combine(Directory.GetCurrentDirectory(), "output", $"{nameof(MainMenuMod)}_P");

    private static readonly List<(string, string)> alterMainMenuStrings =
    [
        ("ST_MM_LOAD_TITLE", "Continue Expedition")
    ];

    public static void Run()
    {
        AlterMainMenuText();
    }

    private static void AlterMainMenuText()
    {
        MainMenuStringEditor mainMenuStringEditor = new(filesPath, modOutputPath);
        mainMenuStringEditor.AlterStrings(alterMainMenuStrings);
        mainMenuStringEditor.SaveChanges();
    }
}
