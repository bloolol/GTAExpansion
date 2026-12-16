using GTA;
using GTA.Native;
using GTA.UI;
using NAudio;
using NAudio.Wave;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GTAExpansion
{
    internal class SelectiveFire : Script
    {
        private static int fireMode = 1;
        private static int ammo;
        private static int ammocount;
        private static bool capableWeapon;
        private static bool firemodechanged;
        private static bool showImg;
        private static bool stealth;
        private static bool stealthLaunchIfPlayerAiming;
        private static bool playerreloaded;
        private static bool breathshaking;
        private static bool aimshaking;
        private static string firemodeImgRoot = AppDomain.CurrentDomain.BaseDirectory + "\\SelectiveFire\\";
        private static string firemodeImg;
        private static Weapon previousWeapon;
        private static Ped player;
        private static DateTime imgTimer;
        private static ScriptSettings config;
        private static Keys ChangeFireModeHotkey_Keys;
        private static bool ActivateSelectiveFire;
        private static bool ShowImage;
        private static bool AutoHideImage;
        private static bool StealthIfPlayerAiming;
        private static bool StealthAutoDisable;
        private static bool WasteAmmo;
        private static bool ShowNotif;
        private static bool BreathAimMovement;
        private static bool ShakeWhenAim;
        private static int ShotsPerBurst;
        private static int ImageShownTime;
        private static int ImageWidth;
        private static int ImageHeight;
        private static int BreathMovementRate;
        private static int ShakeWhenAimMovementRate;

        private static int gvd = ScriptSettings.Load("scripts\\SelectiveFire.ini").GetValue<int>("SETTINGS", "GLOBAL_VOLUME_DOWN", 15);
        private static WaveFileReader WavereaderDown;
        private static WaveChannel32 wavechanDown;
        private static DirectSoundOut DSODown;
        private static float volumeDown;

        public SelectiveFire()
        {
            this.Interval = 10;
            config = ScriptSettings.Load("scripts\\SelectiveFire.ini");
            string str = config.GetValue<string>("HOTKEYS", "ChangeFireMode", "N");
            ActivateSelectiveFire = config.GetValue<bool>("SELECTIVEFIRE", nameof(SelectiveFire), true);
            ShotsPerBurst = config.GetValue<int>("SELECTIVEFIRE", nameof(ShotsPerBurst), 3);
            ShowImage = config.GetValue<bool>("NOTIFICATIONS", nameof(ShowImage), true);
            AutoHideImage = config.GetValue<bool>("NOTIFICATIONS", nameof(AutoHideImage), true);
            ImageShownTime = config.GetValue<int>("NOTIFICATIONS", nameof(ImageShownTime), 3);
            ShowNotif = config.GetValue<bool>("NOTIFICATIONS", nameof(ShowNotif), true);
            ImageWidth = config.GetValue<int>("NOTIFICATIONS", nameof(ImageWidth), 136);
            ImageHeight = config.GetValue<int>("NOTIFICATIONS", nameof(ImageHeight), 27);
            StealthIfPlayerAiming = config.GetValue<bool>("STEALTHMODE", nameof(StealthIfPlayerAiming), false);
            StealthAutoDisable = config.GetValue<bool>("STEALTHMODE", nameof(StealthAutoDisable), true);
            if (ShowNotif)
                GTA.UI.Notification.Show("SelectiveFire loaded.");
            WasteAmmo = config.GetValue<bool>("REALLISTICMAGS", nameof(WasteAmmo), false);
            BreathAimMovement = config.GetValue<bool>("REALLISTICAIMING", nameof(BreathAimMovement), false);
            BreathMovementRate = config.GetValue<int>("REALLISTICAIMING", nameof(BreathMovementRate), 1);
            ShakeWhenAim = config.GetValue<bool>("REALLISTICAIMING", nameof(ShakeWhenAim), false);
            ShakeWhenAimMovementRate = config.GetValue<int>("REALLISTICAIMING", nameof(ShakeWhenAimMovementRate), 1);
            ref Keys local = ref ChangeFireModeHotkey_Keys;
            Enum.TryParse<Keys>(str, out local);
        }

        public static void main()
        {
            player = Game.Player.Character;
            Player character = Game.Player;
            Weapon current = player.Weapons.Current;
            if (ActivateSelectiveFire && (current.Hash == WeaponHash.AdvancedRifle || current.Hash == WeaponHash.APPistol || current.Hash == WeaponHash.AssaultRifle || current.Hash == WeaponHash.AssaultSMG || current.Hash == WeaponHash.BullpupRifle || current.Hash == WeaponHash.CarbineRifle || current.Hash == WeaponHash.CombatPDW || current.Hash == WeaponHash.Gusenberg || current.Hash == WeaponHash.MachinePistol || current.Hash == WeaponHash.MicroSMG || current.Hash == WeaponHash.SMG || current.Hash == WeaponHash.SpecialCarbine || current.Hash == WeaponHash.BattleRifle ))
            {
                ammo = player.Weapons.Current.Ammo;
                capableWeapon = true;
                if (fireMode == 1)
                    firemodeImg = firemodeImgRoot + "fullauto.png";
                else if (fireMode == 2)
                {
                    firemodeImg = firemodeImgRoot + "semiauto.png";
                    SemiAutoMode();
                }
                else if (fireMode == 3)
                {
                    firemodeImg = firemodeImgRoot + "burst3.png";
                    BurstMode(ShotsPerBurst);
                }
                else if (fireMode == 4)
                {

                    firemodeImg = firemodeImgRoot + "safety.png";
                    SafetyMode();
                }
                if (ShowImage && AutoHideImage)
                {
                    if (current != previousWeapon)
                        firemodechanged = true;
                    if (firemodechanged)
                    {
                        imgTimer = DateTime.Now;
                        firemodechanged = false;
                        showImg = true;
                    }
                    if ((DateTime.Now - imgTimer).TotalSeconds > (double)ImageShownTime)
                        showImg = false;
                    if (showImg)
                    {
                        //UI.DrawTexture(firemodeImg, 1, 1, 100, new Point(1, 1), new Size(ImageWidth, ImageHeight));

                        CustomSprite firemodeSprite = new CustomSprite(firemodeImg,
                            new SizeF(ImageWidth, ImageHeight), new PointF(1f, 1f));

                        firemodeSprite.Draw();

                    }
                }
                if (ShowImage && !AutoHideImage)
                {
                    //UI.DrawTexture(firemodeImg, 1, 1, 100, new Point(1, 1), new Size(ImageWidth, ImageHeight));
                    CustomSprite firemodeSprite = new CustomSprite( firemodeImg,
                             new SizeF(ImageWidth, ImageHeight), new PointF(1f, 1f));
                   

                    firemodeSprite.Draw();
                }
                if (player.IsReloading || current != previousWeapon)
                {
                    character.DisableFiringThisFrame();
                    ammocount = 0;
                }
            }
            else
                capableWeapon = false;
            if (StealthIfPlayerAiming)
            {
                stealth = Function.Call<bool>(Hash.GET_PED_STEALTH_MOVEMENT, (InputArgument)player);
                if (StealthIfPlayerAiming && !stealthLaunchIfPlayerAiming && character.IsAiming)
                {
                    StealthMode(true);
                    stealthLaunchIfPlayerAiming = true;
                }
                else if (stealthLaunchIfPlayerAiming && !character.IsAiming)
                {
                    stealthLaunchIfPlayerAiming = false;
                    if (StealthAutoDisable && stealth)
                        StealthMode(false);
                }
            }
            if (WasteAmmo && (current.Hash == WeaponHash.AdvancedRifle || current.Hash == WeaponHash.APPistol || current.Hash == WeaponHash.AssaultRifle || current.Hash == WeaponHash.AssaultSMG || current.Hash == WeaponHash.BullpupRifle || current.Hash == WeaponHash.CarbineRifle || current.Hash == WeaponHash.CombatMG || current.Hash == WeaponHash.CombatPDW || current.Hash == WeaponHash.CombatPistol || current.Hash == WeaponHash.CompactRifle || current.Hash == WeaponHash.GrenadeLauncher || current.Hash == WeaponHash.GrenadeLauncherSmoke || current.Hash == WeaponHash.Gusenberg || current.Hash == WeaponHash.HeavyPistol || current.Hash == WeaponHash.HeavyShotgun || current.Hash == WeaponHash.HeavySniper || current.Hash == WeaponHash.MachinePistol || current.Hash == WeaponHash.MarksmanRifle || current.Hash == WeaponHash.MG || current.Hash == WeaponHash.MicroSMG || current.Hash == WeaponHash.Pistol || current.Hash == WeaponHash.Pistol50 || current.Hash == WeaponHash.Revolver || current.Hash == WeaponHash.SMG || current.Hash == WeaponHash.SniperRifle || current.Hash == WeaponHash.SNSPistol || current.Hash == WeaponHash.SpecialCarbine || current.Hash == WeaponHash.VintagePistol || current.Hash == WeaponHash.AssaultShotgun))
            {
                if (player.IsReloading && !playerreloaded)
                {
                    playerreloaded = true;
                    if (player.Weapons.Current.AmmoInClip > 0)
                        player.Weapons.Current.AmmoInClip = 0;
                }
                if (!player.IsReloading && player.Weapons.Current.AmmoInClip == player.Weapons.Current.DefaultClipSize)
                    playerreloaded = false;
            }
            if (ShakeWhenAim && !BreathAimMovement)
            {
                if (character.IsAiming && !aimshaking)
                {
                    GameplayCamera.Shake(CameraShake.Jolt, 0.1f * (float)ShakeWhenAimMovementRate);
                    aimshaking = true;
                }
                else if (!character.IsAiming)
                    aimshaking = false;
            }
            if (BreathAimMovement && !ShakeWhenAim)
            {
                if (character.IsAiming && !breathshaking)
                {
                    GameplayCamera.Shake(CameraShake.Hand, 0.1f * (float)BreathMovementRate);
                    breathshaking = true;
                }
                else if (!character.IsAiming)
                {
                    GameplayCamera.StopShaking();
                    breathshaking = false;
                }
            }
            if (BreathAimMovement && ShakeWhenAim)
            {
                if (character.IsAiming)
                {
                    if (!aimshaking)
                    {
                        GameplayCamera.Shake(CameraShake.Jolt, 0.1f * (float)ShakeWhenAimMovementRate);
                        aimshaking = true;
                    }
                    else if (!GameplayCamera.IsShaking)
                    {
                        GameplayCamera.Shake(CameraShake.Hand, 0.1f * (float)BreathMovementRate);
                        breathshaking = true;
                    }
                }
                else if (aimshaking || breathshaking)
                {
                    GameplayCamera.StopShaking();
                    aimshaking = false;
                    breathshaking = false;
                }
            }
            previousWeapon = current;

        }
        public static void OnKeyUp(object sender, KeyEventArgs e)
        {
            if (!Game.IsControlPressed( GTA.Control.Sprint))
                return;
            if (!capableWeapon || e.KeyCode != ChangeFireModeHotkey_Keys)
                return;
            if (fireMode == 1)
            {
                fireMode = 2;
                if (ShowNotif)
                    GTA.UI.Notification.Show("~r~Fire mode: ~w~SEMI-AUTO");
                firemodechanged = true;
                SelectorSwitchSoundFX();
            }
            else if (fireMode == 2)
            {
                fireMode = 3;
                if (ShowNotif)
                    GTA.UI.Notification.Show("~r~Fire mode: ~w~BURST - x" + (object)ShotsPerBurst);
                firemodechanged = true;
                SelectorSwitchSoundFX();
            }
            else if (fireMode == 3)
            {
                fireMode = 4;
                if (ShowNotif)
                    GTA.UI.Notification.Show("~r~Fire mode: ~w~SAFETY");
                firemodechanged = true;
                SelectorSwitchSoundFX();

            }
            else
            {
                if (fireMode != 4)
                    return;
                fireMode = 1;
                if (ShowNotif)
                    GTA.UI.Notification.Show("~r~Fire mode: ~w~FULL-AUTO");
                firemodechanged = true;
                SelectorSwitchSoundFX();
            }
        }

        public static void BurstMode(int SpB)
        {
            Player character = Game.Player;
            if (player.IsShooting)
                ++ammocount;
            if (ammocount < SpB && ammocount > 0)
            {
                Game.SetControlValueNormalized( GTA.Control.Attack, 1f);
                if (player.IsAimingFromCover)
                    Game.SetControlValueNormalized( GTA.Control.Aim, 1f);
            }
            if (ammocount != SpB)
                return;
            character.DisableFiringThisFrame();
            if (!Game.IsControlJustReleased( GTA.Control.Attack))
                return;
            ammocount = 0;
        }

        public static void SemiAutoMode()
        {
            Player character = Game.Player;
            if (!Game.IsControlPressed( GTA.Control.Attack))
                return;
            character.DisableFiringThisFrame();
        }

        public static void SafetyMode()
        {
            Player character = Game.Player;
            Game.DisableControlThisFrame(GTA.Control.Attack);
            Game.DisableControlThisFrame(GTA.Control.Attack2);
            character.DisableFiringThisFrame();
            if (!Game.IsControlJustReleased(GTA.Control.Attack))
                return;
            DryFireSoundFX();

        }

        private static void StealthMode(bool sth)
        {
            Function.Call(Hash.SET_PED_STEALTH_MOVEMENT, (InputArgument)player, (InputArgument)sth, (InputArgument)0);
        }

        private static void SelectorSwitchSoundFX()
        {
            if (File.Exists("scripts\\SelectiveFire\\Switch.wav"))
            {
                WavereaderDown = new WaveFileReader("scripts\\SelectiveFire\\Switch.wav");
                wavechanDown = new WaveChannel32((WaveStream)WavereaderDown);
                volumeDown = (float)gvd;
                DSODown = new DirectSoundOut();
                DSODown.Init((IWaveProvider)wavechanDown);
                wavechanDown.Volume = volumeDown / 100f;
                DSODown.Play();
                DSODown.Dispose();
            }
            else
                GTA.UI.Notification.Show("Switch.wav is not found!");
        }

        private static void DryFireSoundFX()
        {
            if (File.Exists("scripts\\SelectiveFire\\dryfire.wav"))
            {
                WavereaderDown = new WaveFileReader("scripts\\SelectiveFire\\dryfire.wav");
                wavechanDown = new WaveChannel32((WaveStream)WavereaderDown);
                volumeDown = (float)gvd;
                DSODown = new DirectSoundOut();
                DSODown.Init((IWaveProvider)wavechanDown);
                wavechanDown.Volume = volumeDown / 100f;
                DSODown.Play();
                DSODown.Dispose();
            }
            else
                GTA.UI.Notification.Show("dryfire.wav is not found!");
        }


    }
}
