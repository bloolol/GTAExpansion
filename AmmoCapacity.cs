using GTA;
using GTA.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTAExpansion
{
    internal class AmmoCapacity
    {
        public static void Ammo()
        {
            Ped Player = Game.Player.Character; 
            if (Player.Weapons.Current.Group == WeaponGroup.AssaultRifle)
            {

                if (InventoryBag.doesPedHasInventoryBag(Player))
                {
                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 210)
                    {

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)210, (InputArgument)true);


                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 300)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)300, (InputArgument)true);

                    }
                }
                else if (!InventoryBag.doesPedHasInventoryBag(Player))
                {



                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 120)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)120, (InputArgument)true);

                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 210)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)210, (InputArgument)true);

                        /*
                        Function.Call(Hash.ATTACH_ENTITY_TO_ENTITY, new InputArgument[15]
                        {
              (InputArgument) (Entity) Player.Weapons.
              (InputArgument) (Entity) Player,
              (InputArgument) Bone.SkelSpine3,
              (InputArgument) 0.075f,
              (InputArgument) 0.235f,
              (InputArgument)(-0.02f),
              (InputArgument) 0.0f,
              (InputArgument) 155f,
              (InputArgument) 0.0f,
              (InputArgument) true,
              (InputArgument) true,
              (InputArgument) false,
              (InputArgument) true,
              (InputArgument) 2,
              (InputArgument) true
                        });
                        */

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)210, (InputArgument)true);

                    }
                }
            }
            else if (Player.Weapons.Current.Group == WeaponGroup.Pistol)
            {

                if (InventoryBag.doesPedHasInventoryBag(Player))
                {
                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 96)
                    {

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)96, (InputArgument)false);


                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 120)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)120, (InputArgument)false);

                    }
                }
                else if (!InventoryBag.doesPedHasInventoryBag(Player))
                {



                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 36)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)36, (InputArgument)true);

                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 72)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)72, (InputArgument)true);

                    }
                }
            }
            else if (Player.Weapons.Current.Group == WeaponGroup.SMG)
            {
                if (InventoryBag.doesPedHasInventoryBag(Player))
                {
                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 280)
                    {

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)280, (InputArgument)true);


                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 320)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)320, (InputArgument)true);

                    }
                }
                else if (!InventoryBag.doesPedHasInventoryBag(Player))
                {



                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 120)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)120, (InputArgument)true);

                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 210)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)210, (InputArgument)true);

                    }
                }
            }

            else if (Player.Weapons.Current.Group == WeaponGroup.Shotgun)
            {
                if (InventoryBag.doesPedHasInventoryBag(Player))
                {
                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 96)
                    {

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)96, (InputArgument)true);


                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 120)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)120, (InputArgument)true);

                    }
                }
                else if (!InventoryBag.doesPedHasInventoryBag(Player))
                {



                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 36)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)36, (InputArgument)true);

                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 50)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)50, (InputArgument)true);

                    }
                }

            }
            else if (Player.Weapons.Current.Group == WeaponGroup.MG)
            {
                if (InventoryBag.doesPedHasInventoryBag(Player))
                {
                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 1000)
                    {

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)1000, (InputArgument)true);


                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 1500)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)1500, (InputArgument)true);

                    }
                }
                else if (!InventoryBag.doesPedHasInventoryBag(Player))
                {



                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 500)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)500, (InputArgument)true);

                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 1000)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)1000, (InputArgument)true);

                    }
                }

            }
            else if (Player.Weapons.Current.Group == WeaponGroup.Thrown)
            {

                if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 1)
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)1, (InputArgument)true);

                }
                else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 1)
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)1, (InputArgument)true);

                }


            }
            else if (Player.Weapons.Current.Group == WeaponGroup.Sniper)
            {
                if (InventoryBag.doesPedHasInventoryBag(Player))
                {
                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 60)
                    {

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)60, (InputArgument)true);


                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 90)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)90, (InputArgument)true);

                    }
                }
                else if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 21 && !InventoryBag.doesPedHasInventoryBag(Player))
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)21, (InputArgument)true);

                }
                else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 50)
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)50, (InputArgument)true);

                }


            }
            else if (Player.Weapons.Current == WeaponHash.FlareGun)
            {
                if (InventoryBag.doesPedHasInventoryBag(Player))
                {
                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 5)
                    {

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)3, (InputArgument)true);


                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 5)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)5, (InputArgument)true);

                    }
                }
                else if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 2 && !InventoryBag.doesPedHasInventoryBag(Player))
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)2, (InputArgument)true);

                }
                else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 3)
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)3, (InputArgument)true);

                }

            }
            else if (Player.Weapons.Current == WeaponHash.Firework)
            {
                if (InventoryBag.doesPedHasInventoryBag(Player))
                {
                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 2)
                    {

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)2, (InputArgument)true);


                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 5)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)5, (InputArgument)true);

                    }
                }
                else if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 2 && !InventoryBag.doesPedHasInventoryBag(Player))
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)2, (InputArgument)true);

                }
                else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 3)
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)3, (InputArgument)true);

                }

            }
            else if (Player.Weapons.Current == WeaponHash.RPG)
            {
                if (InventoryBag.doesPedHasInventoryBag(Player))
                {
                    if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 2)
                    {

                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)2, (InputArgument)true);


                    }
                    else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 5)
                    {
                        Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)5, (InputArgument)true);

                    }
                }
                else if (Player.Armor == 0 && Player.Weapons.Current.Ammo > 2 && !InventoryBag.doesPedHasInventoryBag(Player))
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)2, (InputArgument)true);

                }
                else if (Player.Armor > 0 && Player.Weapons.Current.Ammo > 3)
                {
                    Function.Call<int>(Hash.SET_PED_AMMO, (InputArgument)Player, (InputArgument)Player.Weapons.Current.Hash, (InputArgument)3, (InputArgument)true);

                }

            }

        
        }

        

    }
}
