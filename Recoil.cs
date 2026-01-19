using GTA;
using GTA.Math;
using GTA.Native;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace GTAExpansion
{
    internal class Recoil
    {
        private static bool Enabled = true;
        private static bool Debug = true;
        private static bool RailgunRagdolls = true;
        private static float RailgunPhysicalForce = 5f;
        private static float BaseRecoil = 1f;
        private static bool TiltedRecoil = true;
        private static float SilencedMult = 0.5f;
        private static float ShortGunsMult = 2f;
        private static float LongGunsMult = 0.5f;
        private static float AimedShotMult = 1f;
        private static float TwoHanded = 1f;
        private static float OneHanded = 2f;
        private static float GripModInstalled = 0.5f;
        private static float PistolAmmoRecoil = 1f;
        private static float SMGlAmmoRecoil = 1f;
        private static float LMGlAmmoRecoil = 2f;
        private static float SniperAmmoRecoil = 2f;
        private static float RiflelAmmoRecoil = 2f;
        private static float ShotgunAmmoRecoil = 2.5f;
        private static float GrenadeLauncherAmmoRecoil = 3f;
        private static float RPGAmmoRecoil = 4f;
        private static float MinigunAmmoRecoil = -1f;
        private static float RailgunAmmoRecoil = 4f;


        private static int GetWeaponAmmo(Ped p, Weapon w)
        {
            Ped ped = p;
            if (!CanWeUse((Entity)ped))
                ped = Game.Player.Character;
            return Function.Call<int>(Hash.GET_PED_AMMO_TYPE_FROM_WEAPON, (InputArgument)ped, (InputArgument)(int)w.Hash);
        }

        public static int RandomInt(int min, int max)
        {
            ++max;
            return Function.Call<int>(Hash.GET_RANDOM_INT_IN_RANGE, (InputArgument)min, (InputArgument)max);
        }

        public static bool WasCheatStringJustEntered(string cheat)
        {
            return Function.Call<bool>(Hash.HAS_PC_CHEAT_WITH_HASH_BEEN_ACTIVATED, (InputArgument)Game.GenerateHash(cheat));
        }

        private static void LoadSettings()
        {
            if (File.Exists("scripts\\\\GunRecoil.ini"))
            {
                ScriptSettings scriptSettings = ScriptSettings.Load("scripts\\GunRecoil.ini");
                RailgunRagdolls = scriptSettings.GetValue<bool>("SETTINGS", "RailgunRagdolls", true);
                RailgunRagdolls = scriptSettings.GetValue<bool>("SETTINGS", "RailgunRagdolls", true);
                TiltedRecoil = scriptSettings.GetValue<bool>("SETTINGS", "TiltedRecoil", true);
                RailgunPhysicalForce = scriptSettings.GetValue<float>("SETTINGS", "RailgunPhysicalForce", 5f);
                Debug = scriptSettings.GetValue<bool>("SETTINGS", "DebugInfo", false);
                BaseRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "BaseRecoil", 1f);
                SilencedMult = scriptSettings.GetValue<float>("MULTIPLIERS", "SilencedMult", 1f);
                ShortGunsMult = scriptSettings.GetValue<float>("MULTIPLIERS", "ShortGunsMult", 1f);
                LongGunsMult = scriptSettings.GetValue<float>("MULTIPLIERS", "LongGunsMult", 1f);
                AimedShotMult = scriptSettings.GetValue<float>("MULTIPLIERS", "AimedShotMult", 1f);
                TwoHanded = scriptSettings.GetValue<float>("MULTIPLIERS", "TwoHanded", 1f);
                OneHanded = scriptSettings.GetValue<float>("MULTIPLIERS", "OneHanded", 1f);
                GripModInstalled = scriptSettings.GetValue<float>("MULTIPLIERS", "GripModInstalled", 1f);
                PistolAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "PistolAmmoRecoil", 1f);
                SMGlAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "SMGlAmmoRecoil", 1f);
                LMGlAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "LMGlAmmoRecoil", 1f);
                SniperAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "SniperAmmoRecoil", 1f);
                RiflelAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "RiflelAmmoRecoil", 1f);
                ShotgunAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "ShotgunAmmoRecoil", 1f);
                GrenadeLauncherAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "GrenadeLauncherAmmoRecoil", 1f);
                RPGAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "RPGAmmoRecoil", 1f);
                MinigunAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "MinigunAmmoRecoil", 1f);
                RailgunAmmoRecoil = scriptSettings.GetValue<float>("MULTIPLIERS", "RailgunAmmoRecoil", 1f);
            }
        }

        private void WarnPlayer(string script_name, string title, string message)
        {
            Function.Call(Hash.BEGIN_TEXT_COMMAND_THEFEED_POST, (InputArgument)"STRING");
            Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, (InputArgument)message);
            Function.Call(Hash.END_TEXT_COMMAND_THEFEED_POST_MESSAGETEXT, (InputArgument)"CHAR_SOCIAL_CLUB", (InputArgument)"CHAR_SOCIAL_CLUB", (InputArgument)true, (InputArgument)0, (InputArgument)title, (InputArgument)("~b~" + script_name));
        }

        private static bool CanWeUse(Entity entity) => entity != (Entity)null && entity.Exists();

        public static void DrawLine(Vector3 from, Vector3 to)
        {
            Function.Call(Hash.DRAW_LINE, (InputArgument)from.X, (InputArgument)from.Y, (InputArgument)from.Z, (InputArgument)to.X, (InputArgument)to.Y, (InputArgument)to.Z, (InputArgument)(int)byte.MaxValue, (InputArgument)(int)byte.MaxValue, (InputArgument)0, (InputArgument)(int)byte.MaxValue);
        }
        private enum AmmoType
        {
            Shotgun = -1878508229, // 0x90083D3B
            RocketLauncher = -1726673363, // 0x99150E2D
            BZGas = -1686864220, // 0x9B747EA4
            Minigun = -1614428030, // 0x9FC5C882
            ProximityMine = -1356724057, // 0xAF2208A7
            FireworkLauncher = -1356599793, // 0xAF23EE0F
            PetrolCan = -899475295, // 0xCA6318A1
            SmokeGrenade = -435287898, // 0xE60E08A6
            Ball = -6986138, // 0xFF956666
            AssaultRifle = 218444191, // 0x0D05319F
            PipeBomb = 357983224, // 0x155663F8
            GrenadeLauncher = 1003267566, // 0x3BCCA5EE
            Grenade = 1003688881, // 0x3BD313B1
            Sniper = 1285032059, // 0x4C98087B
            FireExtinguisher = 1359393852, // 0x5106B43C
            StickyBomb = 1411692055, // 0x5424B617
            Molotov = 1446246869, // 0x5633F9D5
            RPG = 1742569970, // 0x67DD81F2
            LMG = 1788949567, // 0x6AA1343F
            Flare = 1808594799, // 0x6BCCF76F
            SMG = 1820140472, // 0x6C7D23B8
            Pistol = 1950175060, // 0x743D4F54
            Railgun = 2034517757, // 0x794446FD
        }

        public static float GetModelWidthX(Model model)
        {
            Vector3 min, max;
            model.GetDimensions(out min, out max);
            return max.X - min.X;
        }


        public static void main()
        {
            Player GP = Game.Player;
            Ped player = Game.Player.Character;
            LoadSettings();
            if (player.Weapons.Current.Hash == WeaponHash.Unarmed || GetWeaponAmmo(player, player.Weapons.Current) == 0)
                return;
            Weapon current = player.Weapons.Current;
            Prop currentWeaponObject = player.Weapons.CurrentWeaponObject;
            if (new List<Recoil.AmmoType>()
    {
      Recoil.AmmoType.Ball,
      Recoil.AmmoType.Flare,
      Recoil.AmmoType.BZGas,
      Recoil.AmmoType.Grenade,
      Recoil.AmmoType.ProximityMine,
      Recoil.AmmoType.Molotov,
      Recoil.AmmoType.PetrolCan,
      Recoil.AmmoType.SmokeGrenade,
      Recoil.AmmoType.StickyBomb
    }.Contains((Recoil.AmmoType)GetWeaponAmmo(player, current)))
                return;
            if (Debug)
            {
                DrawLine(player.Weapons.CurrentWeaponObject.Position, player.Weapons.CurrentWeaponObject.Position + player.Weapons.CurrentWeaponObject.UpVector * 0.2f);
                Utils.DisplayHelpTextThisFrame("Gun is ~b~" + System.Math.Round((double)Function.Call<float>(Hash.GET_ENTITY_UPRIGHT_VALUE, (InputArgument)player.Weapons.CurrentWeaponObject) * 100.0).ToString() + "%~w~ upright");
            }
            if (Recoil.WasCheatStringJustEntered("recoil reload"))
            {
                LoadSettings();
                GTA.UI.Screen.ShowSubtitle("~b~Settings reloaded.");
            }
            if (Recoil.WasCheatStringJustEntered("recoil toggle"))
                Enabled = !Enabled;
            if (Recoil.WasCheatStringJustEntered("recoil debug"))
            {
                Debug = !Debug;
                if (Debug)
                {
                    GTA.UI.Screen.ShowSubtitle("~b~Debug enabled.");
                    GTA.UI.Screen.ShowSubtitle("Don't fire automatic guns for too long, clutters the notification system.");
                }
            }
            if (!Enabled || !player.IsShooting)
                return;
            float num1 = BaseRecoil;
            string[] strArray = new string[5]
            {
      "Gun: ",
      player.Weapons.Current.Hash.ToString(),
      "(",
      null,
      null
            };
            Recoil.AmmoType weaponAmmo = (Recoil.AmmoType)GetWeaponAmmo(player, player.Weapons.Current);
            strArray[3] = weaponAmmo.ToString();
            strArray[4] = " ammo)";
            string str1 = string.Concat(strArray);
            weaponAmmo = (Recoil.AmmoType)GetWeaponAmmo(player, player.Weapons.Current);
            switch (weaponAmmo)
            {
                case Recoil.AmmoType.Shotgun:
                    num1 = ShotgunAmmoRecoil;
                    break;
                case Recoil.AmmoType.RocketLauncher:
                case Recoil.AmmoType.RPG:
                    num1 = RPGAmmoRecoil;
                    break;
                case Recoil.AmmoType.Minigun:
                    num1 = MinigunAmmoRecoil;
                    break;
                case Recoil.AmmoType.AssaultRifle:
                case Recoil.AmmoType.Sniper:
                    num1 = RiflelAmmoRecoil;
                    break;
                case Recoil.AmmoType.GrenadeLauncher:
                    num1 = GrenadeLauncherAmmoRecoil;
                    break;
                case Recoil.AmmoType.LMG:
                    num1 = LMGlAmmoRecoil;
                    break;
                case Recoil.AmmoType.SMG:
                    num1 = SMGlAmmoRecoil;
                    break;
                case Recoil.AmmoType.Pistol:
                    num1 = PistolAmmoRecoil;
                    break;
                case Recoil.AmmoType.Railgun:
                    num1 = RailgunAmmoRecoil;
                    break;
            }
            if ((double)num1 == 0.0)
                return;
            string str2 = str1 + "~n~Base Recoil: " + (object)num1;
            Vector3 vector3 = Function.Call<Vector3>(Hash.GET_PED_BONE_COORDS, (InputArgument)player, (InputArgument)60309);
            float num2;
            string str3;
            if ((double)System.Math.Abs(Function.Call<Vector3>(Hash.GET_OFFSET_FROM_ENTITY_GIVEN_WORLD_COORDS, (InputArgument)currentWeaponObject, (InputArgument)vector3.X, (InputArgument)vector3.Y, (InputArgument)vector3.Z).Y) < 0.40000000596046448)
            {
                num2 = num1 * TwoHanded;
                str3 = str2 + ("~n~~g~Two Handed~w~: x" + (object)TwoHanded);
            }
            else
            {
                num2 = num1 * OneHanded;
                str3 = str2 + "~n~~o~Single Handed~w~: x" + (object)OneHanded;
            }
            float x = GetModelWidthX(player.Weapons.CurrentWeaponObject.Model);
            string message1;
            if ((double)x > 0.5)
            {
                num2 *= LongGunsMult;
                message1 = str3 + "~n~~g~Long gun (" + (object)System.Math.Round((double)x, 1) + "cm)~w~: ~n~x" + (object)LongGunsMult + "=" + (object)num2;
            }
            else if ((double)x > 0.2)
            {
                message1 = str3 + "~n~Normal gun (" + (object)System.Math.Round((double)x, 1) + "cm)";
            }
            else
            {
                num2 *= ShortGunsMult;
                message1 = str3 + "~n~~o~Short gun (" + (object)System.Math.Round((double)x, 1) + "cm)~w~: ~n~x" + (object)ShortGunsMult + " = " + (object)num2;
            }
            if (Function.Call<bool>(Hash.IS_PED_CURRENT_WEAPON_SILENCED, (InputArgument)player))
            {
                num2 *= SilencedMult;
                message1 = message1 + "~n~~g~Silenced x" + (object)SilencedMult + "~w~=" + (object)num2;
            }
            Vector3 position = Function.Call<Vector3>(Hash.GET_PED_BONE_COORDS, (InputArgument)player, (InputArgument)31086, (InputArgument)0, (InputArgument)0, (InputArgument)0);
            if ((double)Function.Call<Vector3>(Hash.GET_OFFSET_FROM_ENTITY_GIVEN_WORLD_COORDS, (InputArgument)currentWeaponObject, (InputArgument)position.X, (InputArgument)position.Y, (InputArgument)position.Z).Y < 0.20000000298023224 && (double)currentWeaponObject.Position.DistanceTo(position) < 0.5)
            {
                num2 *= AimedShotMult;
                message1 = message1 + "~n~~g~Aimed~w~ x" + (object)AimedShotMult + "=" + (object)System.Math.Round((double)num2, 2);
            }
            if (Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON_COMPONENT, (InputArgument)(Entity)player, (InputArgument)(Enum)player.Weapons.Current, (InputArgument)(Enum)WeaponComponentHash.AtArAfGrip)|| Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON_COMPONENT, (InputArgument)(Entity)player, (InputArgument)(Enum)player.Weapons.Current, (InputArgument)(Enum)WeaponComponentHash.AtArAfGrip02))
            {
                num2 *= GripModInstalled;
                message1 = message1 + "~n~~g~Gripmod~w~,  x" + (object)GripModInstalled + "=" + (object)System.Math.Round((double)num2, 1);
            }
            Vector3 normalized = player.Weapons.CurrentWeaponObject.Rotation.Normalized;
            float num3 = Function.Call<float>(Hash.GET_ENTITY_UPRIGHT_VALUE, (InputArgument)player.Weapons.CurrentWeaponObject);
            float num4 = 1f - System.Math.Abs(num3);
            if ((double)player.Weapons.CurrentWeaponObject.Rotation.X > 0.0)
                num4 = -num4;
            float num5 = num2 * num4;
            if (TiltedRecoil)
                num2 *= num3;
            else
                num5 = 0.0f;
            float num6 = (float)System.Math.Round((double)num2, 1);
            float num7 = (float)System.Math.Round((double)num5, 1);
            if (Function.Call<int>(Hash.GET_FOLLOW_VEHICLE_CAM_VIEW_MODE) == 4 || Function.Call<int>(Hash.GET_FOLLOW_PED_CAM_VIEW_MODE) == 4)
            {
                Function.Call(Hash.SET_GAMEPLAY_CAM_RELATIVE_PITCH, (InputArgument)(Function.Call<float>(Hash.GET_GAMEPLAY_CAM_RELATIVE_PITCH) + num6), (InputArgument)num6);
                Function.Call(Hash.SET_GAMEPLAY_CAM_RELATIVE_HEADING, (InputArgument)(Function.Call<float>(Hash.GET_GAMEPLAY_CAM_RELATIVE_HEADING) + num7));
            }
            else if (!player.IsInVehicle())
            {
                if ((double)num6 > 0.0)
                    Function.Call(Hash.SET_GAMEPLAY_CAM_RELATIVE_PITCH, (InputArgument)(Function.Call<float>(Hash.GET_GAMEPLAY_CAM_RELATIVE_PITCH) + num6), (InputArgument)num6);
                else
                    Function.Call(Hash.SET_GAMEPLAY_CAM_RELATIVE_PITCH, (InputArgument)(Function.Call<float>(Hash.GET_GAMEPLAY_CAM_RELATIVE_PITCH) + num6), (InputArgument)System.Math.Abs(num6));
                Function.Call(Hash.SET_GAMEPLAY_CAM_RELATIVE_HEADING, (InputArgument)(Function.Call<float>(Hash.GET_GAMEPLAY_CAM_RELATIVE_HEADING) + num7));
            }
            if (Debug)
            {
                GTA.UI.Screen.ShowSubtitle(message1);
                string message2 = "Final Recoil: ~b~" + (object)System.Math.Round((double)num6 + (double)num7, 2) + "º";
                if (TiltedRecoil)
                    message2 = message2 + "~n~" + (object)(System.Math.Abs(System.Math.Round((double)num3, 1)) * 100.0) + " Up, " + (object)(System.Math.Abs(System.Math.Round((double)num4, 1)) * 100.0) + " Side";
                GTA.UI.Screen.ShowSubtitle(message2);
            }
            if (!RailgunRagdolls || GetWeaponAmmo(player, player.Weapons.Current) != 2034517757)
                return;
            Ped character = player;
            Function.Call(Hash.SET_PED_TO_RAGDOLL, (InputArgument)character, (InputArgument)2000, (InputArgument)2000, (InputArgument)3, (InputArgument)true, (InputArgument)true, (InputArgument)true);
            Function.Call(Hash.CREATE_NM_MESSAGE, (InputArgument)1151);
            Function.Call(Hash.GIVE_PED_NM_MESSAGE, (InputArgument)character, (InputArgument)true);
            character.ApplyForce(GameplayCamera.Direction * -RailgunPhysicalForce, Vector3.Zero, ForceType.MaxForceRot2);
            if (player.Health <= 5)
                return;
            player.ApplyDamage(2);
        }

    }
}
