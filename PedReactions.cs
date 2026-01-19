using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTAExpansion
{
    internal class PedReactions 
    {
        private static bool setBlipsOnInjuredPeds = false;
        private static int cooldown = 5;
        private static List<Ped> injured = new List<Ped>();
        private static List<Ped> injuredRmv = new List<Ped>();
        private static List<DateTime> execTime = new List<DateTime>();
        private static Random r = new Random();
        private static DateTime firstDT;
        private static TimeSpan diff;


        public static void ScreamingInjuredPeds()
        {
            DateTime utcNow = DateTime.UtcNow;
            foreach (Ped allPed in World.GetAllPeds())
            {
                if (Function.Call<bool>(Hash.IS_PED_HURT, (InputArgument)(Entity)allPed) && allPed.IsAlive && allPed.IsHuman && !injured.Contains(allPed))
                {
                    injured.Add(allPed);
                    execTime.Add(firstDT);
                }
            }
            foreach (Ped ped in injured)
            {
                if (ped.IsDead)
                {
                    injuredRmv.Add(ped);
                }
                else
                {
                    int index = injured.IndexOf(ped);
                    bool flag = false;
                    DateTime dateTime = execTime[index];
                    if (dateTime.Year == 1999)
                        flag = true;
                    else
                        diff = utcNow - dateTime;
                    if (flag || !flag && diff.Seconds >= cooldown)
                    {
                        string str = ped.Gender != Gender.Female ? "facials@gen_male@base" : "facials@gen_female@base";
                        int num1 = r.Next(0, 2);
                        int num2;
                        switch (num1)
                        {
                            case 1:
                                num2 = 1;
                                break;
                            case 3:
                                Function.Call(Hash.PLAY_PAIN, (InputArgument)(Entity)ped, (InputArgument)19, (InputArgument)1f, (InputArgument)0);
                                Function.Call(Hash.PLAY_FACIAL_ANIM, (InputArgument)(Entity)ped, (InputArgument)"coughing_1", (InputArgument)str);
                                goto label_19;
                            default:
                                num2 = num1 == 2 ? 1 : 0;
                                break;
                        }
                        if (num2 != 0)
                        {
                            Function.Call(Hash.PLAY_PAIN, (InputArgument)(Entity)ped, (InputArgument)8, (InputArgument)1f, (InputArgument)0);
                            Function.Call(Hash.PLAY_FACIAL_ANIM, (InputArgument)(Entity)ped, (InputArgument)"burning_1", (InputArgument)str);
                        }
                    label_19:
                        if (setBlipsOnInjuredPeds && (!ped.AttachedBlip.Exists() || ped.AttachedBlip.Sprite != BlipSprite.Dead))
                        {
                            ped.AttachedBlip.Delete();
                            ped.AddBlip();
                            ped.AttachedBlip.Sprite = BlipSprite.Dead;
                            ped.AttachedBlip.Color = BlipColor.Yellow;
                            ped.AttachedBlip.Name = "Laying injured ped";
                        }
                        execTime[index] = utcNow;
                    }
                }
            }
            foreach (Ped ped in injuredRmv)
            {
                execTime.RemoveAt(injured.IndexOf(ped));
                injured.Remove(ped);
                Function.Call(Hash.DISABLE_PED_PAIN_AUDIO, (InputArgument)(Entity)ped, (InputArgument)true);
                if (setBlipsOnInjuredPeds)
                    ped.AttachedBlip.Delete();
            }
            injuredRmv.Clear();
        }
        
        


        public static void PedReactionToPlayerInVehicle()
        {
            Ped Player = Game.Player.Character;
            if (Player.IsDead)
                Player = Game.Player.Character;
            bool IsPlayerInMission = Function.Call<bool>(Hash.GET_MISSION_FLAG, Array.Empty<InputArgument>());
            bool IsPlayerNotInVehicle = !Player.IsInVehicle();
            bool IsPlayerPoliceForce = Helpers.PED_IS_POLICE_FORCE(Player);





            if (IsPlayerInMission || !Game.Player.IsPlaying || IsPlayerNotInVehicle || IsPlayerPoliceForce || Player.IsInTaxi)
                return;
            foreach (Ped ped in ((IEnumerable<Ped>)World.GetNearbyPeds(Player, 1f)).ToList<Ped>().ToArray())
            {
                bool IsPedPoliceForce = Helpers.PED_IS_POLICE_FORCE(ped);
                if (!IsPedPoliceForce)
                {
                    int playerGroup = Helpers.GET_PLAYER_GROUP(Game.Player);
                    bool IsPedNotInPlayerGroup = !Helpers.IS_PED_IN_GROUP(ped, playerGroup);
                    bool CordialRelations = ped.GetRelationshipWithPed(Player) == Relationship.Pedestrians;
                    if (ped.IsAlive && ped.IsHuman && ped.IsInVehicle() && !ped.IsInTaxi && !ped.IsFleeing && !ped.IsShooting && !ped.IsReloading && !ped.IsRagdoll && !ped.IsGettingIntoVehicle && !ped.IsGettingUp && !ped.IsInCombat && ped.IsVisible && !ped.IsInMeleeCombat && IsPedNotInPlayerGroup && CordialRelations)
                    {
                        if (ped.Model == new Model(PedHash.Bouncer01SMM) && ped.IsAlive)
                            break;
                        Vehicle lastVehicle = Game.Player.LastVehicle;
                        System.Random random = new System.Random();
                        Ped driver = ped.CurrentVehicle.Driver;
                        Ped targetedEntity = Game.Player.TargetedEntity as Ped;
                        ped.Task.ClearAll();
                        if (ped.Gender == Gender.Male)
                        {
                            if (random.Next(1, 8) >= 2)
                                ped.Task.FightAgainst(Player);
                            else
                                ped.Task.FleeFrom(Player);
                        }
                        else
                            ped.Task.FleeFrom(Player);
                    }
                }
            }
        }

        public static void WeaponsAreScary()
        {
            Ped Player = Game.Player.Character;
            Player GP = Game.Player;
            if (Player.IsDead)
            {
                Player = Game.Player.Character;
                GP = Game.Player;
            }
            bool PlayerIsInMission = Function.Call<bool>(Hash.GET_MISSION_FLAG, Array.Empty<InputArgument>());
            bool IsPlayerInAmmunation = Helpers.IsPlayerInTargetInterior();
            bool IsInVehicle = Player.IsInVehicle();

            bool IsNotArmed = !Helpers.PED_IS_ARMED(Player);
            bool IsPolice = Helpers.PED_IS_POLICE_FORCE(Player);
            bool NoFirearm = !Helpers.WEAPON_IS_FIREARM(Player.Weapons.Current.Hash);
            int WeaponCount = Common.AllWeaponsCount(Player);

            if (PlayerIsInMission || IsPlayerInAmmunation  || IsPolice || (NoFirearm && WeaponCount == 0) || IsInVehicle)
                return;
            if (!NoFirearm)
            {
                foreach (Ped ped in ((IEnumerable<Ped>)World.GetNearbyPeds(Player, 13f)).ToList<Ped>().ToArray())
                {
                    bool pedCanseePlayer = Helpers.HAS_ENTITY_CLEAR_LOS_TO_ENTITY_IN_FRONT((Entity)ped, (Entity)Player);
                    //Main.HAS_ENTITY_CLEAR_LOS_TO_ENTITY_IN_FRONT((Entity)ped, (Entity)Player)
                    if (pedCanseePlayer)
                    {

                        int groupIdPlayer = Helpers.GET_PLAYER_GROUP(Game.Player);
                        bool groupPedbool = !Helpers.IS_PED_IN_GROUP(ped, groupIdPlayer);
                        bool pedIsNotPolice = !Helpers.PED_IS_POLICE_FORCE(ped);


                        if (pedIsNotPolice && groupPedbool)
                        {
                            if (ped.IsInVehicle())

                                break;
                            int playerGroup = Helpers.GET_PLAYER_GROUP(Game.Player);

                            if (ped.IsAlive && ped.IsHuman && !ped.IsFleeing && !ped.IsShooting && !ped.IsReloading && !ped.IsRagdoll && !ped.IsGettingIntoVehicle && !ped.IsGettingUp && !ped.IsInCombat && ped.IsVisible && !ped.IsInMeleeCombat && groupPedbool)
                            {
                                switch (ped.GetRelationshipWithPed(Player))
                                {
                                    case Relationship.Dislike:
                                        ped.Task.AimAt((Entity)Player, -1);
                                        break;
                                    case Relationship.Hate:
                                        ped.Task.ShootAt(Player, -1);
                                        break;
                                    case Relationship.Pedestrians:
                                        if (ped.Model == new Model(PedHash.Bouncer01SMM) && ped.IsAlive)
                                            return;
                                        if ((double)ped.Position.DistanceTo(Player.Position) < 13.0 / 3.0)
                                        {
                                            if (!Player.IsShooting)
                                            {
                                                ped.Task.ClearAll();
                                                if (ped.Gender == Gender.Male)
                                                {
                                                    Random random = new Random();
                                                    int randomChance = random.Next(2);
                                                    if ((int)randomChance == 0)
                                                        ped.Task.FleeFrom(Player);
                                                    else
                                                        ped.Task.Combat(Player, TaskCombatFlags.None, TaskThreatResponseFlags.CanFightArmedPedsWhenNotArmed);
                                                    break;
                                                }
                                                ped.Task.ReactAndFlee(Player);
                                                break;
                                            }
                                            else ped.Task.FleeFrom(Player);
                                        }
                                        if (ped.IsInVehicle())
                                        {
                                            ped.Task.LookAt((Entity)Player);
                                            break;
                                        }
                                        break;
                                }
                            }
                        }

                        else if (GP.WantedLevel < 1 && groupPedbool)
                        {
                            ped.Task.Arrest(Player);
                            GP.WantedLevel = 1;
                        }
                    }
                }
            }
            else
            {
                if (WeaponFunctions.IsCarryingWeaponAsProp)
                {

                    foreach (Ped ped in ((IEnumerable<Ped>)World.GetNearbyPeds(Player, 13f)).ToList<Ped>().ToArray())
                    {
                        bool pedCanseePlayer = Helpers.HAS_ENTITY_CLEAR_LOS_TO_ENTITY_IN_FRONT((Entity)ped, (Entity)Player);
                        //Main.HAS_ENTITY_CLEAR_LOS_TO_ENTITY_IN_FRONT((Entity)ped, (Entity)Player)
                        if (pedCanseePlayer)
                        {

                            int groupIdPlayer = Helpers.GET_PLAYER_GROUP(Game.Player);
                            bool groupPedbool = !Helpers.IS_PED_IN_GROUP(ped, groupIdPlayer);
                            bool pedIsNotPolice = !Helpers.PED_IS_POLICE_FORCE(ped);


                            if (pedIsNotPolice && groupPedbool)
                            {
                                if (ped.IsInVehicle())

                                    break;
                                int playerGroup = Helpers.GET_PLAYER_GROUP(Game.Player);

                                if (ped.IsAlive && ped.IsHuman && !ped.IsFleeing && !ped.IsShooting && !ped.IsReloading && !ped.IsRagdoll && !ped.IsGettingIntoVehicle && !ped.IsGettingUp && !ped.IsInCombat && ped.IsVisible && !ped.IsInMeleeCombat && groupPedbool)
                                {
                                    switch (ped.GetRelationshipWithPed(Player))
                                    {
                                        case Relationship.Dislike:
                                            ped.Task.AimAt((Entity)Player, -1);
                                            break;
                                        case Relationship.Hate:
                                            ped.Task.ShootAt(Player, -1);
                                            break;
                                        case Relationship.Pedestrians:
                                            if (ped.Model == new Model(PedHash.Bouncer01SMM) && ped.IsAlive)
                                                return;
                                            if ((double)ped.Position.DistanceTo(Player.Position) < 13.0 / 3.0)
                                            {
                                                //ped.Task.ClearAll();
                                                if (ped.Gender == Gender.Male)
                                                {
                                                    if (Player.Armor == 0)
                                                    {
                                                        Random random = new Random();
                                                        int randomChance = random.Next(3);
                                                        if ((int)randomChance == 0)

                                                            ped.Task.FleeFrom(Player);
                                                        else if ((int)randomChance == 1)
                                                            ped.Task.Combat(Player, TaskCombatFlags.None, TaskThreatResponseFlags.CanFightArmedPedsWhenNotArmed);
                                                        else
                                                            ped.Task.LookAt(Player);

                                                        break;
                                                    }
                                                    else
                                                    {

                                                        break;
                                                    }
                                                }
                                                else if (ped.Gender == Gender.Female)
                                                {
                                                    if (Player.Armor == 0)
                                                    {
                                                        Random random = new Random();
                                                        int randomChance = random.Next(2);
                                                        if ((int)randomChance == 0)

                                                            ped.Task.FleeFrom(Player);
                                                        else if ((int)randomChance == 1)
                                                            ped.Task.LookAt(Player);
                                                        break;
                                                    }
                                                    else
                                                    {
                                                        Random random = new Random();
                                                        int randomChance = random.Next(5);
                                                        if ((int)randomChance == 5)

                                                            ped.Task.FleeFrom(Player);
                                                        else
                                                            ped.Task.LookAt(Player);
                                                        break;
                                                    }
                                                }
                                                if (Player.Armor == 0)
                                                    ped.Task.ReactAndFlee(Player);
                                                break;
                                            }

                                            if (ped.IsInVehicle())
                                            {
                                                ped.Task.LookAt((Entity)Player);
                                                break;
                                            }
                                           // ped.Task.TurnTo((Entity)Player);
                                           break;
                                    }
                                }
                            }

                            else if (GP.WantedLevel < 1 && groupPedbool)
                            {
                                ped.Task.Arrest(Player);
                                GP.WantedLevel = 1;
                            }
                        }
                    }

                }

            }
        }
    }
}
