using BepInEx.Logging;
using EFT;
using StayInTarkov.Networking;

#nullable enable

namespace StayInTarkov.Coop.Matchmaker
{
    public enum EMatchmakerType
    {
        Single = 0,
        GroupPlayer = 1,
        GroupLeader = 2
    }

    public static class SITMatchmaking
    {
        #region Fields/Properties
        public static EFT.UI.Matchmaker.MatchMakerAcceptScreen? MatchMakerAcceptScreenInstance { get; set; }
        public static Profile? Profile { get; set; }
        public static EMatchmakerType MatchingType { get; set; } = EMatchmakerType.Single;
        public static bool IsServer => MatchingType == EMatchmakerType.GroupLeader;
        public static bool IsClient => MatchingType == EMatchmakerType.GroupPlayer;
        public static bool IsSinglePlayer => MatchingType == EMatchmakerType.Single;
        public static int HostExpectedNumberOfPlayers { get; set; } = 1;
        private static string? groupId;
        private static long timestamp;
        #endregion

        #region Static Fields

        public static MatchmakerPlayersController? TimeHasComeScreenController { get; internal set; }
        public static ESITProtocol SITProtocol { get; internal set; } = ESITProtocol.RelayTcp;
        public static string PublicIPAddress { get; internal set; } = "";
        public static int PublicPort { get; internal set; } = 6972;
        public static ManualLogSource Logger { get; }
        #endregion

        static SITMatchmaking()
        {
            Logger = BepInEx.Logging.Logger.CreateLogSource(nameof(SITMatchmaking));
        }

        public static void Run()
        {
        }

        public static string? GetGroupId()
        {
            return groupId;
        }

        public static void SetGroupId(string newId)
        {
            groupId = newId;
        }

        public static long GetTimestamp()
        {
            return timestamp;
        }

        public static void SetTimestamp(long ts)
        {
            timestamp = ts;
        }
    }
}
