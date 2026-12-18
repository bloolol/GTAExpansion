using ExpansionEnums;
using GTA;
using GTA.Native;
using GTA.UI;
using NativeUI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Xml.Linq;


namespace GTAExpansion
{
    
    public static class FastWardrobe
    {
        public static bool mask_module_active = ScriptSettings.Load("scripts\\Expansion\\Expansion.ini").GetValue<bool>("OUTFIT_COMPONENTS_SETTINGS", "OUTFIT_COMPONENTS_MODULE_ACTIVE", true);
        public static int mask_toggle_btn = ScriptSettings.Load("scripts\\Expansion\\Expansion.ini").GetValue<int>("OUTFIT_COMPONENTS_SETTINGS", "MASK_TOGGLE_BTN", 249);
        public static int gloves_toggle_btn = ScriptSettings.Load("scripts\\Expansion\\Expansion.ini").GetValue<int>("OUTFIT_COMPONENTS_SETTINGS", "GLOVES_TOGGLE_BTN", 249);
        public static int glasses_toggle_btn = ScriptSettings.Load("scripts\\Expansion\\Expansion.ini").GetValue<int>("OUTFIT_COMPONENTS_SETTINGS", "GLASSES_TOGGLE_BTN", 249);
        public static int hat_toggle_btn = ScriptSettings.Load("scripts\\Expansion\\Expansion.ini").GetValue<int>("OUTFIT_COMPONENTS_SETTINGS", "HAT_TOGGLE_BTN", 45);
        public static int maskTimeCounter = 0;
        public static bool areglovesbought = false;
        public static int GlovePrice = ScriptSettings.Load("scripts\\Expansion\\Expansion.ini").GetValue<int>("PRICES", "GLOVE_PRICE", 5);
        public static bool glove_module_active = ScriptSettings.Load("scripts\\Expansion\\Expansion.ini").GetValue<bool>("GLOVE_SETTINGS", "GLOVE_MODULE_ACTIVE", true);
        public static int gloveCount = 0;
        public static int glovesCountMax = 3;

        public static MenuPool modMenuPool;
        public static UIMenu mainMenu;
        public static List<object> mainMenuListString = new List<object>();
        public static Color btnColor1 = Color.Transparent;
        public static Color btnColor2 = Color.GhostWhite;
        public static Color btnTextColor1 = Color.White;
        public static Color btnTextColor2 = Color.Black;
        public static bool inMenu = false;

        public static MenuPool modMenuPool2;
        public static UIMenu mainMenu2;
        public static List<object> mainMenu2ListString = new List<object>();
        public static bool inHatMenu = false;
        public static bool headwear_module_active = ScriptSettings.Load("scripts\\Expansion\\Expansion.ini").GetValue<bool>("HEADWEAR_SETTINGS", "HEADWEAR_MODULE_ACTIVE", true);

        private static string hat;

        public static void Menu(Ped Player)
        {

            if (FastWardrobe.inMenu)
            {
                Function.Call(Hash.CAN_PHONE_BE_SEEN_ON_SCREEN, (InputArgument)false);
                Common.camTimer = 0;
                if (Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, (InputArgument)0, (InputArgument)177) || Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, (InputArgument)0, (InputArgument)202) || Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, (InputArgument)0, (InputArgument)25))
                {
                    Common.followCamera = false;
                    Player.Task.ClearAll();
                    FastWardrobe.inMenu = false;
                    FastWardrobe.mainMenuListString.Clear();
                    FastWardrobe.mainMenu.Visible = false;
                    FastWardrobe.modMenuPool.CloseAllMenus();
                    FastWardrobe.mainMenu.Clear();
                    FastWardrobe.mainMenu = (UIMenu)null;
                    FastWardrobe.modMenuPool = (MenuPool)null;
                }
                int num45 = Common.followCamera ? 1 : 0;
                if (FastWardrobe.modMenuPool != null)
                {
                    FastWardrobe.modMenuPool.ProcessMenus();
                    FastWardrobe.modMenuPool.ProcessMouse();
                    FastWardrobe.modMenuPool.MouseEdgeEnabled = true;
                    if (!FastWardrobe.modMenuPool.IsAnyMenuOpen())
                    {
                        if (FastWardrobe.mainMenu != null)
                            FastWardrobe.mainMenu.Visible = true;
                        else
                            FastWardrobe.Setup(Player);
                    }
                }
                else
                    FastWardrobe.Setup(Player);
            }
            else if (FastWardrobe.modMenuPool != null && FastWardrobe.mainMenu != null)
            {
                FastWardrobe.mainMenuListString.Clear();
                FastWardrobe.mainMenu.Visible = false;
                FastWardrobe.modMenuPool.CloseAllMenus();
                FastWardrobe.mainMenu.Clear();
                FastWardrobe.mainMenu = (UIMenu)null;
                FastWardrobe.modMenuPool = (MenuPool)null;
                Common.followCamera = false;
            }
        }
        public static void Menu2(Ped Player)
        {

            if (FastWardrobe.inHatMenu)
            {
                Function.Call(Hash.CAN_PHONE_BE_SEEN_ON_SCREEN, (InputArgument)false);
                Common.camTimer = 0;
                if (Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, (InputArgument)0, (InputArgument)177) || Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, (InputArgument)0, (InputArgument)202) || Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, (InputArgument)0, (InputArgument)25))
                {
                    Common.followCamera = false;
                    Player.Task.ClearAll();
                    FastWardrobe.inHatMenu = false;
                    FastWardrobe.mainMenu2ListString.Clear();
                    FastWardrobe.mainMenu2.Visible = false;
                    FastWardrobe.modMenuPool2.CloseAllMenus();
                    FastWardrobe.mainMenu2.Clear();
                    FastWardrobe.mainMenu2 = (UIMenu)null;
                    FastWardrobe.modMenuPool2 = (MenuPool)null;
                }
                int num45 = Common.followCamera ? 1 : 0;
                if (FastWardrobe.modMenuPool2 != null)
                {
                    FastWardrobe.modMenuPool2.ProcessMenus();
                    FastWardrobe.modMenuPool2.ProcessMouse();
                    FastWardrobe.modMenuPool2.MouseEdgeEnabled = true;
                    if (!FastWardrobe.modMenuPool2.IsAnyMenuOpen())
                    {
                        if (FastWardrobe.mainMenu2 != null)
                            FastWardrobe.mainMenu2.Visible = true;
                        else
                            FastWardrobe.Setup2(Player);
                    }
                }
                else
                    FastWardrobe.Setup2(Player);
            }
            else if (FastWardrobe.modMenuPool2 != null && FastWardrobe.mainMenu2 != null)
            {
                FastWardrobe.mainMenu2ListString.Clear();
                FastWardrobe.mainMenu2.Visible = false;
                FastWardrobe.modMenuPool2.CloseAllMenus();
                FastWardrobe.mainMenu2.Clear();
                FastWardrobe.mainMenu2 = (UIMenu)null;
                FastWardrobe.modMenuPool2 = (MenuPool)null;
                Common.followCamera = false;
            }
        }




        public static void Setup(Ped ped)
        {
            Ped player = ped;
            FastWardrobe.modMenuPool = new MenuPool();
            FastWardrobe.mainMenu = new UIMenu("Glove Menu", "Select option");
            FastWardrobe.modMenuPool.Add(FastWardrobe.mainMenu);
            FastWardrobe.mainMenu.OnMenuClose += new MenuCloseEvent(FastWardrobe.onMenuClose);
            UIMenuColoredItem uiMenu1 = new UIMenuColoredItem("Player's ~y~Gloves", FastWardrobe.btnColor1, FastWardrobe.btnColor2);
            UIMenuColoredItem uiMenu2 = new UIMenuColoredItem("Disposable ~b~Latex", FastWardrobe.btnColor1, FastWardrobe.btnColor2);
            UIMenuColoredItem RemoveGloves = new UIMenuColoredItem("Remove Gloves", FastWardrobe.btnColor1, FastWardrobe.btnColor2);
            UIMenuColoredItem CloseMenu = new UIMenuColoredItem("Exit", Color.Transparent, Color.GhostWhite);
            CloseMenu.SetRightBadge(UIMenuItem.BadgeStyle.Lock);
            CloseMenu.TextColor = FastWardrobe.btnTextColor1;
            CloseMenu.HighlightedTextColor = FastWardrobe.btnTextColor2;
            RemoveGloves.SetRightBadge(UIMenuItem.BadgeStyle.Clothes);
            RemoveGloves.TextColor = FastWardrobe.btnTextColor1;
            RemoveGloves.HighlightedTextColor = FastWardrobe.btnTextColor2;
        

           
            if (!FastWardrobe.mainMenu.MenuItems.Contains((UIMenuItem)uiMenu1))
                FastWardrobe.mainMenu.AddItem((UIMenuItem)uiMenu1);
            if (!FastWardrobe.mainMenu.MenuItems.Contains((UIMenuItem)uiMenu2))
                FastWardrobe.mainMenu.AddItem((UIMenuItem)uiMenu2);
            if (!FastWardrobe.mainMenu.MenuItems.Contains((UIMenuItem)RemoveGloves))
                FastWardrobe.mainMenu.AddItem((UIMenuItem)RemoveGloves);
            if (!FastWardrobe.mainMenu.MenuItems.Contains((UIMenuItem)CloseMenu))
                FastWardrobe.mainMenu.AddItem((UIMenuItem)CloseMenu);
            FastWardrobe.mainMenu.OnItemSelect += (ItemSelectEvent)((sender, item, index) =>
            {
                Model model;
                /*
                if (item == RemoveArmor)
                {
                    if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                    {
                        //armorlevel = player.Armor;
                        FastWardrobe.inMenu = false;
                        player.Task.ClearAll();



                        Vest.mainMenu.RefreshIndex();
                        Vest.modMenuPool.CloseAllMenus();
                        //Vest.bagRemove(Vest.bagModelReturn(ped), ped);
                    }
                    //else
                    //  Main.Notify("~r~You cant stash your bag here", "IBAG", (int)byte.MaxValue, 0, 0, NotificationIcon.Ammunation);
                }
                */
                if (item == uiMenu1)
                {
                    if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                    {


                        Common.inMainMenu = false;
                        InventoryBag.checkEquipedGear(player);
                        player.Task.ClearAll();
                        Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                        Script.Wait(100);
                        HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                        string animDic = "switch@michael@closet";
                        string animName = "closet_c";
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                            FastWardrobe.PropsControlFunc(player, "MICHAELES GLOVES", 1, animDic, animName, 2000);
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                            FastWardrobe.PropsControlFunc(player, "FRANKLINS GLOVES", 1, animDic, animName, 2000);
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                            FastWardrobe.PropsControlFunc(player, "TREVORS GLOVES", 1, animDic, animName, 2000);
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                        {
                            FastWardrobe.PropsControlFunc(player, "MPS GLOVES", 1, animDic, animName, 2000);
                            
                        }
                        else
                            model = player.Model;

                    }


                    FastWardrobe.inMenu = false;
                    //player.Task.ClearAll();
                    FastWardrobe.modMenuPool.CloseAllMenus();
                    //Vest.bagRemove(Vest.bagModelReturn(ped), ped);
                }
                //else
                //  Main.Notify("~r~You cant stash your bag here", "IBAG", (int)byte.MaxValue, 0, 0, NotificationIcon.Ammunation);

                if (item == uiMenu2)
                {
                    if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                    {

                        int gloves = FastWardrobe.getGloveCount(player, "Gloves");

                        if (gloves == 0)
                            return;
                        gloves--;
                        FastWardrobe.SaveGloves(player, "Gloves", gloves);
                        Common.inMainMenu = false;
                        InventoryBag.checkEquipedGear(player);
                        player.Task.ClearAll();
                        Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                        Script.Wait(100);
                        HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                        string animDic = "switch@michael@closet";
                        string animName = "closet_c";
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                            FastWardrobe.PropsControlFunc(player, "MICHAELES LATEX GLOVES", 1, animDic, animName, 2000);
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                            FastWardrobe.PropsControlFunc(player, "FRANKLINS LATEX GLOVES", 1, animDic, animName, 2000);
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                            FastWardrobe.PropsControlFunc(player, "TREVORS LATEX GLOVES", 1, animDic, animName, 2000);
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                        {
                            
                            FastWardrobe.PropsControlFunc(player, "MPS GLOVES", 1, animDic, animName, 2000);
                        }
                        

                        FastWardrobe.inMenu = false;
                        FastWardrobe.modMenuPool.CloseAllMenus();

                    }
                }
                if (item == RemoveGloves)
                {
                    if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                    {
                        Common.inMainMenu = false;
                        InventoryBag.checkEquipedGear(player);
                        player.Task.ClearAll();
                        Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                        Script.Wait(100);
                        HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                        player.Task.PlayAnimation("switch@michael@closet", "closet_c", 4f, 2000, AnimationFlags.UpperBodyOnly | AnimationFlags.Secondary);
                        Function.Call(Hash.SET_PED_COMPONENT_VARIATION, (InputArgument)(Entity)player, (InputArgument)5, (InputArgument)0, (InputArgument)0);



                        FastWardrobe.inMenu = false;
                        FastWardrobe.modMenuPool.CloseAllMenus();

                    }
                }

                //   FastWardrobe.gloveCount--;
                //   FastWardrobe.SaveGloves(player, "Gloves", FastWardrobe.gloveCount);
                //   FastWardrobe.mainMenu.RefreshIndex();
                //   FastWardrobe.inMenu = false;
                //   FastWardrobe.modMenuPool.CloseAllMenus();


                /*  if (item == LoadOutfit && (Entity)Vest.bagModelReturn(ped) != (Entity)null)
                    {
                        Vest.modMenuPool.CloseAllMenus();
                        Vest.inMenu = false;
                        Vest.LoadOutfitFunc(ped);
                    }
                    if (item == ChangeBagPosition && (Entity)Vest.bagModelReturn(ped) != (Entity)null)
                    {

                        Vest.modMenuPool.CloseAllMenus();
                        Vest.inMenu = false;
                    }*/
                if (item != CloseMenu) //|| !((Entity)Vest.bagModelReturn(ped) != (Entity)null))
                    return;
                FastWardrobe.mainMenuListString.Clear();
                FastWardrobe.inMenu = false;
                //Vest.weaponInventoryAnim(Vest.bagModelReturn(player), player);
            });
        }





        public static void Setup2(Ped ped)
        {
            Ped player = ped;
            FastWardrobe.modMenuPool2 = new MenuPool();
            FastWardrobe.mainMenu2 = new UIMenu("Hat Menu", "Select option");
            FastWardrobe.modMenuPool2.Add(FastWardrobe.mainMenu2);
            FastWardrobe.mainMenu2.OnMenuClose += new MenuCloseEvent(FastWardrobe.onMenuClose2);
            UIMenu uiMenu1 = new UIMenu("Owned Headwear: ", "Select Item");
            UIMenuColoredItem RemoveHeadwear = new UIMenuColoredItem("Take off headwear", FastWardrobe.btnColor1, FastWardrobe.btnColor2);
            UIMenuColoredItem CloseMenu = new UIMenuColoredItem("Exit", Color.Transparent, Color.GhostWhite);
            UIMenuColoredItem OwnedHeadwear = new UIMenuColoredItem("Owned Headwear", Color.Transparent, Color.GhostWhite);
            UIMenuColoredItem SelectHeadwear = new UIMenuColoredItem("Select Headwear", Color.Transparent, Color.GhostWhite);

            UIMenuColoredItem Headwear1 = new UIMenuColoredItem("Headwear 1", Color.Transparent, Color.GhostWhite);
            UIMenuColoredItem Headwear2 = new UIMenuColoredItem("Headwear 2", Color.Transparent, Color.GhostWhite);
            UIMenuColoredItem Headwear3 = new UIMenuColoredItem("Headwear 3", Color.Transparent, Color.GhostWhite);
            UIMenuColoredItem Headwear4 = new UIMenuColoredItem("Headwear 4", Color.Transparent, Color.GhostWhite);
            UIMenuColoredItem Headwear5 = new UIMenuColoredItem("Headwear 5", Color.Transparent, Color.GhostWhite);
            UIMenuColoredItem Headwear6 = new UIMenuColoredItem("Headwear 6", Color.Transparent, Color.GhostWhite);
            UIMenuColoredItem Headwear7 = new UIMenuColoredItem("Headwear 7", Color.Transparent, Color.GhostWhite);



            OwnedHeadwear.SetRightBadge(UIMenuItem.BadgeStyle.Clothes);
            OwnedHeadwear.TextColor = FastWardrobe.btnTextColor1;
            OwnedHeadwear.HighlightedTextColor = FastWardrobe.btnTextColor2;
            SelectHeadwear.SetRightBadge(UIMenuItem.BadgeStyle.Clothes);
            SelectHeadwear.TextColor = FastWardrobe.btnTextColor1;
            SelectHeadwear.HighlightedTextColor = FastWardrobe.btnTextColor2;

            CloseMenu.SetRightBadge(UIMenuItem.BadgeStyle.Lock);
            CloseMenu.TextColor = FastWardrobe.btnTextColor1;
            CloseMenu.HighlightedTextColor = FastWardrobe.btnTextColor2;
            RemoveHeadwear.SetRightBadge(UIMenuItem.BadgeStyle.Clothes);
            RemoveHeadwear.TextColor = FastWardrobe.btnTextColor1;
            RemoveHeadwear.HighlightedTextColor = FastWardrobe.btnTextColor2;



            /*
            if (!FastWardrobe.mainMenu2ListString.Contains((object)uiMenu1))
            {
                FastWardrobe.mainMenu2ListString.Add((object)uiMenu1);
                UIMenu uiMenu4 = FastWardrobe.modMenuPool2.AddSubMenu(FastWardrobe.mainMenu2, "Auxillary");
                FastWardrobe.mainMenu2.CurrentSelection = 0;
                //uiMenu1 = FastWardrobe.modMenuPool2.AddSubMenu(FastWardrobe.mainMenu2, "Owned headwear:");
                //FastWardrobe.mainMenu2ListString.Add((object)uiMenu1);

            }
            */
            if (!FastWardrobe.mainMenu2ListString.Contains((object)uiMenu1))
            {
                FastWardrobe.mainMenu2ListString.Add((object)uiMenu1);
                UIMenu uiMenu2 = FastWardrobe.modMenuPool2.AddSubMenu(FastWardrobe.mainMenu2, "Owned Headwear");

                //UIMenu uiMenu4 = FastWardrobe.modMenuPool2.AddSubMenu(FastWardrobe.mainMenu2, "Auxillary");
                //FastWardrobe.mainMenu2.CurrentSelection = 0;
                FastWardrobe.mainMenu2.CurrentSelection = 0;
                //uiMenu1 = FastWardrobe.modMenuPool2.AddSubMenu(FastWardrobe.mainMenu2, "Owned headwear:");
                //FastWardrobe.mainMenu2ListString.Add((object)uiMenu1);


                /*
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)Headwear1))
                    uiMenu2.AddItem((UIMenuItem)Headwear1);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)Headwear2))
                    uiMenu2.AddItem((UIMenuItem)Headwear2);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)Headwear3))
                    uiMenu2.AddItem((UIMenuItem)Headwear3);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)Headwear4))
                    uiMenu2.AddItem((UIMenuItem)Headwear4);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)Headwear5))
                    uiMenu2.AddItem((UIMenuItem)Headwear5);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)Headwear6))
                    uiMenu2.AddItem((UIMenuItem)Headwear6);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)Headwear7))
                    uiMenu2.AddItem((UIMenuItem)Headwear7);
                */
                
                

                UIMenuCheckboxItem menuCheckboxItem = new UIMenuCheckboxItem(Headwear1.Text, false);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)menuCheckboxItem))
                    uiMenu2.AddItem((UIMenuItem)menuCheckboxItem);
                UIMenuCheckboxItem menuCheckboxItem2 = new UIMenuCheckboxItem(Headwear2.Text, false);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)menuCheckboxItem2))
                    uiMenu2.AddItem((UIMenuItem)menuCheckboxItem2);
                UIMenuCheckboxItem menuCheckboxItem3 = new UIMenuCheckboxItem(Headwear3.Text, false);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)menuCheckboxItem3))
                    uiMenu2.AddItem((UIMenuItem)menuCheckboxItem3);
                UIMenuCheckboxItem menuCheckboxItem4 = new UIMenuCheckboxItem(Headwear4.Text, false);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)menuCheckboxItem4))
                    uiMenu2.AddItem((UIMenuItem)menuCheckboxItem4);
                UIMenuCheckboxItem menuCheckboxItem5 = new UIMenuCheckboxItem(Headwear5.Text, false);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)menuCheckboxItem5))
                    uiMenu2.AddItem((UIMenuItem)menuCheckboxItem5);
                UIMenuCheckboxItem menuCheckboxItem6 = new UIMenuCheckboxItem(Headwear6.Text, false);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)menuCheckboxItem6))
                    uiMenu2.AddItem((UIMenuItem)menuCheckboxItem6);
                UIMenuCheckboxItem menuCheckboxItem7 = new UIMenuCheckboxItem(Headwear7.Text, false);
                if (!uiMenu2.MenuItems.Contains((UIMenuItem)menuCheckboxItem7))
                    uiMenu2.AddItem((UIMenuItem)menuCheckboxItem7);

                if (!uiMenu2.MenuItems.Contains((UIMenuItem)SelectHeadwear))
                    uiMenu2.AddItem((UIMenuItem)SelectHeadwear);

                

                /*
                uiMenu2.OnItemSelect += (ItemSelectEvent)((sender, item, index) =>
                {


                    Model model;



                    if (item == Headwear1)
                    {
                        if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                        {


                            Common.inMainMenu = false;
                            //InventoryBag.checkEquipedGear(player);
                            player.Task.ClearAll();
                            Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                            Script.Wait(100);
                            HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                            string animDic = "anim@mp_player_intupperface_palm";
                            string animName = "exit";
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                FastWardrobe.PropsControlFunc(player, "MICHAELES HAT", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                FastWardrobe.PropsControlFunc(player, "FRANKLINS HAT", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                FastWardrobe.PropsControlFunc(player, "TREVORS HAT", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                            {
                                FastWardrobe.PropsControlFunc(player, "MPS HAT", 2, animDic, animName, 2000);

                            }
                            else
                                model = player.Model;

                        }

                    }

                    if (item == Headwear2)
                    {
                        if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                        {


                            Common.inMainMenu = false;
                            //InventoryBag.checkEquipedGear(player);
                            player.Task.ClearAll();
                            Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                            Script.Wait(100);
                            HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                            string animDic = "anim@mp_player_intupperface_palm";
                            string animName = "exit";
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                FastWardrobe.PropsControlFunc(player, "MICHAELES HAT 2", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                FastWardrobe.PropsControlFunc(player, "FRANKLINS HAT 2", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                FastWardrobe.PropsControlFunc(player, "TREVORS HAT 2", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                            {
                                FastWardrobe.PropsControlFunc(player, "MPS HAT", 2, animDic, animName, 2000);

                            }
                            else
                                model = player.Model;

                        }
                    }

                    if (item == Headwear3)
                    {
                        if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                        {


                            Common.inMainMenu = false;
                            //InventoryBag.checkEquipedGear(player);
                            player.Task.ClearAll();
                            Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                            Script.Wait(100);
                            HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                            string animDic = "anim@mp_player_intupperface_palm";
                            string animName = "exit";
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                FastWardrobe.PropsControlFunc(player, "MICHAELES HAT 3", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                FastWardrobe.PropsControlFunc(player, "FRANKLINS HAT 3", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                FastWardrobe.PropsControlFunc(player, "TREVORS HAT 3", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                            {
                                FastWardrobe.PropsControlFunc(player, "MPS HAT", 2, animDic, animName, 2000);

                            }
                            else
                                model = player.Model;

                        }
                    }

                    if (item == Headwear4)
                    {
                        if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                        {


                            Common.inMainMenu = false;
                            //InventoryBag.checkEquipedGear(player);
                            player.Task.ClearAll();
                            Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                            Script.Wait(100);
                            HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                            string animDic = "anim@mp_player_intupperface_palm";
                            string animName = "exit";
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                FastWardrobe.PropsControlFunc(player, "MICHAELES HAT 4", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                FastWardrobe.PropsControlFunc(player, "FRANKLINS HAT 4", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                FastWardrobe.PropsControlFunc(player, "TREVORS HAT 4", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                            {
                                FastWardrobe.PropsControlFunc(player, "MPS HAT", 2, animDic, animName, 2000);

                            }
                            else
                                model = player.Model;

                        }
                    }

                    if (item == Headwear5)
                    {
                        if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                        {


                            Common.inMainMenu = false;
                            //InventoryBag.checkEquipedGear(player);
                            player.Task.ClearAll();
                            Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                            Script.Wait(100);
                            HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                            string animDic = "anim@mp_player_intupperface_palm";
                            string animName = "exit";
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                FastWardrobe.PropsControlFunc(player, "MICHAELES HAT 5", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                FastWardrobe.PropsControlFunc(player, "FRANKLINS HAT 5", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                FastWardrobe.PropsControlFunc(player, "TREVORS HAT 5", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                            {
                                FastWardrobe.PropsControlFunc(player, "MPS HAT", 2, animDic, animName, 2000);

                            }
                            else
                                model = player.Model;

                        }
                    }

                    if (item == Headwear6)
                    {
                        if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                        {


                            Common.inMainMenu = false;
                            //InventoryBag.checkEquipedGear(player);
                            player.Task.ClearAll();
                            Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                            Script.Wait(100);
                            HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                            string animDic = "anim@mp_player_intupperface_palm";
                            string animName = "exit";
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                FastWardrobe.PropsControlFunc(player, "MICHAELES HAT 6", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                FastWardrobe.PropsControlFunc(player, "FRANKLINS HAT 6", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                FastWardrobe.PropsControlFunc(player, "TREVORS HAT 6", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                            {
                                FastWardrobe.PropsControlFunc(player, "MPS HAT", 2, animDic, animName, 2000);

                            }
                            else
                                model = player.Model;

                        }
                    }

                    if (item == Headwear7)
                    {
                        if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                        {


                            Common.inMainMenu = false;
                            //InventoryBag.checkEquipedGear(player);
                            player.Task.ClearAll();
                            Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                            Script.Wait(100);
                            HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                            string animDic = "anim@mp_player_intupperface_palm";
                            string animName = "exit";
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                FastWardrobe.PropsControlFunc(player, "MICHAELES HAT 7", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                FastWardrobe.PropsControlFunc(player, "FRANKLINS HAT 7", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                FastWardrobe.PropsControlFunc(player, "TREVORS HAT 7", 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                            {
                                FastWardrobe.PropsControlFunc(player, "MPS HAT", 2, animDic, animName, 2000);

                            }
                            else
                                model = player.Model;

                        }
                    }





                    if (item != SelectHeadwear)
                        return;


                    FastWardrobe.modMenuPool2.CloseAllMenus();
                    FastWardrobe.inHatMenu = false;

                }
                );
                */
                uiMenu2.OnItemSelect += (ItemSelectEvent)((sender, item, index) =>
                {


                    if (item != SelectHeadwear)
                        return;

                    
                    Model model;
                    {

                        if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                        {


                            Common.inMainMenu = false;
                            player.Task.ClearAll();
                            Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                            Script.Wait(100);
                            HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                            string animDic = "anim@mp_player_intupperface_palm";
                            string animName = "exit";
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                FastWardrobe.PropsControlFunc(player, hat, 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                FastWardrobe.PropsControlFunc(player, hat, 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                FastWardrobe.PropsControlFunc(player, hat, 2, animDic, animName, 2000);
                            model = player.Model;
                            if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                            {
                                FastWardrobe.PropsControlFunc(player, hat, 2, animDic, animName, 2000);

                            }
                            else
                                model = player.Model;

                        }

                    }


                    FastWardrobe.modMenuPool2.CloseAllMenus();
                    FastWardrobe.inHatMenu = false;
                });

                uiMenu2.OnCheckboxChange += (CheckboxChangeEvent)((sender, item, index) =>
                {

                    Model model;
                    if (item.Checked)
                    {
                        if (item == menuCheckboxItem)
                        {
                            if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                            {


                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                    hat = "MICHAELES HAT";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                    hat = "FRANKLINS HAT";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                    hat = "TREVORS HAT";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                                {
                                    hat = "MPS HAT";
                                }
                                else
                                    model = player.Model;

                            }

                        }
                        else
                        if (item == menuCheckboxItem2)
                        {
                            if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                            {


                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                    hat = "MICHAELES HAT 2";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                    hat = "FRANKLINS HAT 2";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                    hat = "TREVORS HAT 2";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                                {
                                    hat = "MPS HAT 2";
                                }
                                else
                                    model = player.Model;

                            }
                        }
                        else
                        if (item == menuCheckboxItem3)
                        {
                            if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                            {


                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                    hat = "MICHAELES HAT 3";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                    hat = "FRANKLINS HAT 3";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                    hat = "TREVORS HAT 3";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                                {
                                    hat = "MPS HAT 3";
                                }
                                else
                                    model = player.Model;

                            }
                        }
                        else
                        if (item == menuCheckboxItem4)
                        {
                            if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                            {


                         
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                    hat = "MICHAELES HAT 4";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                    hat = "FRANKLINS HAT 4";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                    hat = "TREVORS HAT 4";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                                {
                                    hat = "MPS HAT 4";
                                }
                                else
                                    model = player.Model;

                            }
                        }
                        else
                        if (item == menuCheckboxItem5)
                        {
                            if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                            {


                                
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                    hat = "MICHAELES HAT 5";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                    hat = "FRANKLINS HAT 5";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                    hat = "TREVORS HAT 5";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                                {
                                    hat = "MPS HAT 5";
                                }
                                else
                                    model = player.Model;

                            }
                        }
                        else
                        if (item == menuCheckboxItem6)
                        {
                            if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                            {

                                
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                    hat = "MICHAELES HAT 6";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                    hat = "FRANKLINS HAT 6";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                    hat = "TREVORS HAT 6";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                                {
                                    hat = "MPS HAT 6";
                                }
                                else
                                    model = player.Model;

                            }
                        }
                        else
                        if (item == menuCheckboxItem7)
                        {
                            if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                            {


                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                                    hat = "MICHAELES HAT 7";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                                    hat = "FRANKLINS HAT 7";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                                    hat = "TREVORS HAT 7";
                                model = player.Model;
                                if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                                {
                                    hat = "MPS HAT 7";
                                }
                                else
                                    model = player.Model;

                            }
                        }



                    }
                    else
                    {
                        
                    }
                });


            }

                if (!FastWardrobe.mainMenu2.MenuItems.Contains((UIMenuItem)RemoveHeadwear))
                FastWardrobe.mainMenu2.AddItem((UIMenuItem)RemoveHeadwear);
            if (!FastWardrobe.mainMenu2.MenuItems.Contains((UIMenuItem)CloseMenu))
                FastWardrobe.mainMenu2.AddItem((UIMenuItem)CloseMenu);
            FastWardrobe.mainMenu2.OnItemSelect += (ItemSelectEvent)((sender, item, index) =>
            {
                Model model;

                if (item == RemoveHeadwear)
                {
                    if (!ped.IsSittingInVehicle() || ped.IsSittingInVehicle() && !ped.CurrentVehicle.IsBicycle && !ped.CurrentVehicle.IsBike && !ped.CurrentVehicle.IsQuadBike)
                    {

                        Common.inMainMenu = false;
                        InventoryBag.checkEquipedGear(player);
                        player.Task.ClearAll();
                        Function.Call(Hash.SET_CURRENT_PED_WEAPON, (InputArgument)(Entity)player, (InputArgument)2725352035U, (InputArgument)true);
                        Script.Wait(100);
                        HTools.Main.soundFX(player, "noise.wav", Common.assetFolder, 10f);
                        string animDic = "anim@mp_player_intupperface_palm";
                        string animName = "exit";
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("PLAYER_ZERO"))
                            FastWardrobe.PropsControlFunc(player, "MICHAELES HAT", 2, animDic, animName, 2000);
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("PLAYER_ONE"))
                            FastWardrobe.PropsControlFunc(player, "FRANKLINS HAT", 2, animDic, animName, 2000);
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("PLAYER_TWO"))
                            FastWardrobe.PropsControlFunc(player, "TREVORS HAT", 2, animDic, animName, 2000);
                        model = player.Model;
                        if (model.Hash == HTools.Main.GetHashKey("mp_m_freemode_01"))
                        {
                            FastWardrobe.PropsControlFunc(player, "MPS HAT", 2, animDic, animName, 2000);

                        }
                        else
                            model = player.Model;
                        

                    }

                    FastWardrobe.inHatMenu = false;
                    FastWardrobe.modMenuPool2.CloseAllMenus();
                }


                if (item != CloseMenu) 
                    return;
                FastWardrobe.mainMenu2ListString.Clear();
                FastWardrobe.inHatMenu = false;
            });
        }





        public static void onMenuClose(UIMenu sender)
        {
            if (FastWardrobe.modMenuPool.IsAnyMenuOpen())
                return;
            FastWardrobe.modMenuPool.CloseAllMenus();
            FastWardrobe.inMenu = false;
        }
        public static void onMenuClose2(UIMenu sender)
        {
            if (FastWardrobe.modMenuPool2.IsAnyMenuOpen())
                return;
            FastWardrobe.modMenuPool2.CloseAllMenus();
            FastWardrobe.inHatMenu = false;
        }

        public static void SaveGloves(Ped ped, string elem, int num)
        {
            if (ped == null || !ped.Exists()) return;

            string name = ((PedHash)ped.Model).ToString();
            if (char.IsDigit(name[0]))
                name = "CustomPed_" + name;

            XElement weaponList = Common.doc.Element("WeaponList");
            XElement pedElement = weaponList?.Element(name);
            if (pedElement == null)
            {
                pedElement = new XElement(name);
                weaponList.Add(pedElement);
                Common.saveDoc();
            }

            XElement suppliesElement = pedElement.Element("Supplies");
            if (suppliesElement == null)
            {
                suppliesElement = new XElement("Supplies");
                pedElement.Add(suppliesElement);
                Common.saveDoc();
            }

            XElement itemElement = suppliesElement.Element(elem);
            if (itemElement == null)
            {
                itemElement = new XElement(elem);
                suppliesElement.Add(itemElement);
            }

            XElement countElement = itemElement.Element("Count");
            if (countElement == null)
            {
                countElement = new XElement("Count", num);
                itemElement.Add(countElement);
            }
            else
            {
                countElement.Value = num.ToString();
            }

            Common.saveDoc();
            FastWardrobe.areglovesbought = true;
        }


        public static int getGloveCount(Ped ped, string elem)
        {
            string name = ((PedHash)ped.Model).ToString();
            if (char.IsDigit(name[0]))
                name = "CustomPed_" + name;

            XElement weaponList = Common.doc.Element("WeaponList");
            XElement pedElement = weaponList?.Element(name);
            XElement suppliesElement = pedElement?.Element("Supplies");
            XElement itemElement = suppliesElement?.Element(elem);
            XElement countElement = itemElement?.Element("Count");

            if (countElement != null && int.TryParse(countElement.Value, out int plates))
                return plates;

            return 0;
        }

        public static bool HasGloveCount(Ped ped, string elem)
        {
            string name = ((PedHash)ped.Model).ToString();
            if (char.IsDigit(name[0]))
                name = "CustomPed_" + name;

            XElement weaponList = Common.doc.Element("WeaponList");
            XElement pedElement = weaponList?.Element(name);
            XElement suppliesElement = pedElement?.Element("Supplies");
            XElement itemElement = suppliesElement?.Element(elem);
            XElement countElement = itemElement?.Element("Count");

            if (countElement != null && int.TryParse(countElement.Value, out int gloves) && gloves > 0)
            {
                
                if (gloves == FastWardrobe.glovesCountMax)
                    FastWardrobe.areglovesbought = true;
                return true;

            }

            return false;
        }



        public static void PropsControlFunc(
          Ped ped,
          string section,
          int type,
          string animDic,
          string animName,
          int animDuration,
          bool hideHairs = false,
          bool hideBeard = false)
        {
            int num1 = Common.config.GetValue<int>(section, "COMPONENTID", 0);
            int num2 = Common.config.GetValue<int>(section, "MODEL", 0);
            int num3 = Common.config.GetValue<int>(section, "TEXTURE", 0);
            ped.Task.PlayAnimation(animDic, animName, 4f, animDuration, AnimationFlags.UpperBodyOnly | AnimationFlags.Secondary);
            if (type == 1)
            {
                if (Function.Call<int>(Hash.GET_PED_DRAWABLE_VARIATION, (InputArgument)(Entity)ped, (InputArgument)num1) != num2 || Function.Call<int>(Hash.GET_PED_TEXTURE_VARIATION, (InputArgument)(Entity)ped, (InputArgument)num1) != num3)
                {
                    if (hideBeard)
                    {
                        int num4 = Function.Call<int>(Hash.GET_PED_DRAWABLE_VARIATION, (InputArgument)(Entity)ped, (InputArgument)1);
                        Function.Call(Hash.SET_PED_COMPONENT_VARIATION, (InputArgument)(Entity)ped, (InputArgument)1, (InputArgument)num4, (InputArgument)1);
                    }
                    if (hideHairs)
                    {
                        int num5 = Function.Call<int>(Hash.GET_PED_DRAWABLE_VARIATION, (InputArgument)(Entity)ped, (InputArgument)2);
                        Function.Call(Hash.SET_PED_COMPONENT_VARIATION, (InputArgument)(Entity)ped, (InputArgument)2, (InputArgument)num5, (InputArgument)1);
                    }
                    if (Function.Call<bool>(Hash.IS_PED_COMPONENT_VARIATION_VALID, (InputArgument)(Entity)ped, (InputArgument)num1, (InputArgument)num2, (InputArgument)num3))
                    {
                        Function.Call(Hash.SET_PED_COMPONENT_VARIATION, (InputArgument)(Entity)ped, (InputArgument)num1, (InputArgument)num2, (InputArgument)num3);
                    }
                    else
                    {
                        Function.Call(Hash.SET_TEXT_COLOUR, (InputArgument)(int)byte.MaxValue, (InputArgument)(int)sbyte.MaxValue, (InputArgument)80, (InputArgument)100);
                        Notification.Show("Invalid Component number", true);
                    }
                }
                else
                {
                    if (hideBeard)
                    {
                        int num6 = Function.Call<int>(Hash.GET_PED_DRAWABLE_VARIATION, (InputArgument)(Entity)ped, (InputArgument)1);
                        Function.Call(Hash.SET_PED_COMPONENT_VARIATION, (InputArgument)(Entity)ped, (InputArgument)1, (InputArgument)num6, (InputArgument)0);
                    }
                    if (hideHairs)
                    {
                        int num7 = Function.Call<int>(Hash.GET_PED_DRAWABLE_VARIATION, (InputArgument)(Entity)ped, (InputArgument)2);
                        Function.Call(Hash.SET_PED_COMPONENT_VARIATION, (InputArgument)(Entity)ped, (InputArgument)2, (InputArgument)num7, (InputArgument)0);
                    }
                    num1 = Common.config.GetValue<int>(section, "OFFCOMPONENTID", 0);
                    num2 = Common.config.GetValue<int>(section, "OFFMODEL", 0);
                    num3 = Common.config.GetValue<int>(section, "OFFTEXTURE", 0);
                    if (Function.Call<bool>(Hash.IS_PED_COMPONENT_VARIATION_VALID, (InputArgument)(Entity)ped, (InputArgument)num1, (InputArgument)num2, (InputArgument)num3))
                    {
                        Function.Call(Hash.SET_PED_COMPONENT_VARIATION, (InputArgument)(Entity)ped, (InputArgument)num1, (InputArgument)num2, (InputArgument)num3);
                    }
                    else
                    {
                        Function.Call(Hash.SET_TEXT_COLOUR, (InputArgument)(int)byte.MaxValue, (InputArgument)(int)sbyte.MaxValue, (InputArgument)80, (InputArgument)100);
                        Notification.Show("Invalid Component number", true);
                    }
                }
            }
            if (type != 2)
                return;
            if (Function.Call<int>(Hash.GET_PED_PROP_INDEX, (InputArgument)(Entity)ped, (InputArgument)num1) != num2)
            {
                if (Function.Call<int>(Hash.GET_PED_PROP_TEXTURE_INDEX, (InputArgument)(Entity)ped, (InputArgument)num1) != num3)
                {
                    try
                    {
                        Function.Call(Hash.SET_PED_PROP_INDEX, (InputArgument)(Entity)ped, (InputArgument)num1, (InputArgument)num2, (InputArgument)num3, (InputArgument)false);
                        return;
                    }
                    catch
                    {
                        Function.Call(Hash.SET_TEXT_COLOUR, (InputArgument)(int)byte.MaxValue, (InputArgument)(int)sbyte.MaxValue, (InputArgument)80, (InputArgument)100);
                        Notification.Show("Invalid Prop number", true);
                        return;
                    }
                }
            }
            Function.Call(Hash.CLEAR_PED_PROP, (InputArgument)(Entity)ped, (InputArgument)num1);
        }
    }
}
