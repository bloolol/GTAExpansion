using GTA;
using GTA.Math;
using GTA.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTAExpansion
{
    internal class PedInteraction
    {
        public static void shootDriver()
        {
            Ped player = Game.Player.Character;
            // Exit early if the player isn't trying to enter a vehicle
            if (!player.IsEnteringVehicle)
                return;

            Vehicle vehicleTryingToEnter = player.VehicleTryingToEnter;
            if (vehicleTryingToEnter == null)
                return;

            Ped driver = vehicleTryingToEnter.Driver;
            if (driver == null || driver == player)
                return;

            // Get the seat the player is trying to enter
            VehicleSeat seat = (VehicleSeat)Function.Call<int>(
                Hash.GET_SEAT_PED_IS_TRYING_TO_ENTER,
                player
            );

            Ped pedOnSeat = vehicleTryingToEnter.GetPedOnSeat(seat);
            if (pedOnSeat == null || !pedOnSeat.Exists() || pedOnSeat == player || !pedOnSeat.IsAlive)
                return;

            // Check if the player is armed and attacking
            if (player.Weapons.Current.Hash != WeaponHash.Unarmed &&
                Game.IsControlJustPressed(GTA.Control.Attack))
            {
                player.Accuracy = 100;

                Vector3 targetHead = Function.Call<Vector3>(
                    Hash.GET_PED_BONE_COORDS,
                    pedOnSeat,
                    Bone.IKHead
                );

                Function.Call(
                    Hash.SET_PED_SHOOTS_AT_COORD,
                    player,
                    targetHead.X,
                    targetHead.Y,
                    targetHead.Z,
                    true
                );

                Script.Wait(500);

                // Optional: re-enter vehicle if driver is dead
                // if (pedOnSeat.IsDead)
                // {
                //     Game.Player.Character.Task.ClearAllImmediately();
                //     Game.Player.Character.Task.EnterVehicle(vehicleTryingToEnter, VehicleSeat.Driver, 2000, 1f, EnterVehicleFlags.None);
                // }
            }
        }

        public static void shootFriendlies()
        {

            Function.Call(Hash.SET_CAN_ATTACK_FRIENDLY, (InputArgument)Game.Player.Character, (InputArgument)true, (InputArgument)true);
        }
        public static void GiveWeapon()
        {
            Ped Player = Game.Player.Character;
            bool IsControlPressed = !Game.IsControlPressed(GTA.Control.Sprint);

            if (IsControlPressed)
                return;


            if (Player.IsSittingInVehicle())
                return;
            if (Game.IsControlPressed(GTA.Control.MpTextChatTeam))
            {


                Ped closestPed = World.GetClosestPed(Player.Position + Player.ForwardVector * 2f, 1f);
                if ((Entity)closestPed != (Entity)null && !closestPed.IsSittingInVehicle() && closestPed.Exists() && closestPed.IsAlive && closestPed.IsHuman)
                {
                    if (Player.Weapons.Current.Hash != WeaponHash.Unarmed)
                    {
                        GTA.UI.Screen.ShowHelpTextThisFrame("Press ~INPUT_MP_TEXT_CHAT_TEAM~ to give your " + Player.Weapons.Current.Hash.ToString() + " to this NPC.", true);
                        if (Game.IsControlJustReleased(GTA.Control.MpTextChatTeam))
                        {
                            List<int> intList = new List<int>();
                            if (!Player.IsSittingInVehicle())
                            {

                                if ((Entity)closestPed != (Entity)null && !closestPed.IsSittingInVehicle() && closestPed.Exists() && closestPed.IsAlive && (Entity)closestPed != (Entity)Player && closestPed.IsHuman)
                                {
                                    WeaponHash hash1 = Player.Weapons.Current.Hash;
                                    WeaponHash hash2 = closestPed.Weapons.Current.Hash;
                                    if (hash1 != WeaponHash.Unarmed && Helpers.WEAPON_IS_FIREARM(Player.Weapons.Current.Hash))
                                    {
                                        foreach (int component in components)
                                        {
                                            if (Function.Call<bool>(Hash.HAS_WEAPON_GOT_WEAPON_COMPONENT, (InputArgument)Player.Weapons.CurrentWeaponObject, (InputArgument)component))
                                                intList.Add(component);
                                        }
                                        Player.Weapons.Remove(Player.Weapons.Current);
                                        closestPed.Weapons.Give(hash1, -1, true, true);
                                        foreach (int num in intList)
                                            Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)closestPed, (InputArgument)(int)closestPed.Weapons.Current.Hash, (InputArgument)num);
                                    }
                                    else if (hash2 != WeaponHash.Unarmed && Helpers.WEAPON_IS_FIREARM(closestPed.Weapons.Current.Hash))
                                    {
                                        foreach (int component in components)
                                        {
                                            if (Function.Call<bool>(Hash.HAS_WEAPON_GOT_WEAPON_COMPONENT, (InputArgument)(int)closestPed.Weapons.Current.Hash, (InputArgument)component))
                                                intList.Add(component);
                                        }
                                        closestPed.Weapons.Remove(closestPed.Weapons.Current);
                                        Player.Weapons.Give(hash2, 300, true, true);
                                        foreach (int num in intList)
                                            Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)Player, (InputArgument)(int)Player.Weapons.Current.Hash, (InputArgument)num);
                                    }
                                }
                            }
                            intList.Clear();
                        }
                    }
                    else if (closestPed.Weapons.Current.Hash != WeaponHash.Unarmed && Helpers.WEAPON_IS_FIREARM(closestPed.Weapons.Current.Hash))
                    {
                        GTA.UI.Screen.ShowHelpTextThisFrame("Press ~INPUT_MP_TEXT_CHAT_TEAM~ to get this NPC's " + closestPed.Weapons.Current.Hash.ToString() + ".", true);
                        if (Game.IsControlJustReleased(GTA.Control.MpTextChatTeam))
                        {
                            List<int> intList = new List<int>();
                            if (!Player.IsSittingInVehicle())
                            {

                                if ((Entity)closestPed != (Entity)null && !closestPed.IsSittingInVehicle() && closestPed.Exists() && closestPed.IsAlive && (Entity)closestPed != (Entity)Player && closestPed.IsHuman)
                                {
                                    WeaponHash hash1 = Player.Weapons.Current.Hash;
                                    WeaponHash hash2 = closestPed.Weapons.Current.Hash;
                                    if (hash1 != WeaponHash.Unarmed && Helpers.WEAPON_IS_FIREARM(Player.Weapons.Current.Hash))
                                    {
                                        foreach (int component in components)
                                        {
                                            if (Function.Call<bool>(Hash.HAS_WEAPON_GOT_WEAPON_COMPONENT, (InputArgument)Player.Weapons.CurrentWeaponObject, (InputArgument)component))
                                                intList.Add(component);
                                        }
                                        Player.Weapons.Remove(Player.Weapons.Current);
                                        closestPed.Weapons.Give(hash1, -1, true, true);
                                        foreach (int num in intList)
                                            Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)closestPed, (InputArgument)(int)closestPed.Weapons.Current.Hash, (InputArgument)num);
                                    }
                                    else if (hash2 != WeaponHash.Unarmed && Helpers.WEAPON_IS_FIREARM(closestPed.Weapons.Current.Hash))
                                    {
                                        foreach (int component in components)
                                        {
                                            if (Function.Call<bool>(Hash.HAS_WEAPON_GOT_WEAPON_COMPONENT, (InputArgument)(int)closestPed.Weapons.Current.Hash, (InputArgument)component))
                                                intList.Add(component);
                                        }
                                        closestPed.Weapons.Remove(closestPed.Weapons.Current);
                                        Player.Weapons.Give(hash2, 300, true, true);
                                        foreach (int num in intList)
                                            Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)Player, (InputArgument)(int)Player.Weapons.Current.Hash, (InputArgument)num);
                                    }
                                }
                            }
                            intList.Clear();

                        }

                    }
                }
            }
        }
        public static int[] components = new int[83]
    {
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_PISTOL_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_COMBATPISTOL_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_APPISTOL_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_MICROSMG_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_SMG_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_ASSAULTRIFLE_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_CARBINERIFLE_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_ADVANCEDRIFLE_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_MG_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_COMBATMG_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_PUMPSHOTGUN_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_SAWNOFFSHOTGUN_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_ASSAULTSHOTGUN_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_SNIPERRIFLE_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_HEAVYSNIPER_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_MINIGUN_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_RPG_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_GRENADELAUNCHER_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_PISTOL50_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_ASSAULTSMG_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_BULLPUPSHOTGUN_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_SNSPISTOL_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_HEAVYPISTOL_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_SPECIALCARBINE_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_BULLPUPRIFLE_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_VINTAGEPISTOL_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_FIREWORK_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_MUSKET_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_SCOPE_LARGE_FIXED_ZOOM"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_MARKSMANRIFLE_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_HEAVYSHOTGUN_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_GUSENBERG_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_RAILGUN_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_HOMINGLAUNCHER_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_COMBATPDW_CLIP_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_BASE"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_SCOPE_MACRO"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_SCOPE_MACRO_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_SCOPE_SMALL"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_SCOPE_SMALL_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_SCOPE_MEDIUM"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_SCOPE_LARGE"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_SCOPE_MAX"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_PI_SUPP"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_PI_SUPP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_AR_SUPP"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_SR_SUPP"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_RAILCOVER_01"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_AR_AFGRIP"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_PI_FLSH"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_AR_FLSH"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_AT_AR_SUPP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_PISTOL_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_COMBATPISTOL_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_APPISTOL_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_MICROSMG_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_SMG_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_ASSAULTRIFLE_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_CARBINERIFLE_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_ADVANCEDRIFLE_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_MG_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_COMBATPDW_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_COMBATMG_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_ASSAULTSHOTGUN_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_PISTOL50_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_ASSAULTSMG_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_SNSPISTOL_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_HEAVYPISTOL_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_SPECIALCARBINE_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_BULLPUPRIFLE_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_VINTAGEPISTOL_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_MARKSMANRIFLE_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_HEAVYSHOTGUN_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_GUSENBERG_CLIP_02"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_PIMP"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_BALLAS"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_DOLLAR"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_DIAMOND"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_HATE"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_LOVE"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_PLAYER"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_KING"),
    Function.Call<int>(Hash.GET_HASH_KEY, (InputArgument) "COMPONENT_KNUCKLE_VARMOD_VAGOS")
    };
    }
}
