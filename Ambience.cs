using GTA;
using GTA.Native;
using System;
using System.Threading;


namespace GTAExpansion
{
    internal class Ambience
    {
        private static int Timer = 0;
        private static readonly Random rng = new Random();
        public static void lockstreetcardoors()
        {
            Ped player = Game.Player.Character;

            // Only proceed if the player is on foot
            if (!player.IsInVehicle())
            {
                Vehicle[] nearbyVehicles = World.GetNearbyVehicles(player.Position, 2.5f);

                foreach (Vehicle veh in nearbyVehicles)
                {
                    if (veh != null &&
                        veh.Exists() &&
                        !veh.IsDead &&
                        veh.IsDriveable &&
                        !veh.Model.IsBike &&
                        !veh.Model.IsBoat &&
                        !veh.Model.IsQuadBike &&
                        !veh.Model.IsTrain && veh.Doors != null)
                    {
                        // Get the seat the player is trying to enter
                        VehicleSeat targetSeat = player.SeatIndex;

                        // Map seat to door index
                        VehicleDoorIndex targetDoor = VehicleDoorIndex.FrontLeftDoor;
                        switch (targetSeat)
                        {
                            case VehicleSeat.Passenger:
                                targetDoor = VehicleDoorIndex.FrontRightDoor;
                                break;
                            case VehicleSeat.LeftRear:
                                targetDoor = VehicleDoorIndex.BackLeftDoor;
                                break;
                            case VehicleSeat.RightRear:
                                targetDoor = VehicleDoorIndex.BackRightDoor;
                                break;
                        }

                        // Skip if the target door is open
                        if (veh.Doors[targetDoor]?.IsOpen == true)
                            continue;

                        Ped driver = veh.GetPedOnSeat(VehicleSeat.Driver);

                        if (driver != null &&
                            driver.Exists() &&
                            !driver.IsDead &&
                            driver != player)
                        {
                            bool shouldLock = rng.NextDouble() < 0.9;
                            Function.Call(Hash.SET_VEHICLE_DOORS_LOCKED, veh.Handle, shouldLock ? 2 : 1);
                        }
                        
                        
                            continue;

                        
                    }
                }
            }
        }


        public static void lockstreetcardoors2()
        {
            Ped player = Game.Player.Character;
            if (Timer < Game.GameTime)
            {
               

                // Only proceed if the player is on foot
                if (!player.IsInVehicle())
                {
                    Vehicle[] nearbyVehicles = World.GetNearbyVehicles(player.Position, 2.5f);

                    foreach (Vehicle veh in nearbyVehicles)
                    {
                        if (veh != null &&
                            veh.Exists() &&
                            !veh.IsDead &&
                            veh.IsDriveable &&
                            !veh.Model.IsBike &&
                            !veh.Model.IsBoat &&
                            !veh.Model.IsQuadBike &&
                            !veh.Model.IsTrain &&
                            veh.Doors != null)
                        {
                            // Detect the seat the player is trying to enter
                            int seatHandle = Function.Call<int>(Hash.GET_SEAT_PED_IS_TRYING_TO_ENTER, player.Handle);
                            VehicleSeat targetSeat = (VehicleSeat)seatHandle;

                            // Map seat to door index
                            VehicleDoorIndex targetDoor = VehicleDoorIndex.FrontLeftDoor;
                            switch (targetSeat)
                            {
                                case VehicleSeat.Passenger:
                                    targetDoor = VehicleDoorIndex.FrontRightDoor;
                                    break;
                                case VehicleSeat.LeftRear:
                                    targetDoor = VehicleDoorIndex.BackLeftDoor;
                                    break;
                                case VehicleSeat.RightRear:
                                    targetDoor = VehicleDoorIndex.BackRightDoor;
                                    break;
                                case VehicleSeat.Driver:
                                    targetDoor = VehicleDoorIndex.FrontLeftDoor;
                                    break;
                            }

                            // Skip if the target door is open
                            if (veh.Doors[targetDoor]?.IsOpen == true)
                                continue;

                            Ped driver = veh.GetPedOnSeat(VehicleSeat.Driver);

                            if (driver != null &&
                                driver.Exists() &&
                                !driver.IsDead &&
                                driver != player)
                            {
                                bool shouldLock = rng.NextDouble() < 0.9;
                                Function.Call(Hash.SET_VEHICLE_DOORS_LOCKED, veh.Handle, shouldLock ? 2 : 1);
                            }

                            continue;
                        }
                    }
                }
                Timer = Game.GameTime + 1000;
            }
        }


    }
}
