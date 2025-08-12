using EFT.InventoryLogic;
using StayInTarkov.Coop.Players;
using StayInTarkov.Networking;
using System.IO;

namespace StayInTarkov.Coop.NetworkPacket.Player.Weapons
{
    public sealed class ReloadMagPacket : ItemPlayerPacket
    {
        public ItemAddress ItemAddress { get; set; }

        public ReloadMagPacket() : base("", "", "", nameof(ReloadMagPacket))
        {

        }

        public ReloadMagPacket(string profileId, string itemId, ItemAddress itemAddress) : base(profileId, itemId, "", nameof(ReloadMagPacket))
        {
            ItemAddress = itemAddress;
        }

        public override byte[] Serialize()
        {
            var ms = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(ms);
            WriteHeaderAndProfileId(writer);
            writer.Write(ItemId);
            writer.Write(TimeSerializedBetter);

            // Get Descriptor
            ItemAddressHelpers.ConvertItemAddressToDescriptor(ItemAddress, out var descriptor);
            // Write bit check
            writer.Write(descriptor != null);
            // Write descriptor if its not null
            if (descriptor != null)
                SITSerialization.AddressUtils.SerializeGridItemAddressDescriptor(writer, (GridItemAddressDescriptor)descriptor);

            return ms.ToArray();
        }

        public override ISITPacket Deserialize(byte[] bytes)
        {
            using BinaryReader reader = new BinaryReader(new MemoryStream(bytes));
            ReadHeaderAndProfileId(reader);
            ItemId = reader.ReadString();
            TimeSerializedBetter = reader.ReadString();

            // Check Descriptor Exists
            var descriptorExists = reader.ReadBoolean();
            if (!descriptorExists)
                return this;

            var gridItemAddressDescriptor = SITSerialization.AddressUtils.DeserializeGridItemAddressDescriptor(reader);

            if (!ItemFinder.TryFindItemController(ProfileId, out var itemController))
            {
                StayInTarkovHelperConstants.Logger.LogError($"{GetType()}:{nameof(Deserialize)}:Unable to find ItemController for {ProfileId}");
                return this;
            }

            ItemAddress = itemController.ToItemAddress(gridItemAddressDescriptor);

            return this;
        }

        protected override void Process(CoopPlayerClient client)
        {
            if (ItemFinder.TryFindItem(ItemId, out var item) && item is MagazineClass magazine)
            {
                var firearmController = client.HandsController as EFT.Player.FirearmController;
                if (firearmController != null)
                {
                    firearmController.ReloadMag(magazine, ItemAddress, (x) => { });
                }
            }

        }
    }
}
