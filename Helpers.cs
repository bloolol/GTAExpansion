using GTA;
using GTA.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTAExpansion
{
    public static class Helpers
    {

        // public static ScriptSettings config = ScriptSettings.Load("scripts\\Okoniewitz\\NotUselessArmor.ini");
        public static int[] Armor = new int[10]
        {
      64729,
      10706,
      23553,
      24816,
      24817,
      24818,
      57597,
      0,
      11816,
      56604
        };
        public static int ArmorPlayer = 0;
        public static int[,] Modeles;

        public static int GetArmorType()
        {
            int armor = Game.Player.Character.Armor;
            if (armor > 80)
                return 5;
            if (armor > 60)
                return 4;
            if (armor > 40)
                return 3;
            return armor > 20 ? 2 : (armor > 0 ? 1 : 0);
        }

        public static int GetPlayerID()
        {
            Ped Player = Game.Player.Character;

            if (Player.Model.Hash == Helpers.GetHashKey("PLAYER_TWO"))
                return 2;
            Model model = Player.Model;
            if (model.Hash == Helpers.GetHashKey("PLAYER_ONE"))
                return 1;
            model = Player.Model;
            return model.Hash == Helpers.GetHashKey("PLAYER_ZERO") ? 0 : 3;
        }

        private static int GetHashKey(string value)
        {
            return Function.Call<int>(Hash.GET_HASH_KEY, new InputArgument[1]
            {
        (InputArgument) value
            });
        }



        public static int[,] CharacterClothes = new int[3, 3]
{
    {
      8,
      17,
      0
    },
    {
      8,
      6,
      14
    },
    {
      8,
      8,
      14
    }
};





        //Additional Functions

        private static readonly HashSet<int> TargetInteriorIDs = new HashSet<int>
{
    62978, 94978, 37122, 34818, 30722, 80386,
    115458, 35586, 29698, 59138, 48130
};

        public static bool IsPlayerInTargetInterior()
        {
            int currentInterior = GetPlayerInteriorID();
            return TargetInteriorIDs.Contains(currentInterior);
        }

        public static int GetPlayerInteriorID()
        {
            Ped player = Game.Player.Character;
            if (player == null || !player.Exists()) return -1;

            return Function.Call<int>(Hash.GET_INTERIOR_FROM_ENTITY, player);
        }

        public static bool PED_IS_POLICE_FORCE(Ped ped)
        {
            return GET_POLICE_PED_MODELS().Contains((long)ped.Model.Hash);
        }
        public static int GET_PLAYER_GROUP(Player player)
        {
            int PlayerGroup = Function.Call<int>(Hash.GET_PLAYER_GROUP, new InputArgument[1]
            {
      (InputArgument) Game.Player
            });
            return PlayerGroup;
        }
        public static bool IS_PED_IN_GROUP(Ped ped, int groupId)
        {
            return Function.Call<bool>(Hash.IS_PED_IN_GROUP, new InputArgument[2]
            {
      (InputArgument) (Entity) ped,
      (InputArgument) groupId
            });
        }
        public static List<long> GET_POLICE_PED_MODELS()
        {
            return new List<long>()
    {
      368603149L,
      1581098148L,
      2595446627L,
      4074414829L,
      1702441027L,
      4028996995L,
      1490458366L,
      1925237458L,
      2374966032L
    };
        }


        public static bool PED_IS_ARMED(Ped ped)
        {
            return ped.Weapons.Current.IsPresent && ped.Weapons.Current.Hash != WeaponHash.Unarmed;
        }

        public static bool WEAPON_IS_FIREARM(WeaponHash weaponHash)
        {
            return GET_FIREARM().Contains((long)weaponHash);
        }

        public static bool IS_PED_GROUP_MEMBER(Ped ped, int groupId)
        {
            return Function.Call<bool>(Hash.IS_PED_GROUP_MEMBER, new InputArgument[2]
            {
      (InputArgument) (Entity) ped,
      (InputArgument) groupId
            });
        }

        public static bool HAS_ENTITY_CLEAR_LOS_TO_ENTITY_IN_FRONT(Entity entity1, Entity entity2)
        {
            return Function.Call<bool>(Hash.HAS_ENTITY_CLEAR_LOS_TO_ENTITY_IN_FRONT, new InputArgument[2]
            {
      (InputArgument) entity1,
      (InputArgument) entity2
            });
        }





        public static List<long> GET_FIREARM()
        {
            return new List<long>()
        {

       100416529, // SniperRifle
125959754, // CompactLauncher
137902532, // VintagePistol
171789620, // CombatPDW
177293209, // HeavySniperMKII
205991906, // HeavySniper
317205821, // SweeperShotgun
324215364, // MicroSMG
419712736, // PipeWrench
453432689, // Pistol
487013001, // PumpShotgun
584646201, // APPistol
615608432, // Cocktail
736523883, // SMG
741814745, // StickyBomb
883325847, // JerryCan
911657153, // StunGun
940833800, // StoneHatchet
961495388, // AssaultRifleMKII
984333226, // HeavyShotgun
1119849093, // Minigun
1141786504, // GolfClub
1198256469, // RayCarbine
1198879012, // FlareGun
1305664598, // GrenadeLauncherSmoke
1317494643, // Hammer
1432025498, // PumpShotgunMKII
1593441988, // CombatPistol
1627465347, // Gusenberg
1649403952, // CompactRifle
1672152130, // HomingLauncher
1737195953, // NightStick
1785463520, // MarksManRifleMKII
1834241177, // Railgun
2017895192, // SawnOffShotgun
2024373456, // SmgMKII
2132975508, // BullpupRifle
2138347493, // Firework
2144741730, // CombatMG
2210333304, // CarbineRifle
2227010557, // CrowBar
2228681469, // BullupRifleMKII
2285322324, // SnsPistolMKII
2481070269, // Grenade
2484171525, // PoolCue
2508868239, // Bat
2526821735, // SpecialCarbineMKII
2548703416, // DoubleActionRevolver
2578377531, // Pistol50
2634544996, // MG
2640438543, // BullpupShotgun
2694266206, // BZ
2726580491, // GrenadeLauncher
2828843422, // Musket
2874559379, // ProximityMine
2937143193, // AdvancedRifle
2939590305, // RayPistol
2982836145, // RPG
3056410471, // WidowMaker
3125143736, // PipeBomb
3173288789, // MiniSMG
3218215474, // SNSPistol
3219281620, // PistolMKII
3220176749, // AssaultRifle
3231910285, // SpecialCarbine
0xC1B3C3D1, // Revolver
3342088282, // MarksmanRifle
3415619887, // HeavyRevolverMKII
3441901897, // BattleAxe
3523564046, // HeavyPistol
3675956304, // MachinePistol
3686625920, // CombatMGMKII
3696079510, // MarksmanPistol
3713923289, // Machete
3800352039, // AssaultShotgun
4019527611, // DoubleBarrelShotgun
4024951519, // AssaultSMG
4191993645, // Hatchet
4208062921, // CarbineRifleMKII
4256991824, // TearGas
0x2B5EF5EC, // CeramicPistol
0x917F6C8C, // NavyRevolver
0x14E5AFD5, // TacticalSmg
3520460075, // TacticalRifle
0x9D1F17E6, // MilitaryRifle
0x57A4368C, // PericoPistol
0x6589186A, // CandyCane
0x6E7DDDEC, // PrecisionRifle
0xC78D71B4, // HeavyRifle
0x72B66B11, // BattleRifle
0x14E5AFD5, // TacticalSMG (duplicate)

        };
        }



    }
}
