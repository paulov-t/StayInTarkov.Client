using BepInEx.Logging;
using EFT;
using EFT.InventoryLogic;

namespace StayInTarkov.Coop.Controllers.Health
{
    internal sealed class SITHealthControllerClient
        // Paulov: This should be ActiveHealthController. However, a lot of the patches use PlayerHealthController, need to fix
        : PlayerHealthController
    //: ActiveHealthController
    {
        ManualLogSource BepInLogger { get; }

        public SITHealthControllerClient(Profile.ProfileHealthInfo healthInfo, EFT.Player player, InventoryController inventoryController, SkillManager skillManager)
            : base(healthInfo, player, inventoryController, skillManager, true)
        {
            BepInLogger = BepInEx.Logging.Logger.CreateLogSource(nameof(SITHealthControllerClient));
            BepInLogger.LogInfo(nameof(SITHealthControllerClient));
        }

        public override void SendNetworkSyncPacket(HealthSyncPacket packet)
        {
            // Do nothing
        }


    }


}
