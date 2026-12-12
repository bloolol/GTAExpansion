using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;



namespace GTAExpansion
{
    internal static class PlayerActions 
    {
        private static bool mp_pointing = false;
        private static Ped ped;
        private static ScriptSettings config = ScriptSettings.Load("scripts\\MP_Point.ini");
        private static int dtTimer = 0;
        private static int timeout = 0;
        private static bool once = false;
        private static bool oldval = false;
        private static bool oldvalped = false;


        private static ScriptSettings SportsIni = ScriptSettings.Load("Scripts\\SportActivities.ini");
        private static int KeyActiveA = SportsIni.GetValue<int>("MAIN", "Key1", 205);
        private static int KeyActiveB = SportsIni.GetValue<int>("MAIN", "Key2", 206);
        private static int KeySpace = SportsIni.GetValue<int>("MAIN", "Key3", 203);
        public static int PushUp;
        private static int stonks;
        private static float altPercantage = 1f;
        private static int warning1;
        private static int warning2;
        private static int lang = SportsIni.GetValue<int>("MAIN", "lang", 1);


        static Keys result;
        private static Keys activationKey = !Enum.TryParse<Keys>(ScriptSettings.Load(".\\scripts\\TheBird.ini").GetValue("Preferences", "ActivationKey", "J"), out result) ? Keys.J : result;
        private static bool flippingOff;
        private static Ped fightingPed;
        private static Blip fightingPedBlip;
        private static Ped fleeingPed;





        public static void Point()
        {
            ped = Game.Player.Character;
            if (ped.IsAiming ||  WeedShop.Main.getSmokingStep != 0 || ped.IsInVehicle() || ped.IsSittingInVehicle())
                return;
            config = ScriptSettings.Load("scripts\\MP_Point.ini");
            if (once)
                once = false;
            if (!config.GetValue<bool>("GENERAL", "DoubleTap", false))
            {
                if (Game.IsControlJustReleased(GTA.Control.ReplayScreenshot) && !mp_pointing && ped.IsOnFoot && !Function.Call<bool>(Hash.IS_PLAYER_FREE_AIMING, (InputArgument)ped))
                {
                    Script.Wait(200);
                    StartPointing();
                    mp_pointing = true;
                }
                if (Game.IsControlJustReleased(GTA.Control.ReplayScreenshot) && mp_pointing && ped.IsOnFoot && !Function.Call<bool>(Hash.IS_PLAYER_FREE_AIMING, (InputArgument)ped))
                {
                    Script.Wait(200);
                    StopPointing();
                    mp_pointing = false;
                }
            }
            else
            {
                if (Game.IsControlJustReleased(GTA.Control.ReplayScreenshot))
                {
                    // ISSUE: variable of a reference type
                    int local;
                    // ISSUE: explicit reference operation
                    int num = ((local = dtTimer) + 1);
                    local = num;
                    timeout = Game.GameTime;
                }
                    if (dtTimer >= 2 && !mp_pointing && ped.IsOnFoot && !Function.Call<bool>(Hash.IS_PLAYER_FREE_AIMING, (InputArgument)ped))
                    {
                        Script.Wait(200);
                        StartPointing();
                        mp_pointing = true;
                        dtTimer = 0;
                    }
                    if (dtTimer >= 2 && mp_pointing && ped.IsOnFoot && !Function.Call<bool>(Hash.IS_PLAYER_FREE_AIMING, (InputArgument)ped))
                    {
                        Script.Wait(200);
                        StopPointing();
                        mp_pointing = false;
                        dtTimer = 0;
                    }
                
            }
            if (PointHelper.UnkNative_0x921CE12C489C4C41(ped) && !mp_pointing)
                StopPointing();
            if (PointHelper.UnkNative_0x921CE12C489C4C41(ped))
            {
                if (!ped.IsOnFoot)
                {
                    StopPointing();
                }
                else
                {
                    float num1 = GameplayCamera.RelativePitch;
                    if ((double)num1 < -70.0)
                        num1 = -70f;
                    else if ((double)num1 > 42.0)
                        num1 = 42f;
                    float p2 = (float)(((double)num1 + 70.0) / 112.0);
                    float num2 = GameplayCamera.RelativeHeading;
                    double num3 = System.Math.Cos((double)num2);
                    double num4 = System.Math.Sin((double)num2);
                    if ((double)num2 < -180.0)
                        num2 = -180f;
                    else if ((double)num2 > 180.0)
                        num2 = 180f;
                    float num5 = (float)(((double)num2 + 180.0) / 360.0);
                    Vector3 offsetInWorldCoords = ped.GetOffsetPosition(new Vector3((float)(num3 * -0.20000000298023224 - num4 * (0.40000000596046448 * (double)num5 + 0.30000001192092896)), (float)(num4 * -0.20000000298023224 + num3 * (0.40000000596046448 * (double)num5 + 0.30000001192092896)), 0.6f));
                    RaycastResult raycastResult = World.Raycast(new Vector3(offsetInWorldCoords.X, offsetInWorldCoords.Y, offsetInWorldCoords.Z - 0.2f), new Vector3(offsetInWorldCoords.X, offsetInWorldCoords.Y, offsetInWorldCoords.Z + 0.2f), 0.4f, IntersectFlags.Peds | IntersectFlags.Map | IntersectFlags.Vehicles | IntersectFlags.Objects | IntersectFlags.Glass, (Entity)ped);
                    int result1 = raycastResult.Result;
                    int result2 = raycastResult.Result;
                    PointHelper.UnkNative_0xD5BB4025AE449A4E(ped, "Pitch", p2);
                    PointHelper.UnkNative_0xD5BB4025AE449A4E(ped, "Heading", (float)((double)num5 * -1.0 + 1.0));
                    PointHelper.UnkNative_0xB0A6CFD2C69C1088(ped, "isBlocked", result2);
                    PointHelper.UnkNative_0xB0A6CFD2C69C1088(ped, "isFirstPerson", -(PointHelper.UnkNative_0xEE778F8C7E1142E2() == 4 ? 1 : 0));
                }
            }
            if (timeout <= checked(Game.GameTime - 500))
                dtTimer = 0;
            if (!Game.IsControlJustPressed(GTA.Control.Attack) && !Game.IsControlJustPressed(GTA.Control.Aim))
                return;
            StopPointing();
            mp_pointing = false;
            dtTimer = 0;

        }

        public static void StartPointing()
        {
            PointHelper.RequestAnimDict("anim@mp_point");
            if (config.GetValue<bool>("GENERAL", "HideWeapon", true))
                ped.SetPedCurrentWeaponVisible();
            ped.SetPedConfigFlag(PointHelper.PedConfigFlags.PointingFlag);
            ped.TaskMoveNetwork("task_mp_pointing", 0.5f, "anim@mp_point", 24);
            PointHelper.RemoveAnimDict("anim@mp_point");
        }
        public static void StopPointing()
        {
            Function.Call<bool>(Hash.REQUEST_TASK_MOVE_NETWORK_STATE_TRANSITION, (InputArgument)ped, (InputArgument)"Stop");
            if (!ped.IsInjured)
                ped.Task.ClearSecondary();
            ped.IsInVehicle();
            ped.SetPedConfigFlag(PointHelper.PedConfigFlags.PointingFlag);
            ped.Task.ClearSecondary();
        }







        public static void SportActivities()
        {
            if (Peeking.PeekingPosition != 0)
                return;
            OnKeyDownAlt();
            CheckPushUps();
            RestoreFatigue();
            Warnings();
        }




        private static void CheckPushUps()
        {
            Ped player = Game.Player.Character;
            if (PushUp == 1)
            {
                Function.Call(Hash.ENABLE_CLOWN_BLOOD_VFX, (InputArgument)true);
                Function.Call(Hash.CLEAR_PED_TASKS_IMMEDIATELY, (InputArgument)(Entity)player);
                LoadAndPlayEnterAnim();
                PushUp = 2;
                Script.Wait(3000);
                PlayStayAnim();
                ShowMessengeStart();
            }
            else if (PushUp == 3)
            {
                LoadAndPlayExitAnim();
                Function.Call(Hash.ENABLE_CLOWN_BLOOD_VFX, (InputArgument)false);
                Script.Wait(3000);
                PushUp = 0;
            }
            else if (PushUp == 4)
            {
                PlayPushUpAnim();
                Script.Wait(1100);
                PushUp = 2;
                PlayStayAnim();
            }
            else if (PushUp == 5)
            {
                PlayPushUpAnimFatigue();
                Script.Wait(1100);
                PushUp = 2;
                PlayStayAnimFatigue();
            }
            else
            {
                if (!player.IsDead)
                    return;
                PushUp = 0;
                Function.Call(Hash.ENABLE_CLOWN_BLOOD_VFX, (InputArgument)false);
            }
        }
        private static void LoadAndPlayEnterAnim()
        {
            Ped player = Game.Player.Character;
            player.Task.PlayAnimation("amb@world_human_push_ups@male@enter", "enter");
        }

        private static void LoadAndPlayExitAnim()
        {
            Ped player = Game.Player.Character;
            player.Task.PlayAnimation("amb@world_human_push_ups@male@exit", "exit", 8f, -1, AnimationFlags.None);
        }

        private static void PlayStayAnim()
        {
            Ped player = Game.Player.Character;

            player.Task.PlayAnimation("amb@world_human_push_ups@male@idle_a", "idle_a", 8f, -1, AnimationFlags.Loop);
        }

        private static void PlayStayAnimFatigue()
        {
            Ped player = Game.Player.Character;

            player.Task.PlayAnimation("amb@world_human_push_ups@male@idle_a", "idle_e", 8f, -1, AnimationFlags.Loop);
        }

        private static void PlayPushUpAnim()
        {
            Ped player = Game.Player.Character;

            player.Task.PlayAnimation("amb@world_human_push_ups@male@idle_a", "idle_d");
        }

        private static void PlayPushUpAnimFatigue()
        {
            Ped player = Game.Player.Character;

            player.Task.PlayAnimation("amb@world_human_push_ups@male@base", "base");
        }

        private static void ShowMessengeStart()
        {
            if (lang == 1)
                GTA.UI.Screen.ShowHelpText("Press ~INPUT_FRONTEND_X~ to do push-ups.");
            else
                GTA.UI.Screen.ShowHelpText("Нажимайте ~INPUT_FRONTEND_X~, чтобы отжиматься.");
        }

        private static void OnKeyDownAlt()
        {
            Ped player = Game.Player.Character;
            if (player.IsInVehicle())
                return;
            if (Function.Call<bool>(Hash.IS_CONTROL_PRESSED, (InputArgument)0, (InputArgument)KeyActiveA) && Function.Call<bool>(Hash.IS_CONTROL_PRESSED, (InputArgument)0, (InputArgument)KeyActiveB) && PushUp == 0 && (double)altPercantage >= 1.0)
                PushUp = 1;
            else if (Function.Call<bool>(Hash.IS_CONTROL_PRESSED, (InputArgument)0, (InputArgument)KeyActiveA) && Function.Call<bool>(Hash.IS_CONTROL_PRESSED, (InputArgument)0, (InputArgument)KeyActiveB) && PushUp == 2)
                PushUp = 3;
            else if (Function.Call<bool>(Hash.IS_CONTROL_PRESSED, (InputArgument)0, (InputArgument)KeySpace) && PushUp == 2 && (double)altPercantage > 0.0)
            {
                PushUp = 4;
                altPercantage -= 0.01f;
                SetStonks();
            }
            else if (Function.Call<bool>(Hash.IS_CONTROL_PRESSED, (InputArgument)0, (InputArgument)KeySpace) && PushUp == 2 && 0.0 >= (double)altPercantage)
            {
                PushUp = 5;
                player.Health -= 15;
            }
            else
            {
                if (!Function.Call<bool>(Hash.IS_CONTROL_PRESSED, (InputArgument)0, (InputArgument)KeyActiveA) || !Function.Call<bool>(Hash.IS_CONTROL_PRESSED, (InputArgument)0, (InputArgument)KeyActiveB) || PushUp != 0 || 1.0 <= (double)altPercantage)
                    return;
                ShowCancelled();
            }
        }

        private static void Warnings()
        {
            if (warning1 == 0 && 0.3 >= (double)altPercantage)
            {
                ShowWarning1();
                warning1 = 1;
            }
            else
            {
                if (warning2 != 0 || 0.0 < (double)altPercantage)
                    return;
                ShowWarning2();
                warning2 = 1;
            }
        }

        private static void SetStaminaForPlayer()
        {
            Model model1 = Game.Player.Character.Model;
            int hash1 = model1.Hash;
            model1 = new Model("player_zero");
            int hash2 = model1.Hash;
            if (hash1 == hash2)
            {
                StatAddInt("SP0_STRENGTH", 1);
            }
            else
            {
                Model model2 = Game.Player.Character.Model;
                int hash3 = model2.Hash;
                model2 = new Model("player_one");
                int hash4 = model2.Hash;
                if (hash3 == hash4)
                {
                    StatAddInt("SP1_STRENGTH", 1);
                }
                else
                {
                    Model model3 = Game.Player.Character.Model;
                    int hash5 = model3.Hash;
                    model3 = new Model("player_two");
                    int hash6 = model3.Hash;
                    if (hash5 != hash6)
                        return;
                    StatAddInt("SP2_STRENGTH", 1);
                }
            }
        }

        private static void RestoreFatigue()
        {
            if ((double)altPercantage == 1.0 || PushUp == 4)
                return;
            altPercantage += 0.0001f;
        }

        private static void ShowCancelled()
        {
            if (lang == 1)
                GTA.UI.Screen.ShowHelpText("The character does not want to do push-ups yet.");
            else
                GTA.UI.Screen.ShowHelpText("Персонаж не хочет заниматься в данный момент.");
        }

        private static void ShowWarning1()
        {
            if (lang == 1)
                GTA.UI.Screen.ShowHelpText("The character is tired. Take a break.");
            else
                GTA.UI.Screen.ShowHelpText("Персонаж начинает уставать. Сделайте перерыв.");
        }

        private static void ShowWarning2()
        {
            if (lang == 1)
                GTA.UI.Screen.ShowHelpText("The character is very tired and loses health.");
            else
                GTA.UI.Screen.ShowHelpText("Персонаж очень устал и начал терять здоровье.");
        }

        private static void SetStonks()
        {
            ++stonks;
            if (stonks < 20)
                return;
            SetStaminaForPlayer();
            stonks = 0;
        }

        private static void StatAddInt(string statName, int addValue)
        {
            float num1 = 0.0f;
            Function.Call(Hash.STAT_GET_FLOAT, (InputArgument)Game.GenerateHash(statName), (InputArgument)num1, (InputArgument)true);
            int num2 = (int)(num1 + 1f);
            Function.Call(Hash.STAT_SET_INT, (InputArgument)Game.GenerateHash(statName), (InputArgument)num2, (InputArgument)true);
        }





        public static void TheBirdOnKeyDown(object o, KeyEventArgs e)
        {
            Player GP = Game.Player;
            Ped player = Game.Player.Character;
            if (e.KeyCode != activationKey || !((Entity)fightingPed == (Entity)null) || flippingOff || !GP.IsAlive || !GP.CanStartMission || player.Weapons.Current.Hash != WeaponHash.Unarmed)
                return;
            flippingOff = true;
            Function.Call(Hash.PLAY_PED_AMBIENT_SPEECH_NATIVE, (InputArgument)player, (InputArgument)"GENERIC_FUCK_YOU", (InputArgument)"SPEECH_PARAMS_FORCE", (InputArgument)0);
            player.Task.PlayAnimation("mp_player_int_upperfinger", "mp_player_int_finger_02");
            Script.Wait(750);
            player.Task.PlayAnimation("mp_player_int_upperfinger", "mp_player_int_finger_02_exit");
            Entity targetedEntity = Game.Player.TargetedEntity;
            if (!IsPed(targetedEntity))
                return;
            Script.Wait(250);
            Ped ped = (Ped)targetedEntity;
            if (ped.PedType == PedType.Cop || ped.PedType == PedType.Swat || ped.PedType == PedType.Army)
            {
                if (GP.WantedLevel != 0)
                    return;
                GP.WantedLevel = 1;
            }
            else
            {
                if (ped.IsFleeing)
                    return;
                ped.Task.ClearAllImmediately();
                ped.AlwaysKeepTask = true;
                System.Random random = new System.Random();
                bool flag;
                if (ped.Gender == Gender.Male)
                {
                    switch (random.Next(4))
                    {
                        case 0:
                            ped.Weapons.Give(WeaponHash.Bat, 1, true, true);
                            break;
                        case 1:
                            ped.Weapons.Give(WeaponHash.SwitchBlade, 30, true, true);
                            break;
                        case 2:
                            ped.Weapons.Give(WeaponHash.GolfClub, 1, true, true);
                            break;
                    }
                    flag = true;
                }
                else
                    flag = random.Next(2) == 2;
                if (flag)
                {
                    fightingPed = ped;
                    fightingPed.IsPersistent = true;
                    fightingPed.Task.FightAgainst(player);
                    Function.Call(Hash.PLAY_PED_AMBIENT_SPEECH_NATIVE, (InputArgument)fightingPed, (InputArgument)"GENERIC_INSULT_MED", (InputArgument)"SPEECH_PARAMS_FORCE", (InputArgument)0);
                    fightingPedBlip = fightingPed.AddBlip();
                }
                else
                {
                    fleeingPed = ped;
                    fleeingPed.IsPersistent = true;
                    fleeingPed.Task.FleeFrom(player);
                    Function.Call(Hash.PLAY_PED_AMBIENT_SPEECH_NATIVE, (InputArgument)ped, (InputArgument)"GENERIC_SHOCKED_HIGH", (InputArgument)"SPEECH_PARAMS_FORCE", (InputArgument)0);
                }
            }
        }

        public static void TheBirdOnKeyUp(object o, KeyEventArgs e)
        {
            if (e.KeyCode != activationKey)
                return;
            flippingOff = false;
        }

        public static void TheBird()
        {
            Player GP = Game.Player;
            Ped player = Game.Player.Character;
            if ((Entity)fightingPed != (Entity)null && (!GP.IsAlive || !GP.CanStartMission || !fightingPed.IsAlive || !fightingPed.IsNearEntity((Entity)player, new Vector3(100f, 100f, 100f))))
            {
                fightingPed.Delete();
                fightingPed = (Ped)null;
                if (fightingPedBlip != (Blip)null)
                {
                    fightingPedBlip.Delete();
                    fightingPedBlip = (Blip)null;
                }
            }
            if (!((Entity)fleeingPed != (Entity)null) || GP.IsAlive && GP.CanStartMission && fleeingPed.IsAlive && fleeingPed.IsNearEntity((Entity)player, new Vector3(100f, 100f, 100f)))
                return;
            fleeingPed.Delete();
            fleeingPed = (Ped)null;
        }
        
        public static bool IsPed(this Entity entity)
        {
            return Function.Call<bool>(Hash.IS_ENTITY_A_PED, (InputArgument)entity);
        }
    }



}


    public static class PointHelper
    {
        public static void SetPedCurrentWeaponVisible(this Ped ped)
        {
            Function.Call(Hash.SET_PED_CURRENT_WEAPON_VISIBLE, new InputArgument[5]
            {
        (InputArgument) ped.Handle,
        (InputArgument) false,
        (InputArgument) true,
        (InputArgument) true,
        (InputArgument) true
            });
        }

        public static void SetPedConfigFlag(this Ped ped, PointHelper.PedConfigFlags flags)
        {
            Function.Call(Hash.SET_PED_CONFIG_FLAG, new InputArgument[3]
            {
        (InputArgument) ped.Handle,
        (InputArgument) (int) flags,
        (InputArgument) 1
            });
        }

        public static void TaskMoveNetwork(
          this Ped ped,
          string task,
          float multiplier,
          string anim,
          int flag)
        {
            Function.Call(Hash.TASK_MOVE_NETWORK_BY_NAME, new InputArgument[6]
            {
        (InputArgument) ped.Handle,
        (InputArgument) task,
        (InputArgument) multiplier,
        (InputArgument) false,
        (InputArgument) anim,
        (InputArgument) flag
            });
        }

        public static void UnkNative_0xD01015C7316AE176(this Ped ped, string p1)
        {
            Function.Call(Hash.REQUEST_TASK_MOVE_NETWORK_STATE_TRANSITION, new InputArgument[2]
            {
        (InputArgument) ped.Handle,
        (InputArgument) p1
            });
        }

        public static void RequestAnimDict(string value)
        {
            Function.Call(Hash.REQUEST_ANIM_DICT, new InputArgument[1]
            {
        (InputArgument) value
            });
            DateTime t2 = DateTime.UtcNow + new TimeSpan(0, 0, 0, 0, 1000);
            do
            {
                if (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, new InputArgument[1]
                {
          (InputArgument) value
                }))
                    Script.Yield();
                else
                    goto label_4;
            }
            while (DateTime.Compare(DateTime.UtcNow, t2) < 0);
            return;
        label_4:;
        }

        public static void RemoveAnimDict(string value)
        {
            Function.Call(Hash.REMOVE_ANIM_DICT, new InputArgument[1]
            {
        (InputArgument) value
            });
        }

        public static bool UnkNative_0x921CE12C489C4C41(this Ped ped)
        {
            return Function.Call<bool>(Hash.IS_TASK_MOVE_NETWORK_ACTIVE, new InputArgument[1]
            {
        (InputArgument) ped.Handle
            });
        }

        public static void UnkNative_0xD5BB4025AE449A4E(this Ped ped, string p1, float p2)
        {
            Function.Call(Hash.SET_TASK_MOVE_NETWORK_SIGNAL_FLOAT, new InputArgument[3]
            {
        (InputArgument) ped,
        (InputArgument) p1,
        (InputArgument) p2
            });
        }

        public static void UnkNative_0xB0A6CFD2C69C1088(this Ped ped, string p1, int p2)
        {
            Function.Call(Hash.SET_TASK_MOVE_NETWORK_SIGNAL_BOOL, new InputArgument[3]
            {
        (InputArgument) ped,
        (InputArgument) p1,
        (InputArgument) p2
            });
        }

        public static int UnkNative_0xEE778F8C7E1142E2()
        {
            return Function.Call<int>(Hash.GET_CAM_VIEW_MODE_FOR_CONTEXT, new InputArgument[1]
            {
        (InputArgument) Function.Call<int>(Hash.GET_CAM_ACTIVE_VIEW_MODE_CONTEXT, new InputArgument[0])
            });
        }

        public static bool IsPlayerFreeAiming(this Player player)
        {
            return Function.Call<bool>(Hash.IS_PLAYER_FREE_AIMING, new InputArgument[1]
            {
        (InputArgument) player
            });
        }

        public enum PedConfigFlags
        {
            PED_FLAG_CAN_FLY_THRU_WINDSCREEN = 32, // 0x00000020
            PED_FLAG_DIES_BY_RAGDOLL = 33, // 0x00000021
            PointingFlag = 36, // 0x00000024
            PED_FLAG_NO_COLLISION = 52, // 0x00000034
            _PED_FLAG_IS_SHOOTING = 58, // 0x0000003A
            _PED_FLAG_IS_ON_GROUND = 60, // 0x0000003C
            PED_FLAG_NO_COLLIDE = 62, // 0x0000003E
            PED_WAS_KILLED_BY_TAKEDOWN = 70, // 0x00000046
            PED_FLAG_DEAD = 71, // 0x00000047
            PED_FLAG_IS_SNIPER_SCOPE_ACTIVE = 72, // 0x00000048
            PED_FLAG_SUPER_DEAD = 73, // 0x00000049
            _PED_FLAG_IS_IN_AIR = 76, // 0x0000004C
            PED_FLAG_IS_AIMING = 78, // 0x0000004E
            PED_FLAG_DRUNK = 100, // 0x00000064
            _PED_FLAG_IS_NOT_RAGDOLL_AND_NOT_PLAYING_ANIM = 104, // 0x00000068
            PED_FLAG_NO_PLAYER_MELEE = 122, // 0x0000007A
            PED_FLAG_NM_MESSAGE_466 = 125, // 0x0000007D
            PED_FLAG_INJURED_LIMP = 166, // 0x000000A6
            PED_FLAG_INJURED_LIMP_2 = 170, // 0x000000AA
            PED_FLAG_INJURED_DOWN = 187, // 0x000000BB
            PED_FLAG_SHRINK = 223, // 0x000000DF
            PED_FLAG_MELEE_COMBAT = 224, // 0x000000E0
            _PED_FLAG_IS_ON_STAIRS = 253, // 0x000000FD
            _PED_FLAG_HAS_ONE_LEG_ON_GROUND = 276, // 0x00000114
            PED_FLAG_NO_WRITHE = 281, // 0x00000119
            PED_FLAG_FREEZE = 292, // 0x00000124
            PED_FLAG_IS_STILL = 301, // 0x0000012D
            PED_FLAG_NO_PED_MELEE = 314, // 0x0000013A
            _PED_SWITCHING_WEAPON = 331, // 0x0000014B
            PED_FLAG_ALPHA = 410, // 0x0000019A
        }


    }


