using GTA;
using GTA.Native;
using NAudio.Wave;
using System;
using System.IO;
using System.Threading.Tasks;

namespace GTAExpansion
{
    internal class PlayerReactions
    {

        private static bool explosionTinnitusEnabled = true;
        private static bool gunTinnitusEnabled = true;
        private static bool tinnitusPlaying = false;
        private static DateTime tinnitusEnd;
        private static float explosionVolume = 0.5f;
        private static float gunVolume = 0.35f;
        private static int explosionDuration = 10;
        private static int gunDuration = 10;
        private static int explosionFadeTime = 1500;
        private static int gunFadeTime = 2000;
        private static float explosionMaxDistance = 20f;
        private static DateTime lastGunShot;
        private static WaveOutEvent output;
        private static AudioFileReader audio;
        static string path = Path.Combine("scripts", "HearingDamage", "HearingDamage.ini");

        private static void loadhearingdamagesettings()
        {
            if (File.Exists(path))
            {
                foreach (string readAllLine in File.ReadAllLines(path))
                {
                    if (readAllLine.StartsWith("Duration"))
                        explosionDuration = Clamp(ParseInt(readAllLine, explosionDuration), 1, 20);
                    else if (readAllLine.StartsWith("Volume"))
                        explosionVolume = Clamp(ParseFloat(readAllLine, explosionVolume), 0.0f, 1f);
                    else if (readAllLine.StartsWith("FadeTime"))
                        explosionFadeTime = Clamp(ParseInt(readAllLine, explosionFadeTime), 0, 20000);
                    else if (readAllLine.StartsWith("Distance"))
                        explosionMaxDistance = Clamp(ParseFloat(readAllLine, explosionMaxDistance), 1f, 50f);
                    else if (readAllLine.StartsWith("GunTinnitusDuration"))
                        gunDuration = Clamp(ParseInt(readAllLine, gunDuration), 1, 10);
                    else if (readAllLine.StartsWith("GunTinnitusVolume"))
                        gunVolume = Clamp(ParseFloat(readAllLine, gunVolume), 0.0f, 1f);
                    else if (readAllLine.StartsWith("GunTinnitusFadeTime"))
                        gunFadeTime = Clamp(ParseInt(readAllLine, gunFadeTime), 0, 20000);
                    else if (readAllLine.StartsWith("ExplosionTinnitusEnabled"))
                        explosionTinnitusEnabled = readAllLine.Split('=')[1].Trim().ToLower() == "true";
                    else if (readAllLine.StartsWith("GunTinnitusEnabled"))
                        gunTinnitusEnabled = readAllLine.Split('=')[1].Trim().ToLower() == "true";
                }
            }

        }

        public static void HearingDamage()
        {
            Player GP = Game.Player;
            Ped player = Game.Player.Character;
            if (!player.IsAlive)
            {
                StopTinnitus();
                return;
            }
            loadhearingdamagesettings();
            if (Function.Call<bool>(Hash.IS_EXPLOSION_IN_SPHERE, (InputArgument) (- 1), (InputArgument)player.Position.X, (InputArgument)player.Position.Y, (InputArgument)player.Position.Z, (InputArgument)explosionMaxDistance) && explosionTinnitusEnabled)
                TriggerTinnitus(explosionDuration, explosionVolume, explosionFadeTime);
            if (player  .IsShooting && IsGun(player.Weapons.Current.Hash) && gunTinnitusEnabled && (DateTime.Now - lastGunShot).TotalMilliseconds > 100.0)
            {
                TriggerTinnitus(gunDuration, gunVolume, gunFadeTime);
                lastGunShot = DateTime.Now;
            }
            if (!tinnitusPlaying || !(DateTime.Now > tinnitusEnd))
                return;
            StopTinnitus();
        }

        private static bool IsGun(WeaponHash weapon)
        {
            return weapon != WeaponHash.Unarmed && !weapon.ToString().ToLower().Contains("knife") && !weapon.ToString().ToLower().Contains("grenade") && !weapon.ToString().ToLower().Contains("melee");
        }

        private static void TriggerTinnitus(int duration, float volume, int fadeTime)
        {
            string str = Path.Combine("scripts", "HearingDamage", "Tinnitus.mp3");
            if (!File.Exists(str))
                return;
            if (tinnitusPlaying)
            {
                tinnitusEnd = DateTime.Now.AddSeconds((double)duration);
            }
            else
            {
                audio?.Dispose();
                output?.Dispose();
                audio = new AudioFileReader(str)
                {
                    Volume = 0.0f
                };
                output = new WaveOutEvent();
                output.Init((IWaveProvider)audio);
                output.Play();
                tinnitusEnd = DateTime.Now.AddSeconds((double)duration);
                tinnitusPlaying = true;
                FadeVolume(audio, volume, fadeTime);
            }
        }

        private static void StopTinnitus()
        {
            if (!tinnitusPlaying)
                return;
            tinnitusPlaying = false;
            FadeOutAndStop(audio, output, 2000);
        }

        private static async void FadeVolume(AudioFileReader reader, float targetVolume, int durationMs)
        {
            if (reader == null)
                return;
            float step = targetVolume / ((float)durationMs / 50f);
            while (reader != null && (double)reader.Volume < (double)targetVolume)
            {
                reader.Volume += step;
                await Task.Delay(50);
            }
        }

        private static async void FadeOutAndStop(AudioFileReader reader, WaveOutEvent output, int durationMs)
        {
            if (reader == null || output == null)
                return;
            float step = reader.Volume / ((float)durationMs / 50f);
            while ((double)reader.Volume > 0.0)
            {
                reader.Volume -= step;
                if ((double)reader.Volume < 0.0)
                    reader.Volume = 0.0f;
                await Task.Delay(50);
            }
            output.Stop();
            output.Dispose();
            reader.Dispose();
            output = (WaveOutEvent)null;
            audio = (AudioFileReader)null;
        }

        public static void HearingDamageOnAbort(object sender, EventArgs e)
        {
            FadeOutAndStop(audio, output, 1000);
        }

        private static int Clamp(int val, int min, int max)
        {
            if (val < min)
                return min;
            return val <= max ? val : max;
        }

        private static float Clamp(float val, float min, float max)
        {
            if ((double)val < (double)min)
                return min;
            return (double)val <= (double)max ? val : max;
        }

        private static int ParseInt(string line, int fallback)
        {
            int result;
            int.TryParse(line.Split('=')[1], out result);
            return result != 0 ? result : fallback;
        }

        private static float ParseFloat(string line, float fallback)
        {
            float result;
            float.TryParse(line.Split('=')[1], out result);
            return (double)result != 0.0 ? result : fallback;
        }


    }
}
