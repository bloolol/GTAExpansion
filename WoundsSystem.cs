// Decompiled with JetBrains decompiler
// Type: GTAExpansion.WoundsSystem
// Assembly: GTAExpansion, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 57B8053D-C566-4641-A84B-F5EB537251F0
// Assembly location: D:\SteamLibrary\steamapps\common\Grand Theft Auto V\scripts\GTAExpansion.dll

using GTA;
using GTA.Native;


namespace GTAExpansion
{
    public static class WoundsSystem
    {
        public static bool woundsModuleActive = ScriptSettings.Load("scripts\\Expansion\\Expansion.ini").GetValue<bool>("WOUNDS_SETTINGS", "WOUNDS_MODE_ACTIVE", true);
        public static int woundsTimer = 0;
        public static int bleedTimer = 0;
        public static Ped curWoundPlayer = Game.Player.Character;
        public static bool isWounded = false;
        private static string LowH = "HeistCelebPassBW";
        private static string MedH = "DeathFailOut";
        private static bool healthRegenDisabled = false;

        public static void lowHealthFX()
        {
            Ped Player = Game.Player.Character;
            if (Player.Health > 50 || !Player.IsAlive)
                return;
            if (Player.Health < 50)
            {
                if (Player.Health < 25)
                {
                    if (Function.Call<bool>(Hash.ANIMPOSTFX_IS_RUNNING, new InputArgument[1]
                    {
          (InputArgument) MedH
                    }))
                        Function.Call(Hash.ANIMPOSTFX_STOP, new InputArgument[1]
                        {
            (InputArgument) MedH
                        });
                    if (Function.Call<bool>(Hash.ANIMPOSTFX_IS_RUNNING, new InputArgument[1]
                    {
          (InputArgument) LowH
                    }))
                        return;
                    Function.Call(Hash.ANIMPOSTFX_PLAY, new InputArgument[3]
                    {
          (InputArgument) LowH,
          (InputArgument) 0,
          (InputArgument) true
                    });
                }
                else
                {
                    if (Function.Call<bool>(Hash.ANIMPOSTFX_IS_RUNNING, new InputArgument[1]
                    {
          (InputArgument) LowH
                    }))
                        Function.Call(Hash.ANIMPOSTFX_STOP, new InputArgument[1]
                        {
            (InputArgument) LowH
                        });
                    if (!Function.Call<bool>(Hash.ANIMPOSTFX_IS_RUNNING, new InputArgument[1]
                    {
          (InputArgument) MedH
                    }))
                        Function.Call(Hash.ANIMPOSTFX_PLAY, new InputArgument[3]
                        {
            (InputArgument) MedH,
            (InputArgument) 0,
            (InputArgument) true
                        });
                }
            }
            else
            {
                if (Function.Call<bool>(Hash.ANIMPOSTFX_IS_RUNNING, new InputArgument[1]
                {
        (InputArgument) MedH
                }))
                {
                    Function.Call(Hash.ANIMPOSTFX_STOP, new InputArgument[1]
                    {
          (InputArgument) MedH
                    });
                    Function.Call(Hash.ANIMPOSTFX_PLAY, new InputArgument[3]
                    {
          (InputArgument) "MinigameendFranklin",
          (InputArgument) 1000,
          (InputArgument) false
                    });
                }
                if (Function.Call<bool>(Hash.ANIMPOSTFX_IS_RUNNING, new InputArgument[1]
                {
        (InputArgument) LowH
                }))
                {
                    Function.Call(Hash.ANIMPOSTFX_STOP, new InputArgument[1]
                    {
          (InputArgument) LowH
                    });
                    Function.Call(Hash.ANIMPOSTFX_PLAY, new InputArgument[3]
                    {
          (InputArgument) "MinigameendFranklin",
          (InputArgument) 1000,
          (InputArgument) false
                    });
                }
            }
        }
        public static void MonitorHealthRegen()
        {
            Ped Player = Game.Player.Character;
            bool IsBeingArrested = Function.Call<bool>(Hash.IS_PLAYER_BEING_ARRESTED, Player);
            if (!Player.IsAlive || IsBeingArrested)
            {
                healthRegenDisabled = false; // Reset flag on death/arrest
                return;
            }

            if (!healthRegenDisabled)
            {
                Function.Call(Hash.SET_PLAYER_HEALTH_RECHARGE_MULTIPLIER, Player, 0.0);
                healthRegenDisabled = true;
            }
        }
    }
}
