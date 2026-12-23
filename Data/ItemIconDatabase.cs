using System;
using System.Collections.Generic;
using FlipwitchAP.Archipelago;
using UnityEngine.UI;

namespace FlipwitchAP.Data
{
    public class ItemIconDatabase
    {
        public static readonly Dictionary<string, string> CustomItemToRealItem = new(){
            {"Animal Coin", "CatCostume"},
            {"Bunny Coin", "BunnyCostume"}, 
            {"Monster Coin", "GoblinCostume"}, 
            {"Angel & Demon Coin", "NurseCostume"}, 
            {"Promotional Coin", "PriestCostume"}, 
            {"Woods Crystal Blockade Removal", "GoblinCrystal"},
            {"City Crystal Blockade Removal", "GoblinCrystal"},
            {"Loose Change", "GoblinModelLuggage"},
            {"Protective Barrier Upgrade", "PiercingEarrings"},
            {"Health Upgrade", "HeartGem"},
            {"Mana Upgrade", "StarGem"},
            {"Wand Upgrade", "GlassWand"},
            {"Healing Surge", "HeartGem"},
            {"Mana Surge", "StarGem"},
            {"Peachy Peach Recharge", "PeachyPeach"},
            {"Sexual Thoughts", "GlassWand"},
            {"Peachy Peach Upgrade", "PeachyPeach"},
            {"Peachy Peach Charge", "PeachyPeach"},
            {"Sexual Experience", "GlassWand"},
            {"Rose Ribbon", "RoseCutters"},
            {"Orb of Avoidance", "ArcaneCannon"},
            { "Sensei's Hut Teleport", "PortablePortal" },
            { "Witchy Woods Teleport", "PortablePortal" },
            { "Goblin Caves Teleport", "PortablePortal" },
            { "Spirit City Teleport", "PortablePortal" },
            { "Shady Alley Teleport", "PortablePortal" },
            { "Ghost Castle Entrance Teleport", "PortablePortal" },
            { "Ghost Castle Teleport", "PortablePortal" },
            { "Jigoku Teleport", "PortablePortal" },
            { "Club Demon Teleport", "PortablePortal" },
            { "Tengoku Teleport", "PortablePortal" },
            { "Angelic Hallway Teleport", "PortablePortal" },
            { "Fungal Forest Teleport", "PortablePortal" },
            { "Slime Citadel Teleport", "PortablePortal" },
            { "Slimy Depths Teleport", "PortablePortal" },
            { "Umi Umi Teleport", "PortablePortal" },
        };

        public static readonly Dictionary<string, string> BlocksAndLaddersTranslation = new()
        {

            {
                "Witchy Woods Honey Blocks", "Flipwitch Forbidden Sex Hex###Witchy Woods Honey Blocks###555###{}"
            }, // To utilize the patched method of using a custom popup, and the fact that a player in AP can't have a { in their name.
            { "Spirit City Honey Blocks", "Flipwitch Forbidden Sex Hex###Spirit City Honey Blocks###555###{}" },
            { "Ghost Castle Honey Blocks", "Flipwitch Forbidden Sex Hex###Ghost Castle Honey Blocks###555###{}" },
            { "Jigoku Honey Blocks", "Flipwitch Forbidden Sex Hex###Jigoku Honey Blocks###555###{}" },
            {
                "Fungal Forest Honey Blocks", "Flipwitch Forbidden Sex Hex###Fungal Forest Honey Blocks###555###{}"
            },
            { "Tengoku Honey Blocks", "Flipwitch Forbidden Sex Hex###Tengoku Honey Blocks###555###{}" },
            { "Umi Umi Honey Blocks", "Flipwitch Forbidden Sex Hex###Umi Umi Honey Blocks###555###{}" },
            { "Chaos Castle Honey Blocks", "Flipwitch Forbidden Sex Hex###Chaos Castle Honey Blocks###555###{}" },
            { "Witchy Woods Ladders", "Flipwitch Forbidden Sex Hex###Witchy Woods Ladders###555###{}" },
            { "Spirit City Ladders", "Flipwitch Forbidden Sex Hex###Spirit City Ladders###555###{}" },
            { "Ghost Castle Ladders", "Flipwitch Forbidden Sex Hex###Ghost Castle Ladders###555###{}" },
            { "Jigoku Ladders", "Flipwitch Forbidden Sex Hex###Jigoku Ladders###555###{}" },
            { "Fungal Forest Ladders", "Flipwitch Forbidden Sex Hex###Fungal Forest Ladders###555###{}" },
            { "Tengoku Ladders", "Flipwitch Forbidden Sex Hex###Tengoku Ladders###555###{}" },
            { "Umi Umi Ladders", "Flipwitch Forbidden Sex Hex###Umi Umi Ladders###555###{}" },
            { "Chaos Castle Ladders", "Flipwitch Forbidden Sex Hex###Chaos Castle Ladders###555###{}" },
        };

        private static readonly List<string> Rings = new()
        {
            "RingofSun", "RingofMoon"
        };

        private static readonly List<string> Masks = new()
        {
            
            "AlchemistCostume", "RedWizardCostume", "BlackWitchCostume", "BunnyCostume", "CatCostume", "FairyCostume", 
            "MaidCostume", "MikoCostume", "NunCostume", "NurseCostume", "PoliceCostume", "AnglerCostume",
            "FarmerCostume", "GoblinCostume", "PigCostume", "PostmanCostume", "RatCostume", "PriestCostume"
        };

        private static readonly List<string> Talismans = new()
        {
            "CursedTalisman", "FirstFrogTalisman", "SecondFrogTalisman"
        };

        private static readonly List<string> Letters = new()
        {
            "AngelLetter", "DemonLetter"
        };

        public static string GiveSpecialIconGivenItemname(string itemName)
        {
            var random = new Random(ArchipelagoClient.ServerData.Seed + DateTime.Now.Millisecond);
            if (itemName.Contains("Sword", StringComparison.OrdinalIgnoreCase) || itemName.Contains("Dagger") || itemName.Contains("Blade"))
            {
                return "SacrificialDagger";
            }
            else if (itemName.Contains("Scythe"))
            {
                return "HauntedScythe";
            }
            else if (itemName.Contains("Rose") || itemName.Contains("Scissors") || itemName.Contains("Cutter"))
            {
                return "RoseCutters";
            }
            else if (itemName.Contains("Triforce"))
            {
                return "ChaosKey1";
            }
            else if (itemName.Contains("Bunny Hood"))
            {
                return "BunnyCostume";
            }
            else if (itemName.Contains("Mask"))
            {
                return Masks[random.Next(0, Masks.Count - 1)];
            }
            else if (itemName.Contains("Talisman"))
            {
                return Talismans[random.Next(0, Talismans.Count - 1)];
            }
            else if (itemName.Contains("Letter"))
            {
                return Letters[random.Next(0, Letters.Count - 1)];
            }
            else if (itemName.Contains("Boss Key") || itemName.Contains("Big Key"))
            {
                return "DemonBossKey";
            }
            else if (itemName.Contains("Key", StringComparison.OrdinalIgnoreCase))
            {
                return "RundownHouseKey";
            }
            else if (itemName.Contains("Heart"))
            {
                return "HeartGem";
            }
            else if (itemName.Contains("Milk") || itemName.Contains("Romani"))
            {
                return "BelleMilkshake";
            }
            else if (itemName.Contains("Wine") || itemName.Contains("Elixir"))
            {
                return "Wine";
            }
            else if (itemName.Contains("Potion"))
            {
                return "SlimySentry";
            }
            else if (itemName.Contains("Bottle"))
            {
                return "DeliciousMilk";
            }
            else if (itemName.Contains("Ring"))
            {
                return Rings[random.Next(0, Rings.Count - 1)];
            }
            else if (itemName.Contains("Orb") || itemName.Contains("Pearl"))
            {
                return "FairyBubble";
            }
            else if (itemName.Contains("Deed") || itemName.Contains("Paper"))
            {
                return "FungalForestDeed";
            }
            else if (itemName.Contains("Mushroom"))
            {
                return "MagicalMushroom";
            }
            else if (itemName.Contains("Briefcase") || itemName.Contains("Luggage") || itemName.Contains("Bag"))
            {
                return "GoblinModelLuggage";
            }
            else if (itemName.Contains("Feather"))
            {
                return "HarpyFeather";
            }
            else if (itemName.Contains("Bomb"))
            {
                return "GoblinBomb";
            }
            else if (itemName.Contains("Scale"))
            {
                return "MermaidScale";
            }
            else if (itemName.Contains("Halo"))
            {
                return "LegendaryHalo";
            }
            else if (itemName.Contains("Card"))
            {
                return "GoblinBusinessCard";
            }
            else if (itemName.Contains("Picture"))
            {
                return "GoblinHeadshot";
            }
            else if (itemName.Contains("Gun"))
            {
                return "ArcaneCannon";
            }
            else if (itemName.Contains("Crystal"))
            {
                return "GoblinCrystal";
            }
            else if (itemName.Contains("Fruit") || itemName.Contains("Sapling"))
            {
                return "PeachyPeach";
            }
            else if (itemName.Contains("Vegetable") || itemName.Contains("Seed"))
            {
                return "HeavenlyDaikon";
            }
            else if (itemName.Contains("Slime") || itemName.Contains("Goo"))
            {
                return "SlimeTransform";
            }
            else if (itemName.Contains("Soul"))
            {
                return "GhostTransform";
            }
            else if (itemName.Contains("Hairpin"))
            {
                return "MagneticHairpin";
            }
            else if (itemName.Contains("Flame"))
            {
                return "DemonicCuff";
            }
            else if (itemName.Contains("Panties"))
            {
                return "FrillyPanties";
            }
            else if (itemName.Contains("Opal"))
            {
                return "MermaidScale";
            }
            else if (itemName.Contains("Wing"))
            {
                return "DemonDash";
            }
            else if (itemName.Contains("Butterfly"))
            {
                return "FlutterknifeGarter";
            }
            else if (itemName.Contains("Star"))
            {
                return "StarGem";
            }
            return "BewitchedBubble";
        }
    }
}