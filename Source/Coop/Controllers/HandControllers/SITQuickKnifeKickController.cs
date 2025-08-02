using BepInEx.Logging;
using EFT.InventoryLogic;
using StayInTarkov.Coop.NetworkPacket.Player.Weapons;
using StayInTarkov.Networking;
using System;
using static EFT.Player;

namespace StayInTarkov.Coop.Controllers.HandControllers
{
    public class SITQuickKnifeKickController : QuickKnifeKickController
    {
        ManualLogSource BepInLogger = BepInEx.Logging.Logger.CreateLogSource(nameof(SITQuickKnifeKickController));

        public override void Spawn(float animationSpeed, Action callback)
        {
            BepInLogger.LogDebug($"{nameof(SITQuickKnifeKickController)}:{nameof(Spawn)}");
            base.Spawn(animationSpeed, callback);
        }

        public override void Drop(float animationSpeed, Action callback, bool fastDrop = false, Item nextControllerItem = null)
        {
            base.Drop(animationSpeed, callback, fastDrop, nextControllerItem);
            BepInLogger.LogDebug($"{nameof(SITQuickKnifeKickController)}:{nameof(Drop)}");
        }

        public override void Loot(bool p)
        {
            LootPacket packet = new(_player.ProfileId, p);
            GameClient.SendData(packet.Serialize());
            base.Loot(p);
        }

        public override void Pickup(bool p)
        {
            PickupPacket packet = new(_player.ProfileId, p);
            GameClient.SendData(packet.Serialize());
            base.Pickup(p);
        }
    }
}
