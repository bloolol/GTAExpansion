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
    internal class Sitting
    {
        public static int SittingTaskScriptStatus = -1;
        private static List<Model> SeatModels = new List<Model>()
    {
      (Model) (-1631057904),
      (Model) (-171943901),
      (Model) (-628719744),
      (Model)(-403891623),
      (Model) 437354449,
      (Model) 291348133,
      (Model) 146905321,
      (Model)(-741944541),
      (Model) (-628719744),
      (Model)(-1062810675),
      (Model)(-1215681419),
      (Model)(2037887057),
      (Model)(-763859088),
      (Model)(-1317098115),
      (Model)(-71417349),
      (Model)(1290593659),
      (Model)(-70627249),
      (Model)(307625467),
      (Model)(-1838046182),
      (Model)(1544445682),
      (Model)(-1461986002),
      (Model)(39200959),
      (Model)(836224685),
      (Model)(-157036474),
      (Model)(376180694),
      (Model)(-373650829),
      (Model)(-67162372),
      (Model)(-1063831511),
      (Model)(1285701428),
      (Model)(1623746432),
      (Model)(167066071),
      (Model)(28672923),
      (Model)(-293380809),
      (Model)(-591349326),
      (Model)(1355718178),
      (Model)(-294499241),
      (Model)(-1320300017),
      (Model)(-1005619310),
      (Model)(-1175488618),
      (Model)(1787607276),
      (Model)(-1761659350),
      (Model)(-1498352975),
      (Model)(-2024837020),
      (Model)(2017293393),
      (Model)(2030873292),
      (Model)(1523123209),
      (Model)(47332588),
      (Model)(525667351),
      (Model)(764848282),
      (Model)(867556671),
      (Model)(1037469683),
      (Model)(1593135630),
      (Model)(1181479993),
      (Model)(-99500382),
      (Model)(-1190156817),
      (Model)(-425962029),
      (Model)(2040839490),
      (Model)(1805980844),
      (Model)(1975077032),
      (Model)(1071807406),






    };
        private static int SittingAnimIndex;
        private static Vector3 SeatEntryCoords;
        private static float SitAttachOffsetZ;
        private static float SitAttachOffsetY = 0.0f;
        private static float SitAttachOffsetX;
        private static Prop Seat;


        public static void Core()
        {
            if (Game.IsCutsceneActive)
                return;
            Ped Player = Game.Player.Character;
            if (Player.IsSittingInVehicle())
                return;
            Prop[] nearbyProps = World.GetNearbyProps(Player.Position, 4f);
            for (int index = 0; index < nearbyProps.Length; ++index)
            {
                if (SittingTaskScriptStatus == -1 && !Player.IsInVehicle() && Game.Player.WantedLevel == 0 && SeatModels.Contains(nearbyProps[index].Model) && (double)Player.Position.DistanceTo(nearbyProps[index].Position) <= 1.4)
                {
                    Utils.DisplayHelpTextThisFrame("Press ~INPUT_CONTEXT~ to sit down.");
                    if (Game.IsControlJustPressed(Control.Context))
                    {
                        Seat = nearbyProps[index];
                        SittingTaskScriptStatus = 0;
                    }
                }
            }
            switch (SittingTaskScriptStatus)
            {
                case 0:
                    SeatEntryCoords = Seat.Position + Seat.ForwardVector * -0.9f;
                    Function.Call(Hash.TASK_GO_STRAIGHT_TO_COORD, new InputArgument[8]
                    {
            (InputArgument) Player,
            (InputArgument) SeatEntryCoords.X,
            (InputArgument) SeatEntryCoords.Y,
            (InputArgument) SeatEntryCoords.Z,
            (InputArgument) 1.0,
            (InputArgument) 20000,
            (InputArgument) (Seat.Heading - 180f),
            (InputArgument) 0.1
                    });
                    SittingTaskScriptStatus = 1;
                    break;
                case 1:
                    if (Function.Call<bool>(Hash.IS_ENTITY_AT_COORD, new InputArgument[10]
                    {
            (InputArgument) Player,
            (InputArgument) SeatEntryCoords.X,
            (InputArgument) SeatEntryCoords.Y,
            (InputArgument) SeatEntryCoords.Z,
            (InputArgument) 2.0,
            (InputArgument) 2.0,
            (InputArgument) 2.0,
            (InputArgument) 0,
            (InputArgument) 1,
            (InputArgument) 0
                    }))
                    {
                        Script.Wait(2000);
                        Player.Heading = Seat.Heading - 180f;
                        Player.TaskPlayAnim("amb@prop_human_seat_chair@male@generic@enter", "enter_forward", -1);
                        SittingTaskScriptStatus = 2;
                        break;
                    }
                    break;
                case 2:
                    switch (Seat.Model.Hash.ToString())
                    {
                        case "-1631057904":
                            SitAttachOffsetZ = 0.48f;
                            break;
                        case "-171943901":
                            SitAttachOffsetZ = 0.04f;
                            break;
                        case "-403891623": //prop_bench_08
                            SitAttachOffsetZ = 0.5f;


                            SitAttachOffsetX = 0.5f;
                            break;
                        case "-741944541":
                            SitAttachOffsetZ = 0.5f;
                            break;
                        case "146905321":
                            SitAttachOffsetZ = 0.5f;
                            break;
                        case "1805980844":
                            SitAttachOffsetZ = 0.5f;
                            break;
                        case "291348133":
                            SitAttachOffsetZ = 0.05f;
                            break;
                        case "437354449":
                            SitAttachOffsetZ = 0.5f;
                            break;
                        case "-1190156817":
                            SitAttachOffsetZ = 0.9f;
                            SitAttachOffsetY = .2f;
                            SitAttachOffsetX = 0.0f;
                            break;// stool kitchen
                        case "2040839490":
                            SitAttachOffsetZ = 0.0f;
                            SitAttachOffsetY = 0.0f;
                            SitAttachOffsetX = 0.0f;
                            break;
                        case "1975077032":
                            SitAttachOffsetY = -0.15f;
                            SitAttachOffsetZ = 0.5f;
                            break;
                        case "1071807406":
                            SitAttachOffsetY = 0.04f;
                            SitAttachOffsetZ = 0.1f;
                            break;
                        case "-628719744":
                            SitAttachOffsetZ = .48f;
                            break;
                        case "1037469683":
                            SitAttachOffsetZ = .40f;
                            break;
                        case "-1062810675":
                            SitAttachOffsetZ = .46f;
                            SitAttachOffsetY = .1f;
                            break;
                        case "-1498352975":
                            SitAttachOffsetZ = 0.49f;
                            SitAttachOffsetY = -0.95f;
                            break;
                        case "-1761659350":
                            SitAttachOffsetZ = .52f;
                            break;
                        default:
                            SitAttachOffsetZ = 0.2f;
                            SitAttachOffsetY = 0.0f;
                            SitAttachOffsetX = 0.0f;

                            break;
                    }
                    Script.Wait(1000);
                    Player.AttachTo((Entity)Seat, new Vector3(SitAttachOffsetX, SitAttachOffsetY, SitAttachOffsetZ), new Vector3(0.0f, 0.0f, -180f));
                    SittingTaskScriptStatus = 3;
                    break;
                case 3:
                    Script.Wait(500);
                    Player.TaskPlayAnimLoop("amb@prop_human_seat_chair@male@generic@base", "base", -1);
                    SittingTaskScriptStatus = 4;
                    break;
            }
            if (SittingTaskScriptStatus != 4)
                return;
            Utils.DisplayHelpTextThisFrame("Press ~INPUT_COVER~ to cycle animations.~n~Press ~INPUT_CONTEXT~ to get up.");
            if (Game.IsControlJustPressed(Control.Context))
            {
                Player.TaskPlayAnim("amb@prop_human_seat_chair@male@generic@exit", "exit_forward", -1);
                Script.Wait(800);
                Player.Detach();
                SittingAnimIndex = 0;
                SittingTaskScriptStatus = -1;
            }
            if (Game.IsControlJustPressed(Control.Cover))
            {
                ++SittingAnimIndex;
                if (SittingAnimIndex == 5)
                    SittingAnimIndex = 0;
                switch (SittingAnimIndex)
                {
                    case 0:
                        Player.TaskPlayAnimLoop("amb@prop_human_seat_chair@male@generic@base", "base", -1);
                        break;
                    case 1:
                        Player.TaskPlayAnimLoop("amb@prop_human_seat_chair@male@left_elbow_on_knee@base", "base", -1);
                        break;
                    case 2:
                        Player.TaskPlayAnimLoop("amb@prop_human_seat_chair@male@right_foot_out@base", "base", -1);
                        break;
                    case 3:
                        Player.TaskPlayAnimLoop("amb@prop_human_seat_chair@male@recline_b@base_b", "base_b", -1);
                        break;
                    case 4:
                        Player.TaskPlayAnimLoop("amb@prop_human_seat_chair@male@elbows_on_knees@base", "base", -1);
                        break;
                }
            }
            if (!Game.Player.IsDead && !Player.IsRagdoll)
                return;
            Player.Detach();
            SittingAnimIndex = 0;
            SittingTaskScriptStatus = -1;

        }


    }
    public static class Utils
    {
        public static void DisplayHelpTextThisFrame(string text)
        {
            Function.Call(Hash.BEGIN_TEXT_COMMAND_DISPLAY_HELP, new InputArgument[1]
            {
        (InputArgument) "STRING"
            });
            Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, new InputArgument[1]
            {
        (InputArgument) text
            });
            Function.Call(Hash.END_TEXT_COMMAND_DISPLAY_HELP, new InputArgument[4]
            {
        (InputArgument) 0,
        (InputArgument) 0,
        (InputArgument) 1,
        (InputArgument)(-1)
            });
        }

        public static void TaskPlayAnim(this Ped ped, string animDict, string animFile, int duration)
        {
            Function.Call(Hash.REQUEST_ANIM_DICT, new InputArgument[1]
            {
        (InputArgument) animDict
            });
            DateTime dateTime = DateTime.Now + new TimeSpan(0, 0, 0, 0, 1000);
            do
            {
                if (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, new InputArgument[1]
                {
          (InputArgument) animDict
                }))
                    Script.Yield();
                else
                    goto label_4;
            }
            while (!(DateTime.Now >= dateTime));
            return;
        label_4:
            Function.Call(Hash.TASK_PLAY_ANIM, new InputArgument[11]
            {
        (InputArgument) ped,
        (InputArgument) animDict,
        (InputArgument) animFile,
        (InputArgument) 8f,
        (InputArgument)(-4f),
        (InputArgument) duration,
        (InputArgument) 8,
        (InputArgument) 0.0f,
        (InputArgument) false,
        (InputArgument) false,
        (InputArgument) false
            });
        }

        public static void TaskPlayAnimLoop(
          this Ped ped,
          string animDict,
          string animFile,
          int duration)
        {
            Function.Call(Hash.REQUEST_ANIM_DICT, new InputArgument[1]
            {
        (InputArgument) animDict
            });
            DateTime dateTime = DateTime.Now + new TimeSpan(0, 0, 0, 0, 1000);
            do
            {
                if (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, new InputArgument[1]
                {
          (InputArgument) animDict
                }))
                    Script.Yield();
                else
                    goto label_4;
            }
            while (!(DateTime.Now >= dateTime));
            return;
        label_4:
            Function.Call(Hash.TASK_PLAY_ANIM, new InputArgument[11]
            {
        (InputArgument) ped,
        (InputArgument) animDict,
        (InputArgument) animFile,
        (InputArgument) 8f,
        (InputArgument)(-4f),
        (InputArgument) duration,
        (InputArgument) 9,
        (InputArgument) 0.0f,
        (InputArgument) false,
        (InputArgument) false,
        (InputArgument) false
            });
        }

        public static void TaskPlayAnimUpperBody(
          this Ped ped,
          string animDict,
          string animFile,
          int duration,
          bool loop)
        {
            Function.Call(Hash.REQUEST_ANIM_DICT, new InputArgument[1]
            {
        (InputArgument) animDict
            });
            DateTime dateTime = DateTime.Now + new TimeSpan(0, 0, 0, 0, 1000);
            do
            {
                if (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, new InputArgument[1]
                {
          (InputArgument) animDict
                }))
                    Script.Yield();
                else
                    goto label_4;
            }
            while (!(DateTime.Now >= dateTime));
            return;
        label_4:
            if (!loop)
                Function.Call(Hash.TASK_PLAY_ANIM, new InputArgument[11]
                {
          (InputArgument) ped,
          (InputArgument) animDict,
          (InputArgument) animFile,
          (InputArgument) 8f,
          (InputArgument)(-4f),
          (InputArgument) duration,
          (InputArgument) 48,
          (InputArgument) 0.0f,
          (InputArgument) false,
          (InputArgument) false,
          (InputArgument) false
                });
            else
                Function.Call(Hash.TASK_PLAY_ANIM, new InputArgument[11]
                {
          (InputArgument) ped,
          (InputArgument) animDict,
          (InputArgument) animFile,
          (InputArgument) 8f,
          (InputArgument)(-4f),
          (InputArgument) duration,
          (InputArgument) 49,
          (InputArgument) 0.0f,
          (InputArgument) false,
          (InputArgument) false,
          (InputArgument) false
                });
        }

        public static double GetEntityAnimCurrentTime(this Ped ped, string animDict, string animFile)
        {
            return Function.Call<double>(Hash.GET_ENTITY_ANIM_CURRENT_TIME, new InputArgument[3]
            {
        (InputArgument) ped,
        (InputArgument) animDict,
        (InputArgument) animFile
            });
        }

        public static int GetRandomIntInRange(int min, int max) => new Random().Next(min, max + 1);
    }
}
