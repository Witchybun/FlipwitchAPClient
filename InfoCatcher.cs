using HarmonyLib;
using UnityEngine;

namespace FlipwitchAP;

public class InfoCatcher
{
    [HarmonyPatch(typeof(DestructableObject), "spawnItem")]
    [HarmonyPostfix]
    private static void SpawnItem_WhatsIsThisAndWhere(DestructableObject __instance)
    {
        var position = SwitchDatabase.instance.currentLevel.name;
        var objectName = __instance.gameObject.name;
        Plugin.Logger.LogInfo($"Pot name: {objectName}, Level: {position}");
        
    }

    [HarmonyPatch(typeof(PlayerController), "Move")]
    [HarmonyPostfix]
    private static void Move_ClaimUsedDoubleIfNoDouble(PlayerController __instance, float move, bool crouch, bool jump,
        bool climbing, float moveY, bool isSlime, ref bool ___singleJump, ref bool ___doubleJump)
    {

        if (___singleJump)
        {
            ___doubleJump = true;
        }
    }
}