using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GTAExpansion.Common;

namespace GTAExpansion
{
    public class WeaponFunctions : Script
    {
        private static List<Entity> droppedWeapons = new List<Entity>();
        private Dictionary<Entity, WeaponProperties> weaponProperties = new Dictionary<Entity, WeaponProperties>();
        private Entity weaponToAttach = (Entity)null;
        private Entity weaponToAttach2 = (Entity)null;

        public static bool IsCarryingWeaponAsProp;
        private bool isCarryingWeaponAsProp = false;
        private WeaponProperties storedWeaponProps = (WeaponProperties)null;
        private Entity carriedWeaponEntity = (Entity)null;
        private bool isPickupInProgress = false;
        private int time = 0;
        private int BigWeapon;
        private int SmallWeapon;
        private static bool weapononvest = false;
        private static bool isanimplaying = false;
        public WeaponFunctions()
        {

            this.Tick += new EventHandler(this.OnTick);
            this.KeyDown += new KeyEventHandler(this.DropWeapon2);
            this.KeyDown += new KeyEventHandler(this.AttemptPickupWeapon5);
            this.KeyUp += new KeyEventHandler(this.AntiSpam);



            KeyDown += new KeyEventHandler(PlayerActions.TheBirdOnKeyDown);
            KeyUp += new KeyEventHandler(PlayerActions.TheBirdOnKeyUp);

            Aborted += new EventHandler(PlayerReactions.HearingDamageOnAbort);


            this.KeyDown += new KeyEventHandler(Peeking.onKeyDown);
            this.KeyUp += new KeyEventHandler(Peeking.onKeyUp);

            this.KeyUp += new KeyEventHandler(SelectiveFire.OnKeyUp);

        }


        private void OnTick(object sender, EventArgs e)
        {
            if (Game.IsPaused)
                return;

            weaponPickupTick2();



        }


        private void AntiSpam(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.E)
                isPickupInProgress = false;
        }
        public void RagDollWeaponDrop()
        {
            Ped Player = Game.Player.Character;
            if (Player.IsDead)
                Player = Game.Player.Character;
            if (!Player.IsRagdoll || Player.IsDead)
                return;
            RagdollDrop();
        }

        private void weaponPickupTick2()
        {
            RagDollWeaponDrop();
            HandleWeaponPickup();
            HandleAutoDrop();
            HandleCarryMode2();
        }
        private void HandleWeaponPickup()
        {
            if (weaponToAttach == null || weaponToAttach2 == null) return;

            if (weaponProperties.TryGetValue(weaponToAttach, out WeaponProperties props))
            {
                GiveWeaponToPlayer(props);
                droppedWeapons.Remove(weaponToAttach);
                weaponProperties.Remove(weaponToAttach);
                weaponToAttach.Delete();
                Game.Player.Character.Task.ClearAll();
            }
            else if (weaponToAttach2 != null)
            {
                // Function.Call(Hash.GIVE_WEAPON_TO_PED, (InputArgument)Game.Player.Handle, (InputArgument)weaponToAttach2.GetHashCode(), (InputArgument)10, (InputArgument)false, (InputArgument)true);
                //GiveWeaponToPlayer2((WeaponHash)weaponToAttach.GetHashCode());
                // droppedWeapons.Remove(weaponToAttach);
                //weaponProperties.Remove(weaponToAttach);
                //weaponToAttach.Delete();
                if (isanimplaying)
                    Game.Player.Character.Task.ClearAll();
                Notification.PostTicker("pickup", true);
                isanimplaying = false;

            }
            weaponToAttach2 = null;
            weaponToAttach = null;
        }
        private void HandleAutoDrop()
        {
            Ped Player = Game.Player.Character;
            int count = Common.AllWeaponsCount(Player);
            BigWeapon = GetBigWeaponCount2(Player);
            SmallWeapon = smallWeaponsCount2(Player);
            if (WeaponHolster.hasHolster)
            {

                if (Player.Armor == 0)
                {

                    if (WeaponFunctions.IsCarryingWeaponAsProp && SmallWeapon > 0)
                        Function.Call(Hash.SET_CAN_PED_SELECT_INVENTORY_WEAPON, Player, WeaponHolster.detectedpistol, false);
                    else if (!WeaponFunctions.IsCarryingWeaponAsProp)
                    {
                        if (BigWeapon == 0)
                        {
                            Function.Call(Hash.SET_CAN_PED_SELECT_INVENTORY_WEAPON, Player, WeaponHolster.detectedpistol, true);

                        }
                        else if (BigWeapon > 0)
                        {
                            Function.Call(Hash.SET_CAN_PED_SELECT_INVENTORY_WEAPON, Player, WeaponHolster.detectedpistol, false);
                        }
                    }

                }
                else

                {
                    if (WeaponFunctions.IsCarryingWeaponAsProp && !weapononvest && SmallWeapon > 0)
                        Function.Call(Hash.SET_CAN_PED_SELECT_INVENTORY_WEAPON, Player, WeaponHolster.detectedpistol, false);
                    else
                        Function.Call(Hash.SET_CAN_PED_SELECT_INVENTORY_WEAPON, Player, WeaponHolster.detectedpistol, true);


                }


                if (WeaponHolster.holster != null && WeaponHolster.holster.Exists() && WeaponHolster.holster.IsAttached())
                {


                    //if (BigWeapon > 1 && BigWeapon < 5)
                    //DropWeapon3();
                    //DropBigWeapon();
                    //    else if (BigWeapon >= 5)
                    //      {
                    //           Player.Weapons.RemoveAll(); // Remove all weapons if 5 or more
                    //     }
                    if (SmallWeapon > 1 && SmallWeapon < 5)
                        DropSmallWeapon();
                    else if (SmallWeapon >= 5)
                        Player.Weapons.RemoveAll();
                    //if (count > 2)          Testing 1 /16/ 2026
                    //    DropWeapon3();
                }
                else
                {

                    if (count > 1 && count < 5)
                    {
                        DropWeapon3(); // Auto-drop if more than one weapon
                    }
                    else if (count >= 5)
                    {
                        Player.Weapons.RemoveAll(); // Remove all weapons if 5 or more
                    }


                }
            }
            else
            {

                if (Player.Armor == 0)
                {
                    if (count > 1 && count < 5)
                    {




                        DropWeapon3(); // Auto-drop if more than one weapon
                    }
                    else if (count >= 5)
                    {
                        Player.Weapons.RemoveAll(); // Remove all weapons if 5 or more
                    }
                }
                else
                {
                    if (SmallWeapon > 1 && SmallWeapon < 5 && Player.Weapons.Current != WeaponHash.Unarmed)
                        DropSmallWeapon();

                }

            }
        }
        public void HandleCarryMode()
        {
            Ped ped = Game.Player.Character;

            if (!ped.IsAlive || ped.IsInVehicle())
            {
                ToggleCarryModeOff();
                return;
            }

            bool hasBigWeapon = GetBigWeaponCount2(ped) > 0;
            bool isUnarmed = !Function.Call<bool>(Hash.IS_PED_ARMED, ped, 7) || ped.Weapons.Current == WeaponHash.Unarmed;
            bool isEnteringVehicle = Function.Call<bool>(Hash.IS_PED_GETTING_INTO_A_VEHICLE, ped);

            if (hasBigWeapon)
            {
                bool ControlNotPressed = !Game.IsControlJustPressed(GTA.Control.Context);
                if (ControlNotPressed)
                    Script.Wait(50);

                if (isUnarmed && !isEnteringVehicle)
                    ToggleCarryModeOn();
                else
                    ToggleCarryModeOff();
            }
            else if (isCarryingWeaponAsProp)
            {
                ToggleCarryModeOff();
            }
        }


        public void HandleCarryMode2()
        {
            Ped ped = Game.Player.Character;

            if (!ped.IsAlive || ped.IsInVehicle())
            {
                ToggleCarryModeOff();
                return;
            }

            bool hasBigWeapon = GetBigWeaponCount2(ped) > 0;
            //bool has1Primary = GetBigWeaponCount2(ped) <= 1;
            bool has2Primaries = GetBigWeaponCount2(ped) > 1;
            bool isUnarmed = !Function.Call<bool>(Hash.IS_PED_ARMED, ped, 7) || ped.Weapons.Current == WeaponHash.Unarmed;
            bool isEnteringVehicle = Function.Call<bool>(Hash.IS_PED_GETTING_INTO_A_VEHICLE, ped);
            WeaponGroup current = ped.Weapons.Current.Group;
            if (WeaponHolster.hasHolster)
            {
                if (hasBigWeapon)
                {

                    bool ControlNotPressed = !Game.IsControlJustPressed(GTA.Control.Context);
                    if (ControlNotPressed)
                        Script.Wait(50);

                    if ((isUnarmed && !isEnteringVehicle) || (current == WeaponGroup.Pistol && !isEnteringVehicle))
                        if (!has2Primaries)
                            ToggleCarryModeOn2();
                        else
                            ToggleCarryModeOn4();

                    if (!isUnarmed && isEnteringVehicle)
                        ToggleCarryModeOff2();
                    if (isCarryingWeaponAsProp && (current != WeaponGroup.Unarmed || current != WeaponGroup.Pistol) && (current == WeaponGroup.AssaultRifle || current == WeaponGroup.Shotgun || current == WeaponGroup.MG || current == WeaponGroup.SMG || current == WeaponGroup.Sniper || current == WeaponGroup.Heavy))
                    {
                        if (!has2Primaries)
                            ToggleCarryModeOff2();
                        else
                            ToggleCarryModeOff4();
                    }
                }
                else if (isCarryingWeaponAsProp && (current != WeaponGroup.Unarmed || current != WeaponGroup.Pistol))
                {
                    ToggleCarryModeOff2();
                }


                if (ped.Armor == 0)
                {
                    if (isCarryingWeaponAsProp && weapononvest)
                    {
                        ToggleCarryModeOff2();
                        ToggleCarryModeOn2();

                    }


                }
                //   else if (ped.Armor > 0)
                // {
                //   if (isCarryingWeaponAsProp)
                // {
                //   ToggleCarryModeOff2();
                //   ToggleCarryModeOn2();

                //}
                //    }
            }
            else
            {
                if (ped.Armor == 0)
                {
                    if (hasBigWeapon)
                    {
                        bool ControlNotPressed = !Game.IsControlJustPressed(GTA.Control.Context);
                        if (ControlNotPressed)
                            Script.Wait(50);

                        if (isUnarmed && !isEnteringVehicle)
                            ToggleCarryModeOn();
                        else
                            ToggleCarryModeOff();
                    }
                    else if (isCarryingWeaponAsProp)
                    {
                        ToggleCarryModeOff();
                    }
                }
                else
                {

                    if (hasBigWeapon)
                    {

                        bool ControlNotPressed = !Game.IsControlJustPressed(GTA.Control.Context);
                        if (ControlNotPressed)
                            Script.Wait(50);

                        if ((isUnarmed && !isEnteringVehicle) || (current == WeaponGroup.Pistol && !isEnteringVehicle))
                            if (!has2Primaries)
                                ToggleCarryModeOn2();
                            else
                                ToggleCarryModeOn4();

                        if (!isUnarmed && isEnteringVehicle)
                            ToggleCarryModeOff2();
                        if (isCarryingWeaponAsProp && (current != WeaponGroup.Unarmed || current != WeaponGroup.Pistol) && (current == WeaponGroup.AssaultRifle || current == WeaponGroup.Shotgun || current == WeaponGroup.MG || current == WeaponGroup.SMG || current == WeaponGroup.Sniper || current == WeaponGroup.Heavy))
                        {
                            if (!has2Primaries)
                                ToggleCarryModeOff2();
                            else
                                ToggleCarryModeOff4();
                        }
                    }
                    else if (isCarryingWeaponAsProp && (current != WeaponGroup.Unarmed || current != WeaponGroup.Pistol))
                    {
                        ToggleCarryModeOff2();
                    }


                    if (ped.Armor == 0)
                    {
                        if (isCarryingWeaponAsProp && weapononvest)
                        {
                            ToggleCarryModeOff2();
                            ToggleCarryModeOn2();

                        }


                    }
                }
            }
        }

        private void ToggleCarryModeOn4()
        {
            // When player has two primaries, create the carried prop for the primary NOT currently equipped.
            Ped character = Game.Player.Character;
            bool IsPedGettingIntoVehicle = Function.Call<bool>(Hash.IS_PED_GETTING_INTO_A_VEHICLE, (InputArgument)character);
            bool PlayerIsInVehicle = character.IsInVehicle();
            if (IsPedGettingIntoVehicle || PlayerIsInVehicle)
                return;

            if (!this.isCarryingWeaponAsProp)
            {
                // Determine currently equipped primary (if any)
                Weapon currentWeapon = character.Weapons.Current;
                WeaponHash equippedHash = currentWeapon != null ? currentWeapon.Hash : WeaponHash.Unarmed;

                // Try to find another primary the ped owns that is not the currently equipped one
                WeaponHash otherPrimary = 0;
                foreach (BigWeapons bigWeapons in CachedBigWeaponHashes)
                {
                    WeaponHash candidate = (WeaponHash)bigWeapons.GetHashCode();
                    bool has = Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, new InputArgument[3]{
                        (InputArgument) character,
                        (InputArgument) candidate,
                        (InputArgument) false
                    });
                    if (has && candidate != equippedHash)
                    {
                        otherPrimary = candidate;
                        break;
                    }
                }

                // Fallback: if we didn't find a different primary, use the first primary the ped has (existing behavior)



                if (otherPrimary == WeaponHash.Unarmed)
                    return;

                // Get the Weapon instance for the chosen hash and build stored properties from it
                Weapon weaponForProp = character.Weapons[otherPrimary];
                if (weaponForProp == null || weaponForProp.Hash == WeaponHash.Unarmed)
                    return;

                // Use helper to collect tint/components/ammo consistently
                this.storedWeaponProps = GetWeaponProperties(weaponForProp);

                // Create carried weapon object and attach
                this.carriedWeaponEntity = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo, (InputArgument)character.Position.X, (InputArgument)character.Position.Y, (InputArgument)(character.Position.Z + 0.2f), (InputArgument)true, (InputArgument)0.0f, (InputArgument)0);
                if (this.carriedWeaponEntity == (Entity)null || !this.carriedWeaponEntity.Exists())
                {
                    Notification.PostTicker("Failed to create carried weapon prop.", true, false);
                }
                else
                {
                    Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)this.storedWeaponProps.TintIndex);
                    foreach (int component in this.storedWeaponProps.Components)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)component);
                    int num = Function.Call<int>(Hash.GET_PED_BONE_INDEX, (InputArgument)character.Handle, (InputArgument)18905);
                    if (character.Armor == 0 || character.Weapons.Current == WeaponHash.Unarmed)
                        Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)character.Handle, (InputArgument)num, (InputArgument)0.15f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)(-110f), (InputArgument)(-50f), (InputArgument)0.0f, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)2, (InputArgument)true);
                    else
                    {
                        int num2 = Function.Call<int>(Hash.GET_PED_BONE_INDEX, new InputArgument[2]
                    {
          (InputArgument) (Entity) character,
          (InputArgument) (Enum) Bone.SkelSpine3
                    });
                        Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, new InputArgument[15]
                            {
            (InputArgument) (InputArgument) this.carriedWeaponEntity,
            (InputArgument) (InputArgument) character.Handle,
            (InputArgument) num2,
            (InputArgument) 0.075f,
            (InputArgument)(0.235f),
            (InputArgument)(-0.02f),
            (InputArgument) 0.0f,
            (InputArgument) 165f,
            (InputArgument) 0.0f,
            (InputArgument) true,
            (InputArgument) true,
            (InputArgument) false,
            (InputArgument) true,
            (InputArgument) 2,
            (InputArgument) true
                            });
                    }
                    this.isCarryingWeaponAsProp = true;
                    IsCarryingWeaponAsProp = true;
                    if (character.IsAlive)
                        Notification.PostTicker("~r~Weapon~w~ is now in ~b~Carry Mode~w~ (back).", true, false);
                }
            }
        }

        private void ToggleCarryModeOn3()
        {
            Ped character = Game.Player.Character;
            bool IsPedGettingIntoVehicle = Function.Call<bool>(Hash.IS_PED_GETTING_INTO_A_VEHICLE, (InputArgument)character);
            bool PlayerIsInVehicle = character.IsInVehicle();
            if (IsPedGettingIntoVehicle || PlayerIsInVehicle)
                return;

            if (!this.isCarryingWeaponAsProp)
            {
                Weapon current3 = character.Weapons.Current;
                WeaponHash current = character.Weapons.Current;
                foreach (BigWeapons bigWeapons in CachedBigWeaponHashes)

                {
                    bool HasPedGotWeapon = Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, new InputArgument[3]{
            (InputArgument) character,
            (InputArgument) bigWeapons.GetHashCode(),
            (InputArgument) false
                });


                    if (HasPedGotWeapon)
                    {
                        current = (WeaponHash)bigWeapons.GetHashCode();
                        current3 = character.Weapons[current];
                        break;
                    }
                }

                if (current3 == null || current3 == WeaponHash.Unarmed)
                    return;


                this.storedWeaponProps = new WeaponProperties()
                {
                    Hash = current3.Hash,
                    Ammo = current3.Ammo,
                    TintIndex = Function.Call<int>(Hash.GET_PED_WEAPON_TINT_INDEX, (InputArgument)character.Handle, (InputArgument)(int)current3.Hash)
                };
                foreach (WeaponComponent component in current3.Components)
                {
                    if (component.Active)
                        this.storedWeaponProps.Components.Add(component.ComponentHash);
                }
                //character.Weapons.Remove(current.Hash);
                //character.Weapons.Select(WeaponHash.Unarmed);
                this.carriedWeaponEntity = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo, (InputArgument)character.Position.X, (InputArgument)character.Position.Y, (InputArgument)(character.Position.Z + 0.2f), (InputArgument)true, (InputArgument)0.0f, (InputArgument)0);
                if (this.carriedWeaponEntity == (Entity)null || !this.carriedWeaponEntity.Exists())
                {
                    Notification.PostTicker("Failed to create carried weapon prop.", true, false);
                }
                else
                {
                    Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)this.storedWeaponProps.TintIndex);
                    foreach (int component in this.storedWeaponProps.Components)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)component);
                    int num = Function.Call<int>(Hash.GET_PED_BONE_INDEX, (InputArgument)character.Handle, (InputArgument)18905);
                    if (character.Armor == 0)
                        Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)character.Handle, (InputArgument)num, (InputArgument)0.15f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)(-110f), (InputArgument)(-50f), (InputArgument)0.0f, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)2, (InputArgument)true);
                    else
                    {
                        int num2 = Function.Call<int>(Hash.GET_PED_BONE_INDEX, new InputArgument[2]
                    {
          (InputArgument) (Entity) character,
          (InputArgument) (Enum) Bone.SkelSpine3
                    });
                        Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, new InputArgument[15]
                            {
            (InputArgument) (InputArgument) this.carriedWeaponEntity,
            (InputArgument) (InputArgument) character.Handle,
            (InputArgument) num2,
            (InputArgument) 0.075f,
            (InputArgument)(0.235f),
            (InputArgument)(-0.02f),
            (InputArgument) 0.0f,
            (InputArgument) 165f,
            (InputArgument) 0.0f,
            (InputArgument) true,
            (InputArgument) true,
            (InputArgument) false,
            (InputArgument) true,
            (InputArgument) 2,
            (InputArgument) true
                            });
                    }
                    this.isCarryingWeaponAsProp = true;
                    IsCarryingWeaponAsProp = true;
                    if (character.IsAlive)
                        Notification.PostTicker("~r~Weapon~w~ is now in ~b~C~r~a~y~r~w~r~g~y~b~ M~g~o~y~d~b~e.", true, false);
                }
            }
        }
        private void ToggleCarryModeOn2()
        {
            Ped character = Game.Player.Character;
            bool IsPedGettingIntoVehicle = Function.Call<bool>(Hash.IS_PED_GETTING_INTO_A_VEHICLE, (InputArgument)character);
            bool PlayerIsInVehicle = character.IsInVehicle();
            if (IsPedGettingIntoVehicle || PlayerIsInVehicle)
                return;

            if (!this.isCarryingWeaponAsProp)
            {
                Weapon current3 = character.Weapons.Current;
                WeaponHash current = character.Weapons.Current;
                foreach (BigWeapons bigWeapons in CachedBigWeaponHashes)

                {
                    bool HasPedGotWeapon = Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, new InputArgument[3]{
            (InputArgument) character,
            (InputArgument) bigWeapons.GetHashCode(),
            (InputArgument) false
                });


                    if (HasPedGotWeapon)
                    {
                        current = (WeaponHash)bigWeapons.GetHashCode();
                        current3 = character.Weapons[current];
                        break;
                    }
                }

                if (current3 == null || current3 == WeaponHash.Unarmed)
                    return;


                this.storedWeaponProps = new WeaponProperties()
                {
                    Hash = current3.Hash,
                    Ammo = current3.Ammo,
                    TintIndex = Function.Call<int>(Hash.GET_PED_WEAPON_TINT_INDEX, (InputArgument)character.Handle, (InputArgument)(int)current3.Hash)
                };
                foreach (WeaponComponent component in current3.Components)
                {
                    if (component.Active)
                        this.storedWeaponProps.Components.Add(component.ComponentHash);
                }
                //character.Weapons.Remove(current.Hash);
                //character.Weapons.Select(WeaponHash.Unarmed);
                this.carriedWeaponEntity = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo, (InputArgument)character.Position.X, (InputArgument)character.Position.Y, (InputArgument)(character.Position.Z + 0.2f), (InputArgument)true, (InputArgument)0.0f, (InputArgument)0);
                if (this.carriedWeaponEntity == (Entity)null || !this.carriedWeaponEntity.Exists())
                {
                    Notification.PostTicker("Failed to create carried weapon prop.", true, false);
                }
                else
                {
                    Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)this.storedWeaponProps.TintIndex);
                    foreach (int component in this.storedWeaponProps.Components)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)component);
                    int num = Function.Call<int>(Hash.GET_PED_BONE_INDEX, (InputArgument)character.Handle, (InputArgument)18905);
                    if (character.Armor == 0)
                        Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)character.Handle, (InputArgument)num, (InputArgument)0.15f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)(-110f), (InputArgument)(-50f), (InputArgument)0.0f, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)2, (InputArgument)true);
                    else
                    {
                        int num2 = Function.Call<int>(Hash.GET_PED_BONE_INDEX, new InputArgument[2]
                    {
          (InputArgument) (Entity) character,
          (InputArgument) (Enum) Bone.SkelSpine3
                    });
                        Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, new InputArgument[15]
                            {
            (InputArgument) (InputArgument) this.carriedWeaponEntity,
            (InputArgument) (InputArgument) character.Handle,
            (InputArgument) num2,
            (InputArgument) 0.075f,
            (InputArgument)(0.235f),
            (InputArgument)(-0.02f),
            (InputArgument) 0.0f,
            (InputArgument) 165f,
            (InputArgument) 0.0f,
            (InputArgument) true,
            (InputArgument) true,
            (InputArgument) false,
            (InputArgument) true,
            (InputArgument) 2,
            (InputArgument) true
                            });
                        weapononvest = true;
                    }
                    this.isCarryingWeaponAsProp = true;
                    IsCarryingWeaponAsProp = true;
                    if (character.IsAlive)
                        Notification.PostTicker("~r~Weapon~w~ is now in ~b~C~r~a~y~r~w~r~g~y~b~ M~g~o~y~d~b~e.", true, false);
                }
            }
        }
        private void ToggleCarryModeOn()
        {
            Ped character = Game.Player.Character;
            bool IsPedGettingIntoVehicle = Function.Call<bool>(Hash.IS_PED_GETTING_INTO_A_VEHICLE, (InputArgument)character);
            bool PlayerIsInVehicle = character.IsInVehicle();
            if (IsPedGettingIntoVehicle || PlayerIsInVehicle)
                return;

            if (!this.isCarryingWeaponAsProp)
            {
                Weapon current3 = character.Weapons.Current;
                WeaponHash current = character.Weapons.Current;
                foreach (BigWeapons bigWeapons in CachedBigWeaponHashes)

                {
                    bool HasPedGotWeapon = Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, new InputArgument[3]{
            (InputArgument) character,
            (InputArgument) bigWeapons.GetHashCode(),
            (InputArgument) false
                });


                    if (HasPedGotWeapon)
                    {
                        current = (WeaponHash)bigWeapons.GetHashCode();
                        current3 = character.Weapons[current];
                        break;
                    }
                }

                if (current3 == null || current3 == WeaponHash.Unarmed)
                    return;


                this.storedWeaponProps = new WeaponProperties()
                {
                    Hash = current3.Hash,
                    Ammo = current3.Ammo,
                    TintIndex = Function.Call<int>(Hash.GET_PED_WEAPON_TINT_INDEX, (InputArgument)character.Handle, (InputArgument)(int)current3.Hash)
                };
                foreach (WeaponComponent component in current3.Components)
                {
                    if (component.Active)
                        this.storedWeaponProps.Components.Add(component.ComponentHash);
                }
                //character.Weapons.Remove(current.Hash);
                character.Weapons.Select(WeaponHash.Unarmed);
                this.carriedWeaponEntity = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo, (InputArgument)character.Position.X, (InputArgument)character.Position.Y, (InputArgument)(character.Position.Z + 0.2f), (InputArgument)true, (InputArgument)0.0f, (InputArgument)0);
                if (this.carriedWeaponEntity == (Entity)null || !this.carriedWeaponEntity.Exists())
                {
                    Notification.PostTicker("Failed to create carried weapon prop.", true, false);
                }
                else
                {
                    Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)this.storedWeaponProps.TintIndex);
                    foreach (int component in this.storedWeaponProps.Components)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)component);
                    int num = Function.Call<int>(Hash.GET_PED_BONE_INDEX, (InputArgument)character.Handle, (InputArgument)18905);
                    if (character.Armor == 0)
                        Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)character.Handle, (InputArgument)num, (InputArgument)0.15f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)(-110f), (InputArgument)(-50f), (InputArgument)0.0f, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)2, (InputArgument)true);
                    else
                    {
                        int num2 = Function.Call<int>(Hash.GET_PED_BONE_INDEX, new InputArgument[2]
                    {
          (InputArgument) (Entity) character,
          (InputArgument) (Enum) Bone.SkelSpine3
                    });
                        Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, new InputArgument[15]
                            {
            (InputArgument) (InputArgument) this.carriedWeaponEntity,
            (InputArgument) (InputArgument) character.Handle,
            (InputArgument) num2,
            (InputArgument) 0.075f,
            (InputArgument)(0.235f),
            (InputArgument)(-0.02f),
            (InputArgument) 0.0f,
            (InputArgument) 165f,
            (InputArgument) 0.0f,
            (InputArgument) true,
            (InputArgument) true,
            (InputArgument) false,
            (InputArgument) true,
            (InputArgument) 2,
            (InputArgument) true
                            });
                    }
                    this.isCarryingWeaponAsProp = true;
                    IsCarryingWeaponAsProp = true;
                    if (character.IsAlive)
                        Notification.PostTicker("~r~Weapon~w~ is now in ~b~C~r~a~y~r~w~r~g~y~b~ M~g~o~y~d~b~e.", true, false);
                }
            }
        }
        private void ToggleCarryModeOff()
        {
            Ped character = Game.Player.Character;
            if (this.isCarryingWeaponAsProp)
            {

                if (this.carriedWeaponEntity != (Entity)null && this.carriedWeaponEntity.Exists())
                {
                    Function.Call(Hash.DETACH_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)true, (InputArgument)true);
                    this.carriedWeaponEntity.Delete();
                }
                if (this.storedWeaponProps != null)
                {
                    /*
                    this.RequestWeaponAssetInternal(this.storedWeaponProps.Hash);
                    Function.Call(Hash.GIVE_WEAPON_TO_PED, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo, (InputArgument)false, (InputArgument)true);
                    Function.Call(Hash.SET_PED_WEAPON_TINT_INDEX, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.TintIndex);
                    foreach (WeaponComponentHash component in this.storedWeaponProps.Components)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)(int)component);
                    if (this.storedWeaponProps.Finish != 0)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Finish);
                    Function.Call(Hash.SET_PED_AMMO, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo);
                    */
                    //character.Weapons.Select(this.storedWeaponProps.Hash);
                }
                this.isCarryingWeaponAsProp = false;
                IsCarryingWeaponAsProp = false;
                if (character.IsAlive)
                    Notification.PostTicker("~r~Weapon~w~ re-equipped ~b~n~r~o~y~r~w~m~g~a~y~l~w~l~r~y~b~.", true, false);


            }
        }

        private void ToggleCarryModeOff2()
        {
            Ped character = Game.Player.Character;
            if (this.isCarryingWeaponAsProp && (character.Weapons.Current.Group != WeaponGroup.Pistol))
            {

                if (this.carriedWeaponEntity != (Entity)null && this.carriedWeaponEntity.Exists())
                {
                    if (character.Weapons.Current.Group != WeaponGroup.Pistol)
                        Function.Call(Hash.DETACH_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)true, (InputArgument)true);
                    this.carriedWeaponEntity.Delete();
                }
                if (this.storedWeaponProps != null)
                {
                    /*
                    this.RequestWeaponAssetInternal(this.storedWeaponProps.Hash);
                    Function.Call(Hash.GIVE_WEAPON_TO_PED, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo, (InputArgument)false, (InputArgument)true);
                    Function.Call(Hash.SET_PED_WEAPON_TINT_INDEX, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.TintIndex);
                    foreach (WeaponComponentHash component in this.storedWeaponProps.Components)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)(int)component);
                    if (this.storedWeaponProps.Finish != 0)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Finish);
                    Function.Call(Hash.SET_PED_AMMO, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo);
                    */
                    //character.Weapons.Select(this.storedWeaponProps.Hash);
                }
                this.isCarryingWeaponAsProp = false;
                IsCarryingWeaponAsProp = false;
                if (weapononvest)
                    weapononvest = false;
                if (character.IsAlive)
                    Notification.PostTicker("~r~Weapon~w~ re-equipped ~b~n~r~o~y~r~w~m~g~a~y~l~w~l~r~y~b~.", true, false);


            }



        }
        private void ToggleCarryModeOff3()
        {
            Ped character = Game.Player.Character;
            if (this.isCarryingWeaponAsProp && (character.Weapons.Current.Group != WeaponGroup.Pistol))
            {

                if (this.carriedWeaponEntity != (Entity)null && this.carriedWeaponEntity.Exists() && this.carriedWeaponEntity != character.Weapons.CurrentWeaponObject)
                {
                    if (character.Weapons.Current.Group != WeaponGroup.Pistol)
                        Function.Call(Hash.DETACH_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)true, (InputArgument)true);
                    this.carriedWeaponEntity.Delete();
                }
                if (this.storedWeaponProps != null)
                {
                    /*
                    this.RequestWeaponAssetInternal(this.storedWeaponProps.Hash);
                    Function.Call(Hash.GIVE_WEAPON_TO_PED, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo, (InputArgument)false, (InputArgument)true);
                    Function.Call(Hash.SET_PED_WEAPON_TINT_INDEX, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.TintIndex);
                    foreach (WeaponComponentHash component in this.storedWeaponProps.Components)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)(int)component);
                    if (this.storedWeaponProps.Finish != 0)
                        Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Finish);
                    Function.Call(Hash.SET_PED_AMMO, (InputArgument)character.Handle, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo);
                    */
                    //character.Weapons.Select(this.storedWeaponProps.Hash);
                }
                this.isCarryingWeaponAsProp = false;
                IsCarryingWeaponAsProp = false;
                if (character.IsAlive)
                    Notification.PostTicker("~r~Weapon~w~ re-equipped ~b~n~r~o~y~r~w~m~g~a~y~l~w~l~r~y~b~.", true, false);


            }



        }



        private void ToggleCarryModeOff4()
        {
            // This method handles swapping the back-carried primary when the player switches between two primaries.
            Ped character = Game.Player.Character;
            // Only proceed if we're currently carrying a prop and the player has a primary equipped
            if (!this.isCarryingWeaponAsProp)
                return;

            Weapon current = character.Weapons.Current;
            WeaponHash equippedHash = current != null ? current.Hash : WeaponHash.Unarmed;
            WeaponGroup currentGroup = current != null ? current.Group : WeaponGroup.Unarmed;

            // If the equipped weapon is not a primary group, fall back to remove prop (same as ToggleCarryModeOff2)
            bool equippedIsPrimaryGroup = (currentGroup == WeaponGroup.AssaultRifle || currentGroup == WeaponGroup.Shotgun || currentGroup == WeaponGroup.MG || currentGroup == WeaponGroup.SMG || currentGroup == WeaponGroup.Sniper || currentGroup == WeaponGroup.Heavy);
            if (!equippedIsPrimaryGroup)
            {
                if (this.carriedWeaponEntity != (Entity)null && this.carriedWeaponEntity.Exists())
                {
                    Function.Call(Hash.DETACH_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)true, (InputArgument)true);
                    this.carriedWeaponEntity.Delete();
                }
                this.storedWeaponProps = null;
                this.isCarryingWeaponAsProp = false;
                IsCarryingWeaponAsProp = false;
                if (character.IsAlive)
                    Notification.PostTicker("~r~Weapon~w~ re-equipped.", true, false);
                return;
            }

            // Find the "other" primary the ped owns (the one not currently equipped)
            WeaponHash otherPrimary = WeaponHash.Unarmed;
            foreach (BigWeapons bigWeapons in CachedBigWeaponHashes)
            {
                WeaponHash candidate = (WeaponHash)bigWeapons.GetHashCode();
                bool has = Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, new InputArgument[3]{
                    (InputArgument) character,
                    (InputArgument) candidate,
                    (InputArgument) false
                });
                if (has && candidate != equippedHash)
                {
                    otherPrimary = candidate;
                    break;
                }
            }

            if (otherPrimary == WeaponHash.Unarmed)
            {
                // No other primary found: remove current carried prop
                if (this.carriedWeaponEntity != (Entity)null && this.carriedWeaponEntity.Exists())
                {
                    Function.Call(Hash.DETACH_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)true, (InputArgument)true);
                    this.carriedWeaponEntity.Delete();
                }
                this.storedWeaponProps = null;
                this.isCarryingWeaponAsProp = false;
                IsCarryingWeaponAsProp = false;
                if (character.IsAlive)
                    Notification.PostTicker("~r~Weapon~w~ re-equipped.", true, false);
                return;
            }

            // If the currently stored carried prop already represents the "other" primary, do nothing
            if (this.storedWeaponProps != null && this.storedWeaponProps.Hash == otherPrimary)
                return;

            // Otherwise, delete existing carried prop (if any) and create a new carried prop for the other primary
            if (this.carriedWeaponEntity != (Entity)null && this.carriedWeaponEntity.Exists())
            {
                Function.Call(Hash.DETACH_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)true, (InputArgument)true);
                this.carriedWeaponEntity.Delete();
            }

            // Build properties for the other primary and attach it to the ped
            Weapon otherWeapon = character.Weapons[otherPrimary];
            if (otherWeapon == null || otherWeapon.Hash == WeaponHash.Unarmed)
            {
                // Shouldn't happen because HAS_PED_GOT_WEAPON returned true, but be safe:
                this.storedWeaponProps = null;
                this.isCarryingWeaponAsProp = false;
                IsCarryingWeaponAsProp = false;
                return;
            }

            this.storedWeaponProps = GetWeaponProperties(otherWeapon);

            this.carriedWeaponEntity = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)this.storedWeaponProps.Hash, (InputArgument)this.storedWeaponProps.Ammo, (InputArgument)character.Position.X, (InputArgument)character.Position.Y, (InputArgument)(character.Position.Z + 0.2f), (InputArgument)true, (InputArgument)0.0f, (InputArgument)0);
            if (this.carriedWeaponEntity == (Entity)null || !this.carriedWeaponEntity.Exists())
            {
                Notification.PostTicker("Failed to create carried weapon prop.", true, false);
                this.storedWeaponProps = null;
                this.isCarryingWeaponAsProp = false;
                IsCarryingWeaponAsProp = false;
            }
            else
            {
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)this.storedWeaponProps.TintIndex);
                foreach (int component in this.storedWeaponProps.Components)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)component);
                int num = Function.Call<int>(Hash.GET_PED_BONE_INDEX, (InputArgument)character.Handle, (InputArgument)18905);
                if (character.Armor == 0)
                    Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, (InputArgument)this.carriedWeaponEntity.Handle, (InputArgument)character.Handle, (InputArgument)num, (InputArgument)0.15f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)(-110f), (InputArgument)(-50f), (InputArgument)0.0f, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)false, (InputArgument)2, (InputArgument)true);
                else
                {
                    int num2 = Function.Call<int>(Hash.GET_PED_BONE_INDEX, new InputArgument[2]
                {
          (InputArgument) (Entity) character,
          (InputArgument) (Enum) Bone.SkelSpine3
                });
                    Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, new InputArgument[15]
                        {
            (InputArgument) (InputArgument) this.carriedWeaponEntity,
            (InputArgument) (InputArgument) character.Handle,
            (InputArgument) num2,
            (InputArgument) 0.075f,
            (InputArgument)(0.235f),
            (InputArgument)(-0.02f),
            (InputArgument) 0.0f,
            (InputArgument) 165f,
            (InputArgument) 0.0f,
            (InputArgument) true,
            (InputArgument) true,
            (InputArgument) false,
            (InputArgument) true,
            (InputArgument) 2,
            (InputArgument) true
                        });
                }
                this.isCarryingWeaponAsProp = true;
                IsCarryingWeaponAsProp = true;
                if (character.IsAlive)
                    Notification.PostTicker("~r~Weapon ~b~s~r~w~y~a~w~p~g~p~y~e~w~d", true, false);
            }
        }


        public void RagdollDrop()
        {

            Ped character = Game.Player.Character;
            Weapon current = character.Weapons.Current;
            if (current == null || current.Hash == WeaponHash.Unarmed)
                return;
            WeaponProperties weaponProperties = GetWeaponProperties(current);
            Entity entity = Function.Call<Entity>(Hash.GET_CURRENT_PED_WEAPON_ENTITY_INDEX, (InputArgument)(Entity)character, (InputArgument)(int)current.Hash);
            if (entity != (Entity)null && entity.Exists())
            {
                Vector3 position = entity.Position;
                Vector3 rotation = entity.Rotation;
                RequestWeaponAsset(weaponProperties.Hash);
                Entity key = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)weaponProperties.Hash, (InputArgument)1, (InputArgument)position.X, (InputArgument)position.Y, (InputArgument)position.Z, (InputArgument)true, (InputArgument)1f, (InputArgument)0);
                if (key == (Entity)null || !key.Exists())
                    return;
                Function.Call(Hash.SET_ENTITY_ROTATION, (InputArgument)key.Handle, (InputArgument)rotation.X, (InputArgument)rotation.Y, (InputArgument)rotation.Z, (InputArgument)2, (InputArgument)true);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                foreach (WeaponComponentHash component in weaponProperties.Components)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)(int)component);
                if (weaponProperties.Finish != 0)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)weaponProperties.Finish);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                Function.Call(Hash.SET_ENTITY_DYNAMIC, (InputArgument)key.Handle, (InputArgument)true);
                Vector3 forwardVector = character.ForwardVector;
                Vector3 vector3 = new Vector3(forwardVector.X * 0f, forwardVector.Y * 2f, 0f);
                Function.Call(Hash.APPLY_FORCE_TO_ENTITY, (InputArgument)key.Handle, (InputArgument)1, (InputArgument)vector3.X, (InputArgument)vector3.Y, (InputArgument)vector3.Z, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0, (InputArgument)false, (InputArgument)true, (InputArgument)true, (InputArgument)false, (InputArgument)true);
                Function.Call(Hash.SET_ENTITY_HAS_GRAVITY, (InputArgument)key.Handle, (InputArgument)true);
                droppedWeapons.Add(key);
                this.weaponProperties[key] = weaponProperties;
            }

            //character.Weapons.Select(WeaponHash.Unarmed);
            character.Task.ClearAll();
            character.Weapons.Remove(current);
        }

        private void AttemptPickupWeapon5(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.E || isPickupInProgress || (e.KeyCode == Keys.E && isPickupInProgress))
                return;
            Ped Player = Game.Player.Character;

                if (!Player.IsOnFoot || Game.IsControlPressed(GTA.Control.Sprint) ||
                (AllWeaponsCount(Player) > 0 && Player.Weapons.Current == WeaponHash.Unarmed && !WeaponHolster.hasHolster && Player.Armor == 0))
                    return;
                isPickupInProgress = true;
                Entity closestDroppedWeapon = this.GetClosestDroppedWeapon(Player.Position, 3f);
                Entity closestDroppedWeapon2 = this.GetClosestWeaponPickup2(Player.Position, 3f);
            if (closestDroppedWeapon2 != null && closestDroppedWeapon == null)
            {
                
                //closestDroppedWeapon = closestDroppedWeapon2;
                //droppedWeapons.Add(closestDroppedWeapon);
                
                //WeaponHash temp = (WeaponHash)closestDroppedWeapon.GetHashCode();
                //Weapon temp2;
                //    int rawHash = Function.Call<int>(Hash.GET_WEAPON_TYPE_FROM_PICKUP_TYPE, closestDroppedWeapon.Handle);
              //  WeaponHash weaponHash = (WeaponHash)rawHash;

               // weaponProperties[closestDroppedWeapon] = new WeaponProperties();
                //this.weaponProperties[closestDroppedWeapon] = closestDroppedWeapon;
            }
       

            if ((closestDroppedWeapon == null || !this.weaponProperties.ContainsKey(closestDroppedWeapon))) //&& closestDroppedWeapon2 == null)
                {
                    GTA.UI.Screen.ShowSubtitle("No weapon or NPC nearby to pick up.", 2000);
                }

            else
            {
             //   if (closestDroppedWeapon2 != null && closestDroppedWeapon == null)
              //  {
             //       closestDroppedWeapon = closestDroppedWeapon2;
                    
           //     }
              //  else
          //          droppedWeapons.Add(closestDroppedWeapon); //testing this statement

                if (WeaponHolster.hasHolster)
                {

                    //    if (WeaponHolster.holster.IsAttached())
                    //    {
                    //if (AllWeaponsCount(Player) > 2)
                    //if (AllWeaponsCount(Player) >= 2)
                    //    this.DropWeapon3();


                    if (Player.Weapons.Current != null && (Player.Weapons.Current.Group == WeaponGroup.AssaultRifle || Player.Weapons.Current.Group == WeaponGroup.SMG || Player.Weapons.Current.Group == WeaponGroup.Shotgun || Player.Weapons.Current.Group == WeaponGroup.Sniper || Player.Weapons.Current.Group == WeaponGroup.Heavy))
                    //DropWeapon3();
                    {
                        if (Player.Armor == 0)
                        {
                            if (GetBigWeaponCount2(Player) >= 1 || smallWeaponsCount2(Player) >= 1)
                                DropBigWeapon2();
                        }
                        else
                        {
                            if (GetBigWeaponCount2(Player) >= 1 || smallWeaponsCount2(Player) > 1)
                                DropBigWeapon2();

                        }
                    }
                    else
                        if ((Player.Weapons.Current != null && (Player.Weapons.Current.Group == WeaponGroup.Pistol)))
                    {
                        if (Player.Armor == 0)
                        {
                            if (GetBigWeaponCount2(Player) >= 1)
                            {
                                DropSmallWeapon();
                                //  secondPrimary = true;
                            }
                            else if (smallWeaponsCount2(Player) >= 1)
                            {
                                DropSmallWeapon();
                            }
                        }
                        else
                        {
                            if (GetBigWeaponCount2(Player) >= 1)
                            {
                                DropSmallWeapon();
                                //  secondPrimary = true;
                            }
                            else if (smallWeaponsCount2(Player) >= 1)
                            {
                                DropSmallWeapon();
                            }
                        }

                    }
                    else if (SmallWeapon > 1 && SmallWeapon < 5)
                        DropSmallWeapon();


                    //    }
                    // else 
                    // {
                    else
                  if (Player.Weapons.Current != null || AllWeaponsCount(Player) >= 2)
                        //if (AllWeaponsCount(Player) >= 2)
                        this.DropWeapon3();
                    //  }

                }
                else
                {
                    if (Player.Weapons.Current != null || AllWeaponsCount(Player) >= 2)
                        //if (AllWeaponsCount(Player) >= 2)
                       
                        this.DropWeapon3();
                }
                //   if (Player.Weapons.Current != null || AllWeaponsCount(Player) >= 2)
                //if (AllWeaponsCount(Player) >= 2)
                // this.DropWeapon3();


                this.weaponToAttach = closestDroppedWeapon;



                float num1 = this.weaponToAttach.Position.Z - Function.Call<Vector3>(
                    Hash.GET_PED_BONE_COORDS, Player, 24816, 0.0f, 0.0f, 0.0f).Z;

                float num2 = 0.5f;
                float num3 = 0.3353f;

                if (num1 < -num2)
                    this.PlayPickupAnimation(Player);
                else if (num1 > num3)
                    this.PlayHighPickupAnimation(Player);
                else
                    this.PlayMidPickupAnimation(Player);


            }


            if (closestDroppedWeapon2 != null && closestDroppedWeapon == null) //&& GTA.UI.Hud.IsComponentActive(HudComponent.HelpText))
            {

                
                //Function.Call(Hash.GIVE_WEAPON_TO_PED, (InputArgument)Player, (InputArgument)(WeaponHash)closestDroppedWeapon2.GetHashCode(), (InputArgument)5, (InputArgument)false, (InputArgument)false);

                //weaponToAttach = closestDroppedWeapon2;
                //droppedWeapons.Add(closestDroppedWeapon2);
                //this.weaponProperties[closestDroppedWeapon2] = GetWeaponPropertiesFromPickup(closestDroppedWeapon2);

                if (Player.Weapons.Current != null && (Player.Weapons.Current.Group == WeaponGroup.AssaultRifle || Player.Weapons.Current.Group == WeaponGroup.SMG || Player.Weapons.Current.Group == WeaponGroup.Shotgun || Player.Weapons.Current.Group == WeaponGroup.Sniper || Player.Weapons.Current.Group == WeaponGroup.Heavy))
                //DropWeapon3();
                {
                    if (Player.Armor == 0)
                    {
                        if (GetBigWeaponCount2(Player) >= 1 || smallWeaponsCount2(Player) >= 1)
                            DropBigWeapon2();
                    }
                    else
                    {
                        if (GetBigWeaponCount2(Player) >= 1 || smallWeaponsCount2(Player) > 1)
                            DropBigWeapon2();

                    }
                }
                else
                    if ((Player.Weapons.Current != null && (Player.Weapons.Current.Group == WeaponGroup.Pistol)))
                {
                    if (Player.Armor == 0)
                    {
                        if (GetBigWeaponCount2(Player) >= 1)
                        {
                            DropSmallWeapon();
                            //  secondPrimary = true;
                        }
                        else if (smallWeaponsCount2(Player) >= 1)
                        {
                            DropSmallWeapon();
                        }
                    }
                    else
                    {
                        if (GetBigWeaponCount2(Player) >= 1)
                        {
                            DropSmallWeapon();
                            //  secondPrimary = true;
                        }
                        else if (smallWeaponsCount2(Player) >= 1)
                        {
                            DropSmallWeapon();
                        }
                    }

                }
                else if (SmallWeapon > 1 && SmallWeapon < 5)
                    DropSmallWeapon();


                //    }
                // else 
                // {
                else
              if (Player.Weapons.Current != null || AllWeaponsCount(Player) >= 2)
                    //if (AllWeaponsCount(Player) >= 2)
                    this.DropWeapon3();
                //  }

                weaponToAttach2 = closestDroppedWeapon2;
                float num1 = weaponToAttach2.Position.Z - Function.Call<Vector3>(
                    Hash.GET_PED_BONE_COORDS, Player, 24816, 0.0f, 0.0f, 0.0f).Z;
                float num2 = 0.5f;
                float num3 = 0.3353f;
                if (num1 < -num2)
                    this.PlayPickupAnimation(Player);
                else if (num1 > num3)
                    this.PlayHighPickupAnimation(Player);
                else
                    this.PlayMidPickupAnimation(Player);
                isanimplaying = true;
                //closestDroppedWeapon2.Delete();

                Function.Call(Hash.GIVE_WEAPON_TO_PED, (InputArgument)Player, (InputArgument)(WeaponHash)closestDroppedWeapon2.GetHashCode(), (InputArgument)5, (InputArgument)false, (InputArgument)false);

            }


        }

        /* BACKUP
        private void AttemptPickupWeapon5(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.E || isPickupInProgress)
                return;
            Ped Player = Game.Player.Character;

            if (!Player.IsOnFoot || Game.IsControlPressed(GTA.Control.Sprint) ||
            (AllWeaponsCount(Player) > 0 && Player.Weapons.Current == WeaponHash.Unarmed && !WeaponHolster.hasHolster))
                return;
            isPickupInProgress = true;
            Entity closestDroppedWeapon = this.GetClosestDroppedWeapon(Player.Position, 3f);
            if (closestDroppedWeapon == null || !this.weaponProperties.ContainsKey(closestDroppedWeapon))
            {
                GTA.UI.Screen.ShowSubtitle("No weapon or NPC nearby to pick up.", 2000);
            }
            else
            {
                droppedWeapons.Add(closestDroppedWeapon); //testing this statement
                if (WeaponHolster.hasHolster)
                {

                    //    if (WeaponHolster.holster.IsAttached())
                    //    {
                    //if (AllWeaponsCount(Player) > 2)
                    //if (AllWeaponsCount(Player) >= 2)
                    //    this.DropWeapon3();


                    if (Player.Weapons.Current != null && (Player.Weapons.Current.Group == WeaponGroup.AssaultRifle || Player.Weapons.Current.Group == WeaponGroup.SMG || Player.Weapons.Current.Group == WeaponGroup.Shotgun || Player.Weapons.Current.Group == WeaponGroup.Sniper || Player.Weapons.Current.Group == WeaponGroup.Heavy))
                    //DropWeapon3();
                    {
                        if (GetBigWeaponCount2(Player) > 1 || smallWeaponsCount2(Player) > 1)
                            DropBigWeapon2();
                    }
                    else
                        if ((Player.Weapons.Current != null && (Player.Weapons.Current.Group == WeaponGroup.Pistol)))
                    {
                        if (GetBigWeaponCount2(Player) >= 1)
                        {
                            DropSmallWeapon();
                            //  secondPrimary = true;
                        }
                        else if (smallWeaponsCount2(Player) > 1)
                        {
                            DropSmallWeapon();
                        }

                    }
                    else if (SmallWeapon > 1 && SmallWeapon < 5)
                        DropSmallWeapon();


                    //    }
                    // else 
                    // {
                    else
                  if (Player.Weapons.Current != null || AllWeaponsCount(Player) >= 2)
                        //if (AllWeaponsCount(Player) >= 2)
                        this.DropWeapon3();
                    //  }

                }
                else
                {
                    if (Player.Weapons.Current != null || AllWeaponsCount(Player) >= 2)
                        //if (AllWeaponsCount(Player) >= 2)
                        this.DropWeapon3();
                }
                //   if (Player.Weapons.Current != null || AllWeaponsCount(Player) >= 2)
                //if (AllWeaponsCount(Player) >= 2)
                // this.DropWeapon3();


                this.weaponToAttach = closestDroppedWeapon;

                float num1 = this.weaponToAttach.Position.Z - Function.Call<Vector3>(
                    Hash.GET_PED_BONE_COORDS, Player, 24816, 0.0f, 0.0f, 0.0f).Z;

                float num2 = 0.5f;
                float num3 = 0.3353f;

                if (num1 < -num2)
                    this.PlayPickupAnimation(Player);
                else if (num1 > num3)
                    this.PlayHighPickupAnimation(Player);
                else
                    this.PlayMidPickupAnimation(Player);


            }


        }
        */



        private void PlayPickupAnimation(Ped playerPed)
        {
            Function.Call(Hash.REQUEST_ANIM_DICT, (InputArgument)"amb@medic@standing@kneel@base");
            while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, (InputArgument)"amb@medic@standing@kneel@base"))
                Script.Wait(10);
            Function.Call(Hash.TASK_PLAY_ANIM, (InputArgument)playerPed.Handle, (InputArgument)"amb@medic@standing@kneel@base", (InputArgument)"base", (InputArgument)4f, (InputArgument)(-4f), (InputArgument)2500, (InputArgument)(Enum)AnimationFlags.Loop, (InputArgument)0.2f, (InputArgument)false, (InputArgument)false, (InputArgument)true);
            Function.Call(Hash.REQUEST_ANIM_DICT, (InputArgument)"anim@move_m@trash");
            while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, (InputArgument)"anim@move_m@trash"))
                Script.Wait(10);
            Script.Wait(300);
            if (!Function.Call<bool>(Hash.IS_ENTITY_PLAYING_ANIM, (InputArgument)playerPed.Handle, (InputArgument)"anim@move_m@trash", (InputArgument)"pickup", (InputArgument)3))

                Function.Call(Hash.TASK_PLAY_ANIM, (InputArgument)playerPed.Handle, (InputArgument)"anim@move_m@trash", (InputArgument)"pickup", (InputArgument)8f, (InputArgument)(-8f), (InputArgument)1000, (InputArgument)(Enum)(AnimationFlags.UpperBodyOnly | AnimationFlags.Secondary), (InputArgument)0.3f, (InputArgument)false, (InputArgument)false, (InputArgument)true);
            //this.kneelStartTime = Game.GameTime;
        }

        private void PlayMidPickupAnimation(Ped playerPed)
        {
            string str = "anim@scripted@player@freemode@gen_grab@male@";
            Function.Call(Hash.REQUEST_ANIM_DICT, (InputArgument)str);
            while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, (InputArgument)str))
                Script.Wait(10);
            if (!Function.Call<bool>(Hash.IS_ENTITY_PLAYING_ANIM, (InputArgument)playerPed.Handle, (InputArgument)str, (InputArgument)"medrh", (InputArgument)3))

                Function.Call(Hash.TASK_PLAY_ANIM, (InputArgument)playerPed.Handle, (InputArgument)str, (InputArgument)"med_rh", (InputArgument)4f, (InputArgument)(-4f), (InputArgument)1500, (InputArgument)(Enum)(AnimationFlags.UpperBodyOnly | AnimationFlags.Secondary), (InputArgument)0.3f, (InputArgument)false, (InputArgument)false, (InputArgument)true);
            Script.Wait(300);
        }

        private void PlayHighPickupAnimation(Ped playerPed)
        {
            string str = "anim@scripted@player@freemode@gen_grab@male@";
            Function.Call(Hash.REQUEST_ANIM_DICT, (InputArgument)str);
            while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, (InputArgument)str))
                Script.Wait(10);
            if (!Function.Call<bool>(Hash.IS_ENTITY_PLAYING_ANIM, (InputArgument)playerPed.Handle, (InputArgument)str, (InputArgument)"high_rh", (InputArgument)3))

                Function.Call(Hash.TASK_PLAY_ANIM, (InputArgument)playerPed.Handle, (InputArgument)str, (InputArgument)"high_rh", (InputArgument)4f, (InputArgument)(-4f), (InputArgument)1500, (InputArgument)(Enum)(AnimationFlags.UpperBodyOnly | AnimationFlags.Secondary), (InputArgument)0.3f, (InputArgument)false, (InputArgument)false, (InputArgument)true);
            Script.Wait(300);
        }

        private void DropWeapon2(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.K)
                return;
            Ped character = Game.Player.Character;
            Weapon current = character.Weapons.Current;
            if (current == null || current.Hash == WeaponHash.Unarmed)
                return;
         //   Function.Call(Hash.REQUEST_ANIM_DICT, (InputArgument)"anim@heists@narcotics@trash");
          //  while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, (InputArgument)"anim@heists@narcotics@trash"))
          //      Script.Wait(50);
            WeaponProperties weaponProperties = GetWeaponProperties(current);
           // Function.Call(Hash.TASK_PLAY_ANIM, (InputArgument)character.Handle, (InputArgument)"anim@heists@narcotics@trash", (InputArgument)"drop_side", (InputArgument)4f, (InputArgument)(-4f), (InputArgument)2000, (InputArgument)(Enum)AnimationFlags.UpperBodyOnly, (InputArgument)8, (InputArgument)0.2f, (InputArgument)false, (InputArgument)false, (InputArgument)false);
            // Script.Wait(0);
            Entity entity = Function.Call<Entity>(Hash.GET_CURRENT_PED_WEAPON_ENTITY_INDEX, (InputArgument)(Entity)character, (InputArgument)(int)current.Hash);
            if (entity != (Entity)null && entity.Exists())
            {
                Vector3 position = entity.Position;
                Vector3 rotation = entity.Rotation;
                RequestWeaponAsset(weaponProperties.Hash);
                Entity key = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)weaponProperties.Hash, (InputArgument)1, (InputArgument)position.X, (InputArgument)position.Y, (InputArgument)position.Z, (InputArgument)true, (InputArgument)1f, (InputArgument)0);
                if (key == (Entity)null || !key.Exists())
                    return;
                Function.Call(Hash.SET_ENTITY_ROTATION, (InputArgument)key.Handle, (InputArgument)rotation.X, (InputArgument)rotation.Y, (InputArgument)rotation.Z, (InputArgument)2, (InputArgument)true);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                foreach (WeaponComponentHash component in weaponProperties.Components)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)(int)component);
                if (weaponProperties.Finish != 0)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)weaponProperties.Finish);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                Function.Call(Hash.SET_ENTITY_DYNAMIC, (InputArgument)key.Handle, (InputArgument)true);
                Vector3 forwardVector = character.ForwardVector;
                Vector3 vector3 = new Vector3(forwardVector.X * 2f, forwardVector.Y * 2f, 2f);
                Function.Call(Hash.APPLY_FORCE_TO_ENTITY, (InputArgument)key.Handle, (InputArgument)1, (InputArgument)vector3.X, (InputArgument)vector3.Y, (InputArgument)vector3.Z, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0, (InputArgument)false, (InputArgument)true, (InputArgument)true, (InputArgument)false, (InputArgument)true);
                Function.Call(Hash.SET_ENTITY_HAS_GRAVITY, (InputArgument)key.Handle, (InputArgument)true);
                droppedWeapons.Add(key);
                this.weaponProperties[key] = weaponProperties;
            }
            character.Weapons.Select(WeaponHash.Unarmed);
            character.Task.ClearAll();
            character.Weapons.Remove(current);
        }
        private void DropWeapon3()
        {

            Ped character = Game.Player.Character;
            Weapon current = character.Weapons.Current;
            if (current == null || current.Hash == WeaponHash.Unarmed)
                return;
            // if (current.Hash == WeaponHash.PetrolCan)
            //  goto label_102;
            //Function.Call(Hash.REQUEST_ANIM_DICT, (InputArgument)"anim@heists@narcotics@trash");
            //while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, (InputArgument)"anim@heists@narcotics@trash"))
            //    Script.Wait(50);
            WeaponProperties weaponProperties = GetWeaponProperties(current);
            //Function.Call(Hash.TASK_PLAY_ANIM, (InputArgument)character.Handle, (InputArgument)"anim@heists@narcotics@trash", (InputArgument)"drop_side", (InputArgument)4f, (InputArgument)(-4f), (InputArgument)2000, (InputArgument)(Enum)AnimationFlags.UpperBodyOnly, (InputArgument)8, (InputArgument)0.2f, (InputArgument)false, (InputArgument)false, (InputArgument)false);
            // Script.Wait(0);
            Entity entity = Function.Call<Entity>(Hash.GET_CURRENT_PED_WEAPON_ENTITY_INDEX, (InputArgument)(Entity)character, (InputArgument)(int)current.Hash);
            if (entity != (Entity)null && entity.Exists())
            {
                Vector3 position = entity.Position;
                Vector3 rotation = entity.Rotation;
                RequestWeaponAsset(weaponProperties.Hash);
                Entity key = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)weaponProperties.Hash, (InputArgument)1, (InputArgument)position.X, (InputArgument)position.Y, (InputArgument)position.Z, (InputArgument)true, (InputArgument)1f, (InputArgument)0);
                if (key == (Entity)null || !key.Exists())
                    return;
                Function.Call(Hash.SET_ENTITY_ROTATION, (InputArgument)key.Handle, (InputArgument)rotation.X, (InputArgument)rotation.Y, (InputArgument)rotation.Z, (InputArgument)2, (InputArgument)true);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                foreach (WeaponComponentHash component in weaponProperties.Components)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)(int)component);
                if (weaponProperties.Finish != 0)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)weaponProperties.Finish);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                Function.Call(Hash.SET_ENTITY_DYNAMIC, (InputArgument)key.Handle, (InputArgument)true);
                Vector3 forwardVector = character.ForwardVector;
                Vector3 vector3 = new Vector3(forwardVector.X * 2f, forwardVector.Y * 2f, 2f);
                Function.Call(Hash.APPLY_FORCE_TO_ENTITY, (InputArgument)key.Handle, (InputArgument)1, (InputArgument)vector3.X, (InputArgument)vector3.Y, (InputArgument)vector3.Z, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0, (InputArgument)false, (InputArgument)true, (InputArgument)true, (InputArgument)false, (InputArgument)true);
                Function.Call(Hash.SET_ENTITY_HAS_GRAVITY, (InputArgument)key.Handle, (InputArgument)true);
                droppedWeapons.Add(key);
                this.weaponProperties[key] = weaponProperties;
            }

            //character.Weapons.Select(WeaponHash.Unarmed);
            //character.Task.ClearAll();
            character.Weapons.Remove(current);
            WeaponHash weapontoselect;
            foreach (AllWeapons weapon in CachedWeaponHashes)
            {
                if (Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, character.Handle, (uint)weapon, false))
                {
                    weapontoselect = (WeaponHash)weapon;
                    character.Weapons.Select(weapontoselect);
                    break;
                }
            }

        }

        private void DropSmallWeapon()
        {

            Ped character = Game.Player.Character;
            Weapon current = character.Weapons.Current;
            if (current == null || current.Hash == WeaponHash.Unarmed)
                return;
            // if (current.Hash == WeaponHash.PetrolCan)
            //  goto label_102;
           // Function.Call(Hash.REQUEST_ANIM_DICT, (InputArgument)"anim@heists@narcotics@trash");
            //while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, (InputArgument)"anim@heists@narcotics@trash"))
       //         Script.Wait(50);
            WeaponProperties weaponProperties = GetWeaponProperties(current);
        //    Function.Call(Hash.TASK_PLAY_ANIM, (InputArgument)character.Handle, (InputArgument)"anim@heists@narcotics@trash", (InputArgument)"drop_side", (InputArgument)4f, (InputArgument)(-4f), (InputArgument)2000, (InputArgument)(Enum)AnimationFlags.UpperBodyOnly, (InputArgument)8, (InputArgument)0.2f, (InputArgument)false, (InputArgument)false, (InputArgument)false);
            // Script.Wait(0);
            Entity entity = Function.Call<Entity>(Hash.GET_CURRENT_PED_WEAPON_ENTITY_INDEX, (InputArgument)(Entity)character, (InputArgument)(int)current.Hash);
            if (entity != (Entity)null && entity.Exists())
            {
                Vector3 position = entity.Position;
                Vector3 rotation = entity.Rotation;
                RequestWeaponAsset(weaponProperties.Hash);
                Entity key = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)weaponProperties.Hash, (InputArgument)1, (InputArgument)position.X, (InputArgument)position.Y, (InputArgument)position.Z, (InputArgument)true, (InputArgument)1f, (InputArgument)0);
                if (key == (Entity)null || !key.Exists())
                    return;
                Function.Call(Hash.SET_ENTITY_ROTATION, (InputArgument)key.Handle, (InputArgument)rotation.X, (InputArgument)rotation.Y, (InputArgument)rotation.Z, (InputArgument)2, (InputArgument)true);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                foreach (WeaponComponentHash component in weaponProperties.Components)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)(int)component);
                if (weaponProperties.Finish != 0)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)weaponProperties.Finish);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                Function.Call(Hash.SET_ENTITY_DYNAMIC, (InputArgument)key.Handle, (InputArgument)true);
                Vector3 forwardVector = character.ForwardVector;
                Vector3 vector3 = new Vector3(forwardVector.X * 2f, forwardVector.Y * 2f, 2f);
                Function.Call(Hash.APPLY_FORCE_TO_ENTITY, (InputArgument)key.Handle, (InputArgument)1, (InputArgument)vector3.X, (InputArgument)vector3.Y, (InputArgument)vector3.Z, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0, (InputArgument)false, (InputArgument)true, (InputArgument)true, (InputArgument)false, (InputArgument)true);
                Function.Call(Hash.SET_ENTITY_HAS_GRAVITY, (InputArgument)key.Handle, (InputArgument)true);
                droppedWeapons.Add(key);
                this.weaponProperties[key] = weaponProperties;
            }

            //character.Weapons.Select(WeaponHash.Unarmed);
            //character.Task.ClearAll();
            character.Weapons.Remove(current);
            WeaponHash weapontoselect;
            foreach (SmallWeapons weapon in CachedSmallWeaponHashes)
            {
                if (Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, character.Handle, (uint)weapon, false))
                {
                    weapontoselect = (WeaponHash)weapon;
                    character.Weapons.Select(weapontoselect);
                    break;
                }
            }

        }

        private void DropBigWeapon()
        {

            Ped character = Game.Player.Character;
            Weapon current = character.Weapons.Current;
            if (current == null || current.Hash == WeaponHash.Unarmed)
                return;
            // if (current.Hash == WeaponHash.PetrolCan)
            //  goto label_102;
            //Function.Call(Hash.REQUEST_ANIM_DICT, (InputArgument)"anim@heists@narcotics@trash");
            //while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, (InputArgument)"anim@heists@narcotics@trash"))
              //  Script.Wait(50);
            WeaponProperties weaponProperties = GetWeaponProperties(current);
           // Function.Call(Hash.TASK_PLAY_ANIM, (InputArgument)character.Handle, (InputArgument)"anim@heists@narcotics@trash", (InputArgument)"drop_side", (InputArgument)4f, (InputArgument)(-4f), (InputArgument)2000, (InputArgument)(Enum)AnimationFlags.UpperBodyOnly, (InputArgument)8, (InputArgument)0.2f, (InputArgument)false, (InputArgument)false, (InputArgument)false);
            // Script.Wait(0);
            Entity entity = Function.Call<Entity>(Hash.GET_CURRENT_PED_WEAPON_ENTITY_INDEX, (InputArgument)(Entity)character, (InputArgument)(int)current.Hash);
            //character.Weapons.Remove(current);
            if (entity != (Entity)null && entity.Exists())
            {
                Vector3 position = entity.Position;
                Vector3 rotation = entity.Rotation;
                RequestWeaponAsset(weaponProperties.Hash);
                Entity key = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)weaponProperties.Hash, (InputArgument)1, (InputArgument)position.X, (InputArgument)position.Y, (InputArgument)position.Z, (InputArgument)true, (InputArgument)1f, (InputArgument)0);
                if (key == (Entity)null || !key.Exists())
                    return;
                Function.Call(Hash.SET_ENTITY_ROTATION, (InputArgument)key.Handle, (InputArgument)rotation.X, (InputArgument)rotation.Y, (InputArgument)rotation.Z, (InputArgument)2, (InputArgument)true);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                foreach (WeaponComponentHash component in weaponProperties.Components)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)(int)component);
                if (weaponProperties.Finish != 0)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)weaponProperties.Finish);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                Function.Call(Hash.SET_ENTITY_DYNAMIC, (InputArgument)key.Handle, (InputArgument)true);
                Vector3 forwardVector = character.ForwardVector;
                Vector3 vector3 = new Vector3(forwardVector.X * 2f, forwardVector.Y * 2f, 2f);
                Function.Call(Hash.APPLY_FORCE_TO_ENTITY, (InputArgument)key.Handle, (InputArgument)1, (InputArgument)vector3.X, (InputArgument)vector3.Y, (InputArgument)vector3.Z, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0, (InputArgument)false, (InputArgument)true, (InputArgument)true, (InputArgument)false, (InputArgument)true);
                Function.Call(Hash.SET_ENTITY_HAS_GRAVITY, (InputArgument)key.Handle, (InputArgument)true);
                droppedWeapons.Add(key);
                this.weaponProperties[key] = weaponProperties;
            }

            //character.Weapons.Select(WeaponHash.Unarmed);
            //character.Task.ClearAll();
            character.Weapons.Remove(current);
            WeaponHash weapontoselect;
            foreach (BigWeapons weapon in CachedBigWeaponHashes)
            {
                if (Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, character.Handle, (uint)weapon, false))
                {
                    //if ((WeaponHash)weapon != current.Hash)
                    //{
                     //   weapontoselect = (WeaponHash)weapon;

                      //  character.Weapons.Select(weapontoselect);
                     //   break;
                   // }
                }
            }

        }

        private void DropBigWeapon2()
        {

            Ped character = Game.Player.Character;
            Weapon current = character.Weapons.Current;
            if (current == null || current.Hash == WeaponHash.Unarmed)
                return;
            // if (current.Hash == WeaponHash.PetrolCan)
            //  goto label_102;
            //Function.Call(Hash.REQUEST_ANIM_DICT, (InputArgument)"anim@heists@narcotics@trash");
            //while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, (InputArgument)"anim@heists@narcotics@trash"))
            //  Script.Wait(50);
            WeaponProperties weaponProperties = GetWeaponProperties(current);
            // Function.Call(Hash.TASK_PLAY_ANIM, (InputArgument)character.Handle, (InputArgument)"anim@heists@narcotics@trash", (InputArgument)"drop_side", (InputArgument)4f, (InputArgument)(-4f), (InputArgument)2000, (InputArgument)(Enum)AnimationFlags.UpperBodyOnly, (InputArgument)8, (InputArgument)0.2f, (InputArgument)false, (InputArgument)false, (InputArgument)false);
            // Script.Wait(0);
            Entity entity = Function.Call<Entity>(Hash.GET_CURRENT_PED_WEAPON_ENTITY_INDEX, (InputArgument)(Entity)character, (InputArgument)(int)current.Hash);
            //character.Weapons.Remove(current);
            if (entity != (Entity)null && entity.Exists())
            {
                Vector3 position = entity.Position;
                Vector3 rotation = entity.Rotation;
                RequestWeaponAsset(weaponProperties.Hash);
                Entity key = Function.Call<Entity>(Hash.CREATE_WEAPON_OBJECT, (InputArgument)(int)weaponProperties.Hash, (InputArgument)1, (InputArgument)position.X, (InputArgument)position.Y, (InputArgument)position.Z, (InputArgument)true, (InputArgument)1f, (InputArgument)0);
                if (key == (Entity)null || !key.Exists())
                    return;
                Function.Call(Hash.SET_ENTITY_ROTATION, (InputArgument)key.Handle, (InputArgument)rotation.X, (InputArgument)rotation.Y, (InputArgument)rotation.Z, (InputArgument)2, (InputArgument)true);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                foreach (WeaponComponentHash component in weaponProperties.Components)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)(int)component);
                if (weaponProperties.Finish != 0)
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, (InputArgument)key.Handle, (InputArgument)weaponProperties.Finish);
                Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, (InputArgument)key.Handle, (InputArgument)weaponProperties.TintIndex);
                Function.Call(Hash.SET_ENTITY_DYNAMIC, (InputArgument)key.Handle, (InputArgument)true);
                Vector3 forwardVector = character.ForwardVector;
                Vector3 vector3 = new Vector3(forwardVector.X * 2f, forwardVector.Y * 2f, 2f);
                Function.Call(Hash.APPLY_FORCE_TO_ENTITY, (InputArgument)key.Handle, (InputArgument)1, (InputArgument)vector3.X, (InputArgument)vector3.Y, (InputArgument)vector3.Z, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0, (InputArgument)false, (InputArgument)true, (InputArgument)true, (InputArgument)false, (InputArgument)true);
                Function.Call(Hash.SET_ENTITY_HAS_GRAVITY, (InputArgument)key.Handle, (InputArgument)true);
                droppedWeapons.Add(key);
                this.weaponProperties[key] = weaponProperties;
            }

            //character.Weapons.Select(WeaponHash.Unarmed);
            //character.Task.ClearAll();
            character.Weapons.Remove(current);
            WeaponHash weapontoselect;
            /*
            foreach (BigWeapons weapon in CachedBigWeaponHashes)
            {
                if (Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, character.Handle, (uint)weapon, false))
                {
                    if ((WeaponHash)weapon != current.Hash)
                    {
                       weapontoselect = (WeaponHash)weapon;

                      character.Weapons.Select(weapontoselect);
                       break;
                    }
                }
            }
            */
        }


        private void GiveWeaponToPlayer(WeaponProperties properties)
        {
            Ped Player = Game.Player.Character;
            RequestWeaponAsset(properties.Hash);
            Function.Call(Hash.GIVE_WEAPON_TO_PED, (InputArgument)Player.Handle, (InputArgument)(int)properties.Hash, (InputArgument)properties.Ammo, (InputArgument)false, (InputArgument)true);
            Function.Call(Hash.SET_PED_WEAPON_TINT_INDEX, (InputArgument)Player.Handle, (InputArgument)(int)properties.Hash, (InputArgument)properties.TintIndex);
            foreach (WeaponComponentHash component in properties.Components)
                Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)Player.Handle, (InputArgument)(int)properties.Hash, (InputArgument)(int)component);
            if (properties.Finish != 0)
                Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)Player.Handle, (InputArgument)(int)properties.Hash, (InputArgument)properties.Finish);
            Function.Call(Hash.SET_PED_AMMO, (InputArgument)Player.Handle, (InputArgument)(int)properties.Hash, (InputArgument)properties.Ammo);
            Player.Weapons.Select(properties.Hash);
        }

        private void GiveWeaponToPlayer2(WeaponHash weapon)
        {
            Ped Player = Game.Player.Character;
           // RequestWeaponAsset(properties.Hash);
            Function.Call(Hash.GIVE_WEAPON_TO_PED, (InputArgument)Player.Handle, (InputArgument)weapon, (InputArgument)11, (InputArgument)false, (InputArgument)false);
           // Function.Call(Hash.SET_PED_WEAPON_TINT_INDEX, (InputArgument)Player.Handle, (InputArgument)(int)properties.Hash, (InputArgument)properties.TintIndex);
        //    foreach (WeaponComponentHash component in)
         //       Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)Player.Handle, (InputArgument)(int)properties.Hash, (InputArgument)(int)component);
       //     if (properties.Finish != 0)
       //         Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_PED, (InputArgument)Player.Handle, (InputArgument)(int)properties.Hash, (InputArgument)properties.Finish);
     //       Function.Call(Hash.SET_PED_AMMO, (InputArgument)Player.Handle, (InputArgument)(int)properties.Hash, (InputArgument)properties.Ammo);
            Player.Weapons.Select(weapon);
        }

        private Entity GetClosestDroppedWeapon(Vector3 playerPos, float maxDist)
        {
            Entity closestDroppedWeapon = (Entity)null;
            float num1 = maxDist;
            foreach (Entity droppedWeapon in droppedWeapons)
            {
                if (droppedWeapon != (Entity)null && droppedWeapon.Exists())
                {
                    float num2 = playerPos.DistanceTo(droppedWeapon.Position);
                    if ((double)num2 < (double)num1)
                    {
                        closestDroppedWeapon = droppedWeapon;
                        num1 = num2;
                    }
                }
            }
            return closestDroppedWeapon;
        }

        private Prop GetClosestWeaponPickup2(Vector3 playerPos, float maxDist)
        {
            Prop pickup = World.GetClosestPickupObject(playerPos, maxDist);

            if (pickup == null || !pickup.Exists())
                return null;

            // Check if it's a weapon pickup
            bool isWeapon = Function.Call<bool>(Hash.IS_PICKUP_WEAPON_OBJECT_VALID, pickup.Handle);
            
            return isWeapon ? pickup : null;
        }
        /*
        private Prop GetClosestWeaponPickup(Vector3 playerPos, float maxDist)
        {
            Prop closest = null;
            float closestDist = maxDist;

            foreach (Prop p in World.GetClosestPickupObject())
            {
                if (!p.Exists())
                    continue;

                // Filter only weapon pickups
                if (!Function.Call<bool>(Hash.IS_PICKUP_WEAPON_OBJECT_VALID, p.Handle))
                    continue;

                float dist = playerPos.DistanceTo(p.Position);
                if (dist < closestDist)
                {
                    closest = p;
                    closestDist = dist;
                }
            }

            return closest;
        }
        */
        private static WeaponProperties GetWeaponProperties(Weapon weapon)
        {
            Ped Player = Game.Player.Character;
            WeaponProperties weaponProperties = new WeaponProperties()
            {
                Hash = weapon.Hash,
                Ammo = weapon.Ammo,
                TintIndex = Function.Call<int>(Hash.GET_PED_WEAPON_TINT_INDEX, (InputArgument)Player.Handle, (InputArgument)(int)weapon.Hash),
                Components = new List<WeaponComponentHash>()
            };
            foreach (WeaponComponent component in weapon.Components)
            {
                if (component.Active)
                {
                    weaponProperties.Components.Add(component.ComponentHash);
                    string str = component.ComponentHash.ToString();
                    if (str.Contains("VARMOD_") || str.Contains("CAMO"))
                        weaponProperties.Finish = (int)component.ComponentHash;
                }
            }
            return weaponProperties;
        }
       

        private static void RequestWeaponAsset(WeaponHash hash)
        {
            Function.Call(Hash.REQUEST_WEAPON_ASSET, (InputArgument)(int)hash, (InputArgument)31, (InputArgument)0);
            int gameTime = Game.GameTime;
            bool WeaponAssetsLoaded = Function.Call<bool>(Hash.HAS_WEAPON_ASSET_LOADED, (InputArgument)(int)hash);
            while (!Function.Call<bool>(Hash.HAS_WEAPON_ASSET_LOADED, (InputArgument)(int)hash))
            {
                Script.Yield();
                if (Game.GameTime - gameTime > 5000)
                {
                    Notification.PostTicker("~r~Timed out loading weapon asset: " + hash.ToString(), true, false);
                    break;
                }
            }
        }
        public class WeaponProperties
        {
            private WeaponHash previousSelectedWeapon = WeaponHash.Unarmed;

            public WeaponHash Hash { get; set; }

            public int Ammo { get; set; }

            public int TintIndex { get; set; }

            public int Finish { get; set; }

            public List<WeaponComponentHash> Components { get; set; } = new List<WeaponComponentHash>();

            public override bool Equals(object obj)
            {
                return obj is WeaponProperties weaponProperties && this.Hash == weaponProperties.Hash && this.Ammo == weaponProperties.Ammo && this.TintIndex == weaponProperties.TintIndex;
            }

            public override int GetHashCode()
            {
                return this.Hash.GetHashCode() ^ this.Ammo.GetHashCode() ^ this.TintIndex.GetHashCode();
            }

        }



    }
}
