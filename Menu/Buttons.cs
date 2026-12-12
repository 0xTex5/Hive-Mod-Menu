using HMM.Classes;
using UnityEngine;
using static HMM.Menu.Main;
using static HMM.Menu.Settings;


namespace HMM.Menu
{
    public class Buttons
    {
        /*
         * Here is where all of your buttons are located.
         * To create a button, you may use the following code:
         * 
         * Move to Category:
         *   new ButtonInfo { buttonText = "Settings", method =() => currentCategory = 1, isTogglable = false, toolTip = "Opens the main settings page for the menu."},
         *   new ButtonInfo { buttonText = "Return to Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns to the main page of the menu."},
         * 
         * Togglable Mod:
         *   new ButtonInfo { buttonText = "Platforms", method =() => Movement.Platforms(), toolTip = "Spawns platforms on your hands when pressing grip."},
         *   
         * Making mods enabled by default:
         *  new ButtonInfo { buttonText = "Gunlib Fix", method =() => currentCategory = 0, isTogglable = true, toolTip = "Fixes issue With IItemp Gunlib not disabling", enabled = true },
         */

        public static void Disconnect()
        {
            Object.Destroy(menu);
            menu = null;

            Object.Destroy(reference);
            reference = null;
            NetworkSystem.Instance.ReturnToSinglePlayer();
        }

        public static ButtonInfo[][] buttons = new ButtonInfo[][]
        {
            new ButtonInfo[] { // Main Mods [0]
                new ButtonInfo { buttonText = "Settings", method =() => currentCategory = 1, isTogglable = false, toolTip = "Opens the main settings page for the menu."},
                new ButtonInfo { buttonText = "BetterSpeedBoost™", method =() => Mods.Function.SpeedBoost(), toolTip = "Speed Boost, but BETTER. Press A + Right Grip to increase speed by 1, press A + Left Grip to decrease speed by 1."},
                new ButtonInfo { buttonText = "Mega Invis Platform", method =() => Mods.Function.Platforms(), toolTip = "Spawns a giant invisible platform at your arm level with right grip."},
                new ButtonInfo { buttonText = "BetterFly™", method =() => Mods.Function.Fly(), toolTip = "The BEST fly. Combines hand fly with noclip fly. Press A to activate, change fly speed in settings"},
                new ButtonInfo { buttonText = "Yet Another Teleport Gun", method =() => Mods.Function.TeleportGun(), toolTip = "Yet Another Teleport Gun. (extremely bad) Activate with X + Right Grip, teleport with Right Trigger."},
                new ButtonInfo { buttonText = "One Punch Man", method =() => Mods.Function.OnePunchMan(), toolTip = "Everybody is One Punch Man. If someone punches/tags you, you're dead. Run."},
                new ButtonInfo { buttonText = "Random Gravity", method =() => Mods.Function.RandomGravity(), toolTip = "You have a random gravity amount set every frame."},
            },

            new ButtonInfo[] { // Settings [1]
                new ButtonInfo { buttonText = "Return to Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns to the main page of the menu."},
                new ButtonInfo { buttonText = "Right Hand", enableMethod =() => rightHanded = true, disableMethod =() => rightHanded = false, toolTip = "Puts the menu on your right hand."},
                new ButtonInfo { buttonText = "Notifications", enableMethod =() => disableNotifications = false, disableMethod =() => disableNotifications = true, enabled = !disableNotifications, toolTip = "Toggles the notifications."},
                new ButtonInfo { buttonText = "Clear Notifications", method =() => Notifications.NotifiLib.ClearAllNotifications(), isTogglable = false},
                new ButtonInfo { buttonText = "FPS Counter", enableMethod =() => fpsCounter = true, disableMethod =() => fpsCounter = false, enabled = fpsCounter, toolTip = "Toggles the FPS counter."},
                new ButtonInfo { buttonText = "Disconnect Button", enableMethod =() => disconnectButton = true, disableMethod =() => disconnectButton = false, enabled = disconnectButton, toolTip = "Toggles the disconnect button."},
                new ButtonInfo { buttonText = "Change Fly Speed", overlapText = "Change Fly Speed [Normal]", method =() => Mods.Settings.MovementSettings.ChangeFlySpeed(), isTogglable = false, toolTip = "Changes the speed of the fly mod."},
            },

            new ButtonInfo[] { // Hidden [2]
                new ButtonInfo { buttonText = "Disconnect", method =() => NetworkSystem.Instance.ReturnToSinglePlayer(), isTogglable = false, toolTip = "Disconnects you from the room."},
            }
        };
    }
}
