using GTA;
using GTA.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GTAExpansion
{
    internal class SlowMotion : Script
    {
        public static bool SlowMotoggle = false;
        bool SlowMotoggle2 = false;

        private static ScriptSettings SlowMoEvents = ScriptSettings.Load("Scripts\\SlowMoEvents.ini");
        private static int coolDown = SlowMoEvents.GetValue<int>("SETTINGS", "coolDown", 5000);
        private static Keys tog = SlowMoEvents.GetValue<Keys>("SETTINGS", "toggle", Keys.NumPad5);
        private static bool onExp = SlowMoEvents.GetValue<bool>("SETTINGS", "onExp", false);
        private static bool onCollision = SlowMoEvents.GetValue<bool>("SETTINGS", "onCollision", false);
        private static bool onPedCollision = SlowMoEvents.GetValue<bool>("SETTINGS", "onPedCollision", true);
        private static bool onPedRagdoll = SlowMoEvents.GetValue<bool>("SETTINGS", "onPedRagdoll", true);
        private static bool onOff = SlowMoEvents.GetValue<bool>("SETTINGS", "activeByDefault", true);
        private static bool isSlowMoActive = false;
        private static int slowMoStartTime = 0;
        private static int slowMoPhase = 0;


        public static void SlowMo()
        {
            bool AreControlsPressed = Game.IsControlPressed(GTA.Control.Aim) && Game.IsControlPressed(GTA.Control.PhoneDown);
            if (!AreControlsPressed) //Turn on script with Aim key + Dpad Down
                return;

            Ped player = Game.Player.Character; // player variable
            Vehicle veh = Game.Player.Character.CurrentVehicle; // vehicle variable
            bool invehicle = Function.Call<bool>(Hash.IS_PED_SITTING_IN_ANY_VEHICLE, player);
            if (Game.IsControlPressed(GTA.Control.Aim) && Game.IsControlPressed(GTA.Control.PhoneDown)) //Turn on script with Aim key + Dpad Down
            {
                if (SlowMotoggle)
                {
                    SlowMotoggle = false;
                    GTA.Native.Function.Call(Hash.SET_TIME_SCALE, 1.0f); //return to normal speed when script is OFF
                    Wait(300);
                }
                else if (!SlowMotoggle)
                {
                    SlowMotoggle = true;
                    GTA.Native.Function.Call(Hash.SET_TIME_SCALE, 0.25f); //How slow the game will be when the script is enabled (Default = 25% of normal speed)
                    Wait(300);
                }
            }
            if (invehicle == true && SlowMotoggle)
            {
                GTA.Native.Function.Call(Hash.SET_TIME_SCALE, 0.2f); //How slow the game will be when the script is enabled and you are in a vehicle (Default = 20% of normal speed)
            }
            if (invehicle == true && !SlowMotoggle)
            {
                GTA.Native.Function.Call(Hash.SET_TIME_SCALE, 1.0f); //return to normal speed when script is OFF while in a vehicle
            }


        }
        public static void SlowMotionEvents()
        {
            Ped character = Game.Player.Character;
            if (!onOff || Game.IsCutsceneActive || character.IsDead)
            return;

            updateSlowMo();

            if (isSlowMoActive) return; // Don't trigger again while active

            

            if (Game.TimeScale == 1f)
            {
                if (onExp &&
                    Function.Call<bool>(Hash.IS_EXPLOSION_IN_SPHERE, -1, character.Position.X, character.Position.Y, character.Position.Z, 10f) &&
                    !Function.Call<bool>(Hash.IS_EXPLOSION_IN_SPHERE, 19, character.Position.X, character.Position.Y, character.Position.Z, 10f) &&
                    !Function.Call<bool>(Hash.IS_EXPLOSION_IN_SPHERE, 20, character.Position.X, character.Position.Y, character.Position.Z, 10f) &&
                    !Function.Call<bool>(Hash.IS_EXPLOSION_IN_SPHERE, 21, character.Position.X, character.Position.Y, character.Position.Z, 10f) &&
                    !Function.Call<bool>(Hash.IS_EXPLOSION_IN_SPHERE, 22, character.Position.X, character.Position.Y, character.Position.Z, 10f) &&
                    !Function.Call<bool>(Hash.IS_EXPLOSION_IN_SPHERE, 35, character.Position.X, character.Position.Y, character.Position.Z, 10f))
                {
                    triggerSlowMo();
                }

                if (onCollision && character.IsInVehicle())
                {
                    Vehicle currentVehicle = character.CurrentVehicle;
                    if (currentVehicle.Speed > 25f && currentVehicle.HasCollided)
                        triggerSlowMo();
                }

                if (onPedCollision)
                {
                    foreach (Vehicle vehicle in World.GetNearbyVehicles(character, 15f).Where(v => v.Speed > 10f && v.HasCollided))
                    {
                        if (Function.Call<bool>(Hash.IS_ENTITY_ON_SCREEN, vehicle))
                        {
                            if (!character.IsInVehicle() || (character.IsInVehicle() && !vehicle.IsTouching(character.CurrentVehicle)))
                                triggerSlowMo();
                        }
                    }
                }

                if (onPedRagdoll)
                {
                    foreach (Ped ped in World.GetNearbyPeds(character, 25f).Where(p =>
                        (p.IsJumping || p.IsInAir || (p.IsRagdoll && !p.IsOnFire)) && !p.IsDead))
                    {
                        if (Function.Call<bool>(Hash.IS_ENTITY_ON_SCREEN, ped))
                            triggerSlowMo();
                    }
                }
            }
        }



        private static void triggerSlowMo()
        {
            if (!isSlowMoActive)
            {
                isSlowMoActive = true;
                slowMoStartTime = Game.GameTime;
                slowMoPhase = 0;
            }
        }
        private static void updateSlowMo()
        {
            if (!isSlowMoActive) return;

            int elapsed = Game.GameTime - slowMoStartTime;

            if (slowMoPhase < 10)
            {
                Game.TimeScale = 1f / (slowMoPhase + 1);
                slowMoPhase++;
            }
            else if (elapsed >= 110 && elapsed < coolDown)
            {
                Game.TimeScale = 1f;
            }
            else if (elapsed >= coolDown)
            {
                Game.TimeScale = 1f;
                isSlowMoActive = false;
            }
        }



    }


}

