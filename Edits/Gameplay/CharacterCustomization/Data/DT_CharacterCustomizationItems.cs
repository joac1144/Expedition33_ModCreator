using Expedition33_ModCreator.Edits.Base;
using System.Diagnostics;
using UAssetAPI.PropertyTypes.Structs;

namespace Expedition33_ModCreator.Edits.Gameplay.CharacterCustomization.Data;

public class DT_CharacterCustomizationItems(string filesPath, string modOutputRoot) : DataTableAsset<object>(filesPath, modOutputRoot)
{
    protected override string AssetPath => "Sandfall\\Content\\Gameplay\\CharacterCustomization\\Data";

    protected override string AssetName => "DT_CharacterCustomizationItems.uasset";

    public static readonly List<string> GustaveOutfits = [
        "SkinGustave_MirrorRenoir", "SkinGustave_Pure", "SkinGustave_LumiereSuit", "SkinGustave_Bikini", "SkinGustave_RealRenoir",
        "SkinGustave_Civil", "SkinGustave_Baguette", "SkinGustave_Chic", "SkinGustave_Esquie", "SkinGustave_Osquio", "SkinGustave_Visage"
    ];
    public static readonly List<string> GustaveFaces = [
        "FaceGustave_Curly", "FaceGustave_Noah", "FaceGustave_Charming", "FaceGustave_Default_WhiteVersion", "FaceGustave_Baguette",
        "FaceGustave_Renoir", "FaceGustave_Chic", "FaceGustave_BunBraid", "FaceGustave_Simon", "FaceGustave_Esquie", "FaceGustave_Osquio"
    ];

    public static readonly List<string> LuneOutfits = [
        "SkinLune_Pure", "SkinLune_Danseuse", "SkinLune_BikiniA", "SkinLune_BikiniB", "SkinLune_Clea",
        "SkinLune_CivilianSkirt", "SkinLune_Civil", "SkinLune_Baguette", "SkinLune_Chic", "SkinLune_Esquie", "SkinLune_Osquio"
    ];
    public static readonly List<string> LuneFaces = [
        "FaceLune_Braid", "FaceLune_Frenchbob", "FaceLune_MessyBun", "FaceLune_Ponytail", "FaceLune_Voluminous",
        "FaceLune_Artist_s_One", "FaceLune_DoubleBraid", "FaceLune_HalfPonytail", "FaceLune_Short", "FaceLune_Wavy", "FaceLune_Default_WhiteVer",
        "FaceLune_Clea", "FaceLune_Baguette", "FaceLune_DoubleBun_Long", "FaceLune_DoubleBun", "FaceLune_Simon", "FaceLune_Esquie", "FaceLune_Osquio"
    ];

    public static readonly List<string> MaelleOutfits = [
        "SkinMaelle_Alicia", "SkinMaelle_Pure", "SkinMaelle_ActeIII", "SkinMaelle_Bikini", "SkinMaelle_Clea", "SkinMaelle_CivilianSkirt",
        "SkinMaelle_CivilianLumiere", "SkinMaelle_Baguette", "SkinMaelle_Obscur", "SkinMaelle_Lumiere", "SkinMaelle_Chic", "SkinMaelle_Esquie", "SkinMaelle_Osquio"
    ];
    public static readonly List<string> MaelleFaces = [
        "FaceMaelle_DoubleBraid", "FaceMaelle_ActeIII", "FaceMaelle_Voluminous", "FaceMaelle_FrenchBob", "FaceMaelle_Rebellious", "FaceMaelle_MessyBun",
        "FaceMaelle_Short", "FaceMaelle_Artist_s_One", "FaceMaelle_Braid", "FaceMaelle_Vintage", "FaceMaelle_Default_WhiteVersion",
        "FaceMaelle_DoubleBraid_WhiteVersion", "FaceMaelle_Short_WhiteVersion", "FaceMaelle_Clea", "FaceMaelle_Alicia", "FaceMaelle_Baguette",
        "FaceMaelle_Chic", "FaceMaelle_DoubleBun_Long", "FaceMaelle_DoubleBun", "FaceMaelle_Simon", "FaceMaelle_Esquie", "FaceMaelle_Osquio"
    ];

    public static readonly List<string> ScielOutfits = [
        "SkinSciel_Pure", "SkinSciel_Danseuse", "SkinSciel_BikiniA", "SkinSciel_BikiniB", "SkinSciel_Clea", "SkinSciel_CivilianSkirt",
        "SkinSciel_Civil", "SkinSciel_Baguette", "SkinSciel_Chic", "SkinSciel_Esquie", "SkinSciel_Osquio"
    ];
    public static readonly List<string> ScielFaces = [
        "FaceSciel_CurlyShort", "FaceSciel_OldConcept", "FaceSciel_Rebellious", "FaceSciel_Voluminous", "FaceSciel_Short", "FaceSciel_Ponytail", "FaceSciel_DoubleBraid",
        "FaceSciel_Vintage", "FaceSciel_FrenchBob", "FaceSciel_Braid", "FaceSciel_Artist_s_One", "FaceSciel_Default_WhiteVersion", "FaceSciel_Clea",
        "FaceSciel_Baguette", "FaceSciel_DoubleBun_Long", "FaceSciel_DoubleBun", "FaceSciel_Simon", "FaceSciel_Esquie", "FaceSciel_Osquio"
    ];

    public static readonly List<string> VersoOutfits = [
        "SkinVerso_Pure", "SkinVerso_Pelerin", "SkinVerso_Mirror", "SkinVerso_BikiniA", "SkinVerso_BikiniB", "SkinVerso_NoArmBand", "SkinVerso_RealRenoir",
        "SkinVerso_Civil", "SkinVerso_Obscur", "SkinVerso_Baguette", "SkinVerso_Clair", "SkinVerso_Chic", "SkinVerso_Esquie", "SkinVerso_Osquio", "SkinVerso_Visage"
    ];
    public static readonly List<string> VersoFaces = [
        "FaceVerso_Samourai", "FaceVerso_bun", "FaceVerso_Handsome", "FaceVerso_Curly", "FaceVerso_Default_WhiteVersion", "FaceVerso_Baguette",
        "FaceVerso_Renoir", "FaceVerso_Chic", "FaceVerso_BunBraid", "FaceVerso_Simon", "FaceVerso_Esquie", "FaceVerso_Osquio"
    ];

    public static readonly List<string> MonocoOutfits = [
        "SkinMonoco_Pure", "SkinMonoco_Lumiere", "SkinMonoco_Bikini", "SkinMonoco_Civilian", "SkinMonoco_Chic", "SkinMonoco_Esquie", "SkinMonoco_Osquio", "SkinMonoco_Baguette"
    ];
    public static readonly List<string> MonocoFaces = [
        "FaceMonoco_Viking", "FaceMonoco_Pure", "FaceMonoco_FrenchBob", "FaceMonoco_DoubleBun", "FaceMonoco_Chic", "FaceMonoco_Esquie",
        "FaceMonoco_Osquio", "FaceMonoco_Simon", "FaceMonoco_Baguette"
    ];

    public List<string> GetAllOutfits(Predicate<string> predicate)
    {
        List<string> outfits = [];
        for (int i = 0; i < DataTable!.Data.Count; i++)
        {
            StructPropertyData entry = DataTable.Data[i];
            string outfitName = entry.Name.Value.Value;

            if (predicate(outfitName))
            {
                Debug.WriteLine(outfitName);
                outfits.Add(outfitName);
            }
        }

        return outfits;
    }
}
