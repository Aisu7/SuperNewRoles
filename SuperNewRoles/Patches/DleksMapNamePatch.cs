using HarmonyLib;
using SuperNewRoles.CustomOptions.Categories;

namespace SuperNewRoles.Patches;

/// <summary>
/// Dleksが有効な場合、ロビーの設定一覧に表示される
/// マップ名を「The Skeld」から「Dleks」に変更する。
///
/// マップIDやPrefab、バニラのShouldFlipSkeld()には触れない。
/// </summary>
[HarmonyPatch(
    typeof(MapSelectionGameSetting),
    nameof(MapSelectionGameSetting.GetValueString))]
public static class DleksMapNamePatch
{
    public static void Postfix(
        float value,
        ref string __result)
    {
        // 親設定がOFFなら、子設定がONでも変更しない。
        if (!GameSettingOptions.CustomAprilFools ||
            !GameSettingOptions.AprilFoolsEnableDleks)
        {
            return;
        }

        // Skeld（マップID 0）の表示だけを変更する。
        if (value != 0f)
            return;

        __result = "Dleks";
    }
}