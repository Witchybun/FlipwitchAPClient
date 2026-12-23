using System.Collections.Generic;
using FlipwitchAP.Archipelago;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlipwitchAP;

public class BasicMovement
{
    private static readonly Dictionary<string, string> SceneToObjectTerm = new Dictionary<string, string>()
    {
        {"WitchyWoods_Final", "Woods"},
        {"Spirit_City_Final", "City"},
        {"GhostCastle_Main", "Ghost"},
        {"Jigoku_Main", "Jigoku"},
        {"FungalForest_Main", "Fungal"},
        {"Tengoku_Final", "Tengoku"},
        {"Umiumi_Main", "Umi"},
        {"ChaosCastle", "Chaos"}
    };
    
    
    // No roll unless ghost.
    [HarmonyPatch(typeof(PlayerMovement), "updateRollInput")]
    [HarmonyPrefix]
    private static bool UpdateRollInput_DontRollIfNoItem(PlayerMovement __instance, ref bool ___HasDemonDashed, ref float ___HealingTimer, ref float ___RollTimer, 
        ref bool ___IsAttacking, ref bool ___EnemyStruck, ref bool ___allowMovement, ref float ___rollCoolDown, ref bool ___IsRangeAttacking, 
        ref bool ___IsCrouching)
    {
        if (!ArchipelagoClient.ServerData.ShuffleRoll)
        {
            return true;
        }
        if (___HasDemonDashed || ___HealingTimer > 0f)
        {
            return false;
        }
        if (___RollTimer > 0f)
        {
            ___RollTimer -= Time.deltaTime;
        }
        if (NewInputManager.instance.Roll.pressedThisFrame && 
            (!___IsAttacking || (___IsAttacking && ___EnemyStruck)) && !__instance.IsRolling && !__instance.climbing && ___allowMovement && ___rollCoolDown <= 0f && 
            (!___IsRangeAttacking || !___IsCrouching) && !SwitchDatabase.instance.dialogueManager.dialogueOrCutsceneOrIngameCutsceneInProgress() && 
            __instance.controller.isGrounded())
        {
            var canRoll = SwitchDatabase.instance.getBool("APCanRoll");
            if (canRoll) __instance.GetType().GetMethod("_StartRoll", GenericMethods.Flags).Invoke(__instance, [true]);
        }
        if (__instance.IsRolling && ___RollTimer <= 0f)
        {
            __instance.GetType().GetMethod("endRoll", GenericMethods.Flags).Invoke(__instance, null);
        }

        return false;
    }

    [HarmonyPatch(typeof(PlayerController), "Move")]
    [HarmonyPostfix]
    private static void Move_ClaimUsedDoubleIfNoDouble(PlayerController __instance, float move, bool crouch, bool jump, 
        bool climbing, float moveY, bool isSlime, ref bool ___singleJump, ref bool ___doubleJump)
    {
        if (!ArchipelagoClient.ServerData.ShuffleDoubleJump)
        {
            return;
        }

        if (!SwitchDatabase.instance.getBool("APCanDouble"))
        {
            if (___singleJump)
            {
                ___doubleJump = true;
            }
            
        }
        
    }

    [HarmonyPatch(typeof(BouncyHoney), "OnTriggerEnter2D")]
    [HarmonyPrefix]
    private static bool OnTriggerEnter2D_BlockIfNoHoney(BouncyHoney __instance)
    {
        if (!ArchipelagoClient.ServerData.HoneyBlocks)
        {
            return true;
        }

        if (__instance.anim.gameObject.GetComponent<TrapSexFlipBlock>() is not null)
        {
            return true; // If the animation object has this component, its a gender block that can flip.
        }

        if (ArchipelagoClient.ServerData.StartingArea == ArchipelagoData.StartArea.Goblin &&
            SwitchDatabase.instance.currentLevel.gameObject.name == "49_CavesExit")
        {
            return true; // If this honey block doesn't work you're fucked.
        }

        if (ArchipelagoClient.ServerData.StartingArea == ArchipelagoData.StartArea.Tengoku &&
            SwitchDatabase.instance.currentLevel.gameObject.name == "2_FirstDrop")
        {
            return true; // Similar to above.
        }

        if (ArchipelagoClient.ServerData.StartingArea == ArchipelagoData.StartArea.UmiUmi)
        {
            if (SwitchDatabase.instance.currentLevel.gameObject.name == "10_WaterJunction")
            {
                return true;
            }

            if (SwitchDatabase.instance.currentLevel.gameObject.name == "8_CoralJump")
            {
                return true;
            }
        }
        var switchTerm = SceneToObjectTerm[Plugin.CurrentScene()];
        var switchName = $"AP{switchTerm}Bounce";
        return SwitchDatabase.instance.getBool(switchName);
    }

    [HarmonyPatch(typeof(Ladder), "OnTriggerEnter2D")]
    [HarmonyPrefix]
    private static bool OnTriggerEnter2D_DontClimbThatShit(Ladder __instance)
    {
        if (!ArchipelagoClient.ServerData.Ladders)
        {
            return true;
        }

        if (SwitchDatabase.instance.currentLevel is null)
        {
            return false; // Just be safe for now, it'll fix itself later.
        }
        if (ArchipelagoClient.ServerData.StartingArea == ArchipelagoData.StartArea.Tengoku &&
             SwitchDatabase.instance.currentLevel.gameObject.name == "2_FirstDrop")
        {
            return true; // Similar to above.
        }
        var switchTerm = SceneToObjectTerm[Plugin.CurrentScene()];
        var switchName = $"AP{switchTerm}Ladder";
        return SwitchDatabase.instance.getBool(switchName);
    }
}