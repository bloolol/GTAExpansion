using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;
using System;
using System.Windows.Forms;


namespace GTAExpansion
{
    public class Peeking : Script
    {
        public static int PeekingPosition;
        private bool enable;
        private static Camera cam = (Camera)null;
        private Camera SniperCam = (Camera)null;
        private static int stance = 0;
        private static int lastTickTime;
        private static bool CamDidHit;
        private static bool GameplayCameraDidHit;
        private static int didhit = 0;
        private static bool playerAlpha;
        private static int opacityTick;
        private static bool alpha;
        private static bool backalpha;
        private static int opacity = (int)byte.MaxValue;
        private static float startLerpPos;
        private static float startLerpRot;
        private static float reversLerpPos;
        private static float reversLerpRot;
        private static float sLerpPos;
        private static float sLerpRot;
        private static float rLerpPos;
        private static float rLerpRot;
        private static bool useScope;
        private static bool endLerpRot;

        public Peeking()
        {
            if (Game.IsPaused)
                return;
            //this.Tick += new EventHandler(this.onTick);
            //this.KeyDown += new KeyEventHandler(this.onKeyDown);
            //this.KeyUp += new KeyEventHandler(this.onKeyUp);
       //     cam = (Camera)null;
         //   this.SniperCam = (Camera)null;
           // didhit = 0;
           // opacity = (int)byte.MaxValue;
        }

        private void onTick(object sender, EventArgs e)
        {
            if (PlayerActions.PushUp != 0)
            Main();
        }

        private static float fCameraPositionX()
        {
            float num = 0.0f;
            switch (Function.Call<int>(Hash.GET_FOLLOW_PED_CAM_VIEW_MODE))
            {
                case 0:
                    return PeekingPosition == 1 ? 0.31f : -0.31f;
                case 1:
                    return PeekingPosition == 1 ? 0.45f : -0.45f;
                case 2:
                    return PeekingPosition == 1 ? 0.55f : -0.55f;
                case 4:
                    return PeekingPosition == 1 ? 0.19f : -0.19f;
                default:
                    return num;
            }
        }

        private static float fCameraRotationY()
        {
            float num = 0.0f;
            switch (Function.Call<int>(Hash.GET_FOLLOW_PED_CAM_VIEW_MODE))
            {
                case 0:
                    return PeekingPosition == 1 ? 10f : -10f;
                case 1:
                    return PeekingPosition == 1 ? 10f : -10f;
                case 2:
                    return PeekingPosition == 1 ? 10f : -10f;
                case 4:
                    return PeekingPosition == 1 ? 10f : -10f;
                default:
                    return num;
            }
        }
        public static void Main()
        {
            Ped Player = Game.Player.Character;
            if (Player.IsDead && cam != (Camera)null && World.RenderingCamera == cam)
            {
                Player = Game.Player.Character;
                World.RenderingCamera = (Camera)null;
                PeekingPosition = 0;
                cam.Delete();
                // this.cam = (Camera)null;

            }
            shiftkeymodifier();
            if (Configuration.ControllerEnable)
            {
                if (Game.IsControlPressed(Configuration.Controller_PeekingRight) && !Player.IsAnimPlay("weapons@misc@digi_scanner", "walk_additive_right"))
                {
                    Player.Task.PlayAnimation("weapons@misc@digi_scanner", "walk_additive_right", 8f, -8f, -1, AnimationFlags.StayInEndFrame | AnimationFlags.Secondary | AnimationFlags.Additive, 0.0f);
                    PeekingPosition = 1;
                    stance = 1;
                }
                if (Game.IsControlPressed(Configuration.Controller_PeekingLeft) && !Player.IsAnimPlay("weapons@misc@digi_scanner", "walk_additive_left"))
                {
                    Player.Task.PlayAnimation("weapons@misc@digi_scanner", "walk_additive_left", 8f, -8f, -1, AnimationFlags.StayInEndFrame | AnimationFlags.Secondary | AnimationFlags.Additive, 0.0f);
                    PeekingPosition = 2;
                    stance = 1;
                }
                if (Game.IsControlJustReleased(Configuration.Controller_PeekingRight) && Player.IsAnimPlay("weapons@misc@digi_scanner", "walk_additive_right") && PeekingPosition == 1)
                {
                    Player.Task.ClearSecondary();
                    stance = 4;
                }
                if (Game.IsControlJustReleased(Configuration.Controller_PeekingLeft) && Player.IsAnimPlay("weapons@misc@digi_scanner", "walk_additive_left") && PeekingPosition == 2)
                {
                    Player.Task.ClearSecondary();
                    stance = 4;
                }
            }
            if (useScope && !Player.IsAiming)
            {
                Function.Call(Hash.CLEAR_TIMECYCLE_MODIFIER);
                Player.IsVisible = true;
                useScope = false;
            }
            if (stance != 0 && cam != (Camera)null)
            {
                if (PeekingPosition == 2)
                {
                    if ((stance == 2 || stance == 3) && Player.IsAiming && Function.Call<int>(Hash.GET_FOLLOW_PED_CAM_VIEW_MODE) == 1 && !playerAlpha)
                    {
                        opacity = Player.Opacity;
                        opacityTick = Environment.TickCount;
                        alpha = true;
                        playerAlpha = true;
                        backalpha = false;
                    }
                    if (alpha && (int)Utilits.LerpTime((float)opacity, 125f, opacityTick, 33f) == 125)
                    {
                        opacityTick = Environment.TickCount;
                        alpha = false;
                    }
                }
                if (((stance == 5 && Function.Call<int>(Hash.GET_FOLLOW_PED_CAM_VIEW_MODE) == 1 || stance == 3 && Function.Call<int>(Hash.GET_FOLLOW_PED_CAM_VIEW_MODE) != 1) && PeekingPosition == 2 || PeekingPosition == 1 || (double)startLerpPos == 0.0 || !Player.IsAiming) && playerAlpha && !backalpha)
                {
                    opacity = Player.Opacity;
                    opacityTick = Environment.TickCount;
                    alpha = false;
                    backalpha = true;
                }
                if (!alpha && playerAlpha && backalpha)
                {
                    Player.Opacity = (int)Utilits.LerpTime((float)opacity, (float)byte.MaxValue, opacityTick, 33f);
                    if ((int)Utilits.LerpTime((float)opacity, (float)byte.MaxValue, opacityTick, 33f) == (int)byte.MaxValue)
                    {
                        opacityTick = Environment.TickCount;
                        alpha = false;
                        backalpha = false;
                        playerAlpha = false;
                    }
                }
                if (stance >= 1 && stance < 6 && PeekingPosition != 0)
                {
                    (ShapeTestStatus, ShapeTestResult) result = ShapeTest.StartTestCapsule(Player.Position, cam.GetOffsetPosition(stance == 2 ? new Vector3(Utilits.LerpTime(0.0f, fCameraPositionX(), lastTickTime, 33f), 0.0f, 0.0f) : (stance == 3 || stance == 5 ? new Vector3(fCameraPositionX(), 0.0f, 0.0f) : Vector3.Zero)), 0.2f, IntersectFlags.Everything, (Entity)Player).GetResult();
                    CamDidHit = result.Item2.DidHit;
                    result = ShapeTest.StartTestCapsule(Player.Position, GameplayCamera.GetOffsetPosition(new Vector3(fCameraPositionX(), 0.0f, 0.0f)), 0.2f, IntersectFlags.Everything, (Entity)Player).GetResult();
                    GameplayCameraDidHit = result.Item2.DidHit;
                    if (Player.IsAiming && Player.Weapons.Current.Group != WeaponGroup.Unarmed && Player.Weapons.Current.Group != WeaponGroup.Melee && Player.Weapons.Current.Group != WeaponGroup.FireExtinguisher && Player.Weapons.Current.Group != WeaponGroup.PetrolCan && Player.Weapons.Current.Group != WeaponGroup.DigiScanner)
                        Hud.ShowComponentThisFrame(HudComponent.Reticle);
                    if (Player.IsAiming && Player.Weapons.Current.Group == WeaponGroup.Sniper && !useScope)
                    {
                        Function.Call(Hash.SET_TIMECYCLE_MODIFIER, (InputArgument)"Sniper");
                        cam.FarDepthOfField = Function.Call<float>(Hash.GET_FINAL_RENDERED_CAM_FAR_DOF);
                        cam.NearDepthOfField = Function.Call<float>(Hash.GET_FINAL_RENDERED_CAM_NEAR_DOF);
                        cam.FarClip = Function.Call<float>(Hash.GET_FINAL_RENDERED_CAM_FAR_CLIP);
                        cam.NearClip = Function.Call<float>(Hash.GET_FINAL_RENDERED_CAM_NEAR_CLIP);
                        cam.MotionBlurStrength = Function.Call<float>(Hash.GET_FINAL_RENDERED_CAM_MOTION_BLUR_STRENGTH);
                        Player.IsVisible = false;
                        useScope = true;
                    }
                }
            }
            switch (stance)
            {
                case 1:
                    if (cam == (Camera)null && (PeekingPosition == 1 || PeekingPosition == 2))
                    {
                        rLerpPos = (double)reversLerpPos == 0.0 ? 0.0f : reversLerpPos;
                        rLerpRot = (double)reversLerpRot == 0.0 ? 0.0f : reversLerpRot;
                        GameplayCamera.GetOffsetPosition(new Vector3(0.0f, 0.0f, 0.0f));
                        Vector3 vector3 = GameplayCamera.Rotation + new Vector3(0.0f, 30f, 0.0f);
                        cam = World.CreateCamera(GameplayCamera.GetOffsetPosition(new Vector3(0.0f, 0.0f, 0.0f)), GameplayCamera.Rotation, GameplayCamera.FieldOfView);
                        World.RenderingCamera = cam;
                        lastTickTime = Environment.TickCount;
                        if (didhit != 0)
                            didhit = 0;
                        stance = 2;
                        break;
                    }
                    if (!(cam != (Camera)null) || PeekingPosition != 1 && PeekingPosition != 2)
                        break;
                    rLerpPos = (double)reversLerpPos == 0.0 ? 0.0f : reversLerpPos;
                    rLerpRot = (double)reversLerpRot == 0.0 ? 0.0f : reversLerpRot;
                    didhit = !CamDidHit && !GameplayCameraDidHit || CamDidHit && !GameplayCameraDidHit || !CamDidHit && GameplayCameraDidHit ? 1 : 2;
                    cam.Position = GameplayCamera.GetOffsetPosition(new Vector3((double)reversLerpPos != 0.0 || didhit == 1 ? reversLerpPos : 0.0f, 0.0f, 0.0f));
                    cam.Rotation = GameplayCamera.Rotation + new Vector3(0.0f, (double)reversLerpRot == 0.0 ? 0.0f : reversLerpRot, 0.0f);
                    lastTickTime = Environment.TickCount;
                    if (didhit != 0)
                        didhit = 0;
                    stance = 2;
                    break;
                case 2:
                    didhit = !CamDidHit && !GameplayCameraDidHit || CamDidHit && !GameplayCameraDidHit || !CamDidHit && GameplayCameraDidHit ? 1 : 2;
                    startLerpPos = Utilits.LerpTime(rLerpPos, fCameraPositionX(), lastTickTime, 33f);
                    startLerpRot = Utilits.LerpTime(rLerpRot, fCameraRotationY(), lastTickTime, 33f);
                    bool flag1 = (double)startLerpPos == (double)fCameraPositionX();
                    bool flag2 = (double)startLerpRot == (double)fCameraRotationY();
                    Vector3 offset1 = new Vector3(didhit == 1 ? startLerpPos : 0.0f, 0.0f, 0.0f);
                    Vector3 vector3_1 = new Vector3(0.0f, startLerpRot, 0.0f);
                    cam.Position = GameplayCamera.GetOffsetPosition(offset1);
                    cam.Rotation = GameplayCamera.Rotation + vector3_1;
                    if (flag1 && didhit == 1)
                    {
                        lastTickTime = Environment.TickCount;
                        didhit = 0;
                        endLerpRot = false;
                        stance = 3;
                        break;
                    }
                    if (flag1 || didhit != 2)
                        break;
                    startLerpPos = 0.0f;
                    endLerpRot = true;
                    didhit = 0;
                    stance = 3;
                    break;
                case 3:
                    if (PeekingPosition != 0)
                    {
                        if (endLerpRot)
                        {
                            float y = Utilits.LerpTime(startLerpRot, fCameraRotationY(), lastTickTime, 33f);
                            cam.Rotation = GameplayCamera.Rotation + new Vector3(0.0f, y, 0.0f);
                            if ((double)y == (double)fCameraRotationY())
                            {
                                lastTickTime = Environment.TickCount;
                                endLerpRot = false;
                            }
                        }
                        if (!endLerpRot)
                        {
                            startLerpPos = !CamDidHit || !GameplayCameraDidHit ? fCameraPositionX() : 0.0f;
                            startLerpRot = fCameraRotationY();
                            cam.Rotation = GameplayCamera.Rotation + CameraRotationTranslation();
                        }
                        Vector3 offset2 = !CamDidHit || !GameplayCameraDidHit ? new Vector3(fCameraPositionX(), 0.0f, 0.0f) : Vector3.Zero;
                        Function.Call(Hash.FORCE_ALL_HEADING_VALUES_TO_ALIGN, (InputArgument)(Entity)Player);
                        Function.Call(Hash.SET_CAM_AFFECTS_AIMING, (InputArgument)cam, (InputArgument)true);
                        Function.Call(Hash.SET_CAM_CONTROLS_MINI_MAP_HEADING, (InputArgument)cam, (InputArgument)true);
                        cam.Position = GameplayCamera.GetOffsetPosition(offset2);
                        break;
                    }
                    if (PeekingPosition != 0)
                        break;
                    World.RenderingCamera = (Camera)null;
                    cam.Delete();
                    cam = (Camera)null;
                    stance = 0;
                    break;
                case 4:
                    lastTickTime = Environment.TickCount;
                    sLerpPos = (double)startLerpPos == (double)fCameraPositionX() ? fCameraPositionX() : startLerpPos;
                    sLerpRot = (double)startLerpRot == (double)fCameraRotationY() ? fCameraRotationY() : startLerpRot;
                    stance = 5;
                    break;
                case 5:
                    if (didhit == 0)
                        didhit = !CamDidHit && !GameplayCameraDidHit || CamDidHit && !GameplayCameraDidHit || !CamDidHit && GameplayCameraDidHit ? 1 : 2;
                    reversLerpPos = Utilits.LerpTime(sLerpPos, 0.0f, lastTickTime, 33f);
                    reversLerpRot = Utilits.LerpTime(sLerpRot, 0.0f, lastTickTime, 33f);
                    bool flag3 = (double)reversLerpPos == 0.0;
                    bool flag4 = (double)reversLerpRot == 0.0;
                    Vector3 offset3 = didhit == 1 ? new Vector3(reversLerpPos, 0.0f, 0.0f) : Vector3.Zero;
                    Vector3 vector3_2 = new Vector3(0.0f, reversLerpRot, 0.0f);
                    cam.Position = GameplayCamera.GetOffsetPosition(offset3);
                    cam.Rotation = GameplayCamera.Rotation + vector3_2;
                    if ((!flag3 || didhit != 1) && (!flag4 || didhit != 2))
                        break;
                    didhit = 0;
                    lastTickTime = Environment.TickCount;
                    stance = 6;
                    break;
                case 6:
                    World.RenderingCamera = (Camera)null;
                    cam.Delete();
                    cam = (Camera)null;
                    stance = 0;
                    startLerpPos = 0.0f;
                    startLerpRot = 0.0f;
                    PeekingPosition = 0;
                    break;
            }

        }

        

        public static void onKeyUp(object sender, KeyEventArgs e)
        {
            if (PlayerActions.PushUp != 0)
                return;
            Ped Player = Game.Player.Character;
            if (e.KeyCode == Configuration.Key_PeekingRight && Player.IsAnimPlay("weapons@misc@digi_scanner", "walk_additive_right") && PeekingPosition == 1)
            {
                Player.Task.ClearSecondary();
                stance = 4;
            }
            if (e.KeyCode != Configuration.Key_PeekingLeft || !Player.IsAnimPlay("weapons@misc@digi_scanner", "walk_additive_left") || PeekingPosition != 2)
                return;
            Player.Task.ClearSecondary();
            stance = 4;
        }

        public static void onKeyDown(object sender, KeyEventArgs e)
        {
            if (PlayerActions.PushUp != 0)
                return;
            Ped Player = Game.Player.Character;
            if (Player.IsGoingIntoCover || Player.IsInCover || Player.IsAimingFromCover || Configuration.ControllerEnable || !Game.IsControlPressed(GTA.Control.Sprint) || ShoulderCameraSwitch.ShoulderCameraActive || Player.IsRunning || Player.IsSprinting || Player.IsDead || Player.IsCuffed || Player.IsDiving || Player.IsFalling || Player.IsInVehicle())
                return;
            if (e.KeyCode == Configuration.Key_PeekingRight && !Player.IsAnimPlay("weapons@misc@digi_scanner", "walk_additive_right"))
            {
                if (PeekingPosition == 2)
                    return;
                Player.Task.PlayAnimation("weapons@misc@digi_scanner", "walk_additive_right", 8f, -8f, -1, AnimationFlags.StayInEndFrame | AnimationFlags.Secondary | AnimationFlags.Additive, 0.0f);
                PeekingPosition = 1;
                stance = 1;
            }
            if (e.KeyCode == Configuration.Key_PeekingLeft && !Player.IsAnimPlay("weapons@misc@digi_scanner", "walk_additive_left") && PeekingPosition != 1)
            {
                Player.Task.PlayAnimation("weapons@misc@digi_scanner", "walk_additive_left", 8f, -8f, -1, AnimationFlags.StayInEndFrame | AnimationFlags.Secondary | AnimationFlags.Additive, 0.0f);
                PeekingPosition = 2;
                stance = 1;
            }
        }

        private static void shiftkeymodifier()
        {
            Ped Player = Game.Player.Character;
            if (!Game.IsControlPressed(GTA.Control.Sprint) || Player.IsInVehicle())
                return;
            Game.DisableControlThisFrame(GTA.Control.Talk);
            Game.DisableControlThisFrame(GTA.Control.Cover);
            if (PeekingPosition == 1 || PeekingPosition == 2)
                Game.DisableControlThisFrame(GTA.Control.Sprint);
        }

        private Vector3 CameraPositionTranslation()
        {
            Vector3 zero = Vector3.Zero;
            switch (Function.Call<int>(Hash.GET_FOLLOW_PED_CAM_VIEW_MODE))
            {
                case 0:
                    return PeekingPosition == 1 ? new Vector3(0.31f, -0.16f, 0.0f) : new Vector3(-0.31f, -0.16f, 0.0f);
                case 1:
                    return PeekingPosition == 1 ? new Vector3(0.45f, 0.0f, 0.0f) : new Vector3(-0.45f, 0.0f, 0.0f);
                case 2:
                    return PeekingPosition == 1 ? new Vector3(0.55f, 0.0f, 0.0f) : new Vector3(-0.55f, 0.0f, 0.0f);
                case 4:
                    return PeekingPosition == 1 ? new Vector3(0.19f, 0.0f, 0.0f) : new Vector3(-0.19f, 0.0f, 0.0f);
                default:
                    return zero;
            }
        }

        private static Vector3 CameraRotationTranslation()
        {
            Vector3 zero = Vector3.Zero;
            switch (Function.Call<int>(Hash.GET_FOLLOW_PED_CAM_VIEW_MODE))
            {
                case 0:
                    return PeekingPosition == 1 ? new Vector3(0.0f, 10f, 0.0f) : new Vector3(0.0f, -10f, 0.0f);
                case 1:
                    return PeekingPosition == 1 ? new Vector3(0.0f, 10f, 0.0f) : new Vector3(0.0f, -10f, 0.0f);
                case 2:
                    return PeekingPosition == 1 ? new Vector3(0.0f, 10f, 0.0f) : new Vector3(0.0f, -10f, 0.0f);
                case 4:
                    return PeekingPosition == 1 ? new Vector3(0.0f, 10f, 0.0f) : new Vector3(0.0f, -10f, 0.0f);
                default:
                    return zero;
            }
        }
    }
    public static class Utilits
    {
        public static float LerpTime(float min, float max, int environmenttick, float smooth)
        {
            return Utilits.Lerp(min, max, (float)(Environment.TickCount - environmenttick) / 10000f * smooth);
        }

        public static float Lerp(float value1, float value2, float ammount)
        {
            return value1 + (value2 - value1) * Utilits.Clamp01(ammount);
        }

        public static float Clamp01(float value)
        {
            return (double)value < 0.0 ? 0.0f : ((double)value > 1.0 ? 1f : value);
        }

        public static float SmoothStep(float from, float to, float t)
        {
            t = Utilits.Clamp01(t);
            t = (float)(-2.0 * (double)t * (double)t * (double)t + 3.0 * (double)t * (double)t);
            return (float)((double)to * (double)t + (double)from * (1.0 - (double)t));
        }

        public static float GetAnimTime(this Ped ped, string animDict, string animName)
        {
            return Function.Call<float>(Hash.GET_ENTITY_ANIM_CURRENT_TIME, (InputArgument)(Entity)ped, (InputArgument)animDict, (InputArgument)animName);
        }


        public static bool IsTaskActive(this Ped ped, int taskIndex)
        {
            return Function.Call<bool>(Hash.GET_IS_TASK_ACTIVE, (InputArgument)(Entity)ped, (InputArgument)taskIndex);
        }
    }
    public class Configuration : Script
    {
        private ScriptSettings IniSettings;
        public static bool ControllerEnable;
        public static GTA.Control Controller_PeekingLeft;
        public static GTA.Control Controller_PeekingRight;
        public static Keys Key_PeekingLeft;
        public static Keys Key_PeekingRight;

        public Configuration()
        {
            this.IniSettings = ScriptSettings.Load("scripts\\PeekingMod.ini");
            Configuration.ControllerEnable = this.IniSettings.GetValue<bool>("Options", nameof(ControllerEnable), false);
            Configuration.Controller_PeekingLeft = this.IniSettings.GetValue<GTA.Control>("Controller_Options", "LeaningLeft", GTA.Control.VehicleHeadlight);
            Configuration.Controller_PeekingRight = this.IniSettings.GetValue<GTA.Control>("Controller_Options", "LeaningRight", GTA.Control.VehicleRadioWheel);
            Configuration.Key_PeekingLeft = this.IniSettings.GetValue<Keys>("Controls", "LeaningLeft", Keys.Q);
            Configuration.Key_PeekingRight = this.IniSettings.GetValue<Keys>("Controls", "LeaningRight", Keys.E);
        }
    }
}
