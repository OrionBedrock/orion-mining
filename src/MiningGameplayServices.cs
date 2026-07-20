using Orion.Api;
using Orion.Api.Math;
using Orion.Gameplay;
using Orion.Player;
using ProtoBlockPos = Orion.Protocol.Types.BlockPos;

namespace OrionMining;

/// <summary>
/// Host facade for block crack / destroy.
/// </summary>
public sealed class MiningGameplayServices : IMiningApi, IPlayerBlockBreakHandler
{
    public IPlayerBlockBreakHandler BlockBreak => this;

    public void OnStartDestroy(IPlayer player, BlockPos pos, int face, ulong tick)
        => BlockBreakHandler.OnStartDestroy(RequirePlayer(player), ToProto(pos), face, tick);

    public void OnContinueDestroy(IPlayer player, BlockPos pos, int face, ulong tick)
        => BlockBreakHandler.OnContinueDestroy(RequirePlayer(player), ToProto(pos), face, tick);

    public void OnCrack(IPlayer player, BlockPos pos, int face, ulong tick)
        => BlockBreakHandler.OnCrack(RequirePlayer(player), ToProto(pos), face, tick);

    public void OnAbortDestroy(IPlayer player, BlockPos pos, int face)
        => BlockBreakHandler.OnAbortDestroy(RequirePlayer(player), ToProto(pos), face);

    public void OnPredictDestroy(IPlayer player, BlockPos pos, int face, ulong tick)
        => BlockBreakHandler.OnPredictDestroy(RequirePlayer(player), ToProto(pos), face, tick);

    public void OnCreativeDestroy(IPlayer player, BlockPos pos, int face)
        => BlockBreakHandler.OnCreativeDestroy(RequirePlayer(player), ToProto(pos), face);

    static Player RequirePlayer(IPlayer player) =>
        player as Player ?? throw new ArgumentException("Player must be an Orion.Player.Player.", nameof(player));

    static ProtoBlockPos ToProto(BlockPos pos) => new() { X = pos.X, Y = pos.Y, Z = pos.Z };
}
