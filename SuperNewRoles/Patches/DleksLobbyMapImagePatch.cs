using HarmonyLib;
using SuperNewRoles.CustomOptions.Categories;

namespace SuperNewRoles.Patches;

/// <summary>
/// Dleksが有効な場合、ロビー右側のマップ画像を左右反転する。
///
/// バニラのUpdateMapImage()が画像の反転状態を上書きするため、
/// GameStartManager.Update()の実行後に反転を適用する。
/// </summary>
[HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.Update))]
public static class DleksLobbyMapImagePatch
{
    public static void Postfix(GameStartManager __instance)
    {
        if (__instance == null || __instance.MapImage == null)
            return;

        // 親設定がOFFなら、子設定がONでも反転しない。
        if (!GameSettingOptions.CustomAprilFools ||
            !GameSettingOptions.AprilFoolsEnableDleks)
        {
            return;
        }

        // Skeldを選択している場合のみ、ロビー画像を反転する。
        if (GameManager.Instance == null ||
            GameManager.Instance.LogicOptions.MapId != 0)
        {
            return;
        }

        // ロビー右側のマップ画像を左右反転する。
        __instance.MapImage.flipX = true;
    }
}