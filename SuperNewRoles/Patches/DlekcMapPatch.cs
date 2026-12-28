using HarmonyLib;
using SuperNewRoles.CustomOptions.Categories;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace SuperNewRoles.Patches;

/// <summary>
/// Dleksを有効にする場合、ホスト側のShipPrefabs[0]と[3]を入れ替える。
/// MapIdは0のままにし、バニラのゲーム開始処理にDleksのPrefabを読み込ませる。
/// </summary>
[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.StartGame))]
public static class DleksMapPatch
{
    private const int SkeldIndex = 0;
    private const int DleksIndex = 3;

    // 現在のAmongUsClientと、そのインスタンスが持つ元のPrefabを保持する。
    // static boolだけで管理すると、AmongUsClient再生成時に状態がずれるため、
    // 実際のPrefab参照も確認して状態を管理する。
    private static AmongUsClient? _cachedClient;
    private static AssetReference? _originalSkeld;
    private static AssetReference? _originalDleks;

    public static void Prefix(AmongUsClient __instance)
    {
        if (__instance == null || !__instance.AmHost)
            return;

        // 親設定がOFFなら、子設定がONのままでもDleksを有効にしない。
        bool enableDleks =
            GameSettingOptions.CustomAprilFools &&
            GameSettingOptions.AprilFoolsEnableDleks;

        try
        {
            ApplyPrefabOrder(__instance, enableDleks);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[SuperNewRoles] DleksMapPatch failed: {ex}");
        }
    }

    private static void ApplyPrefabOrder(AmongUsClient client, bool enableDleks)
    {
        var prefabs = client.ShipPrefabs;

        if (prefabs == null || prefabs.Count <= DleksIndex)
        {
            Debug.LogError(
                "[SuperNewRoles] DleksMapPatch: ShipPrefabs does not contain index 3.");
            return;
        }

        // 別のAmongUsClientになった場合は、そのインスタンスの現在の並びを
        // 新しい基準として保存する。
        if (_cachedClient != client)
        {
            _cachedClient = client;
            _originalSkeld = prefabs[SkeldIndex];
            _originalDleks = prefabs[DleksIndex];
        }

        if (_originalSkeld == null || _originalDleks == null)
        {
            Debug.LogError(
                "[SuperNewRoles] DleksMapPatch: original Skeld/Dleks prefab is null.");
            return;
        }

        if (enableDleks)
        {
            // すでに入れ替え済みなら何もしない。
            if (ReferenceEquals(prefabs[SkeldIndex], _originalDleks) &&
                ReferenceEquals(prefabs[DleksIndex], _originalSkeld))
                return;

            // 想定外の変更があった場合に、別のPrefabを上書きしない。
            if (!ReferenceEquals(prefabs[SkeldIndex], _originalSkeld) ||
                !ReferenceEquals(prefabs[DleksIndex], _originalDleks))
            {
                Debug.LogError(
                    "[SuperNewRoles] DleksMapPatch: ShipPrefabs changed unexpectedly; swap skipped.");
                return;
            }

            prefabs[SkeldIndex] = _originalDleks;
            prefabs[DleksIndex] = _originalSkeld;
        }
        else
        {
            // すでに通常順なら何もしない。
            if (ReferenceEquals(prefabs[SkeldIndex], _originalSkeld) &&
                ReferenceEquals(prefabs[DleksIndex], _originalDleks))
                return;

            // 自分が入れ替えた状態であることを確認してから元に戻す。
            if (!ReferenceEquals(prefabs[SkeldIndex], _originalDleks) ||
                !ReferenceEquals(prefabs[DleksIndex], _originalSkeld))
            {
                Debug.LogError(
                    "[SuperNewRoles] DleksMapPatch: ShipPrefabs changed unexpectedly; restore skipped.");
                return;
            }

            prefabs[SkeldIndex] = _originalSkeld;
            prefabs[DleksIndex] = _originalDleks;
        }
    }
}
