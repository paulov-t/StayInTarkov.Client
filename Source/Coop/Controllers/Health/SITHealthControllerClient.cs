using BepInEx.Logging;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;

namespace StayInTarkov.Coop.Controllers.Health
{
    internal sealed class SITHealthControllerClient
        : ActiveHealthController
    {
        ManualLogSource BepInLogger { get; }

        //public override bool _sendNetworkSyncPackets => false;

        public SITHealthControllerClient(Profile.ProfileHealthInfo healthInfo, EFT.Player player, InventoryController inventoryController, SkillManager skillManager)
            : base(player, healthInfo, inventoryController, skillManager)
        {
            BepInLogger = BepInEx.Logging.Logger.CreateLogSource(nameof(SITHealthControllerClient));
            BepInLogger.LogInfo(nameof(SITHealthControllerClient));
        }

        public override void SendNetworkSyncPacket(HealthSyncPacket packet)
        {
            // Do nothing
        }

        public override bool ApplyItem(Item item, GStruct375<EBodyPart> bodyPart, float? amount = null)
        {
            return false;
        }

        public override bool ApplyItem(Item item, EBodyPart bodyPart, float? amount = null)
        {
            return false;
        }

        public override void CancelApplyingItem()
        {
        }
    }


}
