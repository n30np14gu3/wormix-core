using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public struct PvpEndBattle : ISerializable
{
    public const int ResultNormal = 0;
    public const int ResultSurrender = 1;
    public const int ResultOpponentCheater = 2;
    public const int ResultStuck = 3;
    public const int ResultIamCheater = 4;
    public const int ResultDesync = 5;

    public bool Desync;
    public uint BattleId;
    public uint TurnNum;
    public uint CommandNum;
    public List<uint> Players = new();
    public List<byte> Results = new();
    public List<byte[]> Signatures = new();

    public PvpEndBattle()
    {
    }

    public uint GetSize()
    {
        return (uint)(15 + Players.Count * 4 + Results.Count + Signatures.Sum(signature => 4 + signature.Length));
    }

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.Write((byte)(Desync ? 1 : 0));
        writer.WriteUInt32Be(BattleId);
        writer.WriteUInt16Be((ushort)TurnNum);
        writer.WriteUInt16Be((ushort)CommandNum);
        writer.WriteUInt16Be((ushort)Players.Count);
        foreach (uint player in Players)
            writer.WriteUInt32Be(player);
        writer.WriteUInt16Be((ushort)Results.Count);
        foreach (byte result in Results)
            writer.Write(result);
        writer.WriteUInt16Be((ushort)Signatures.Count);
        foreach (byte[] signature in Signatures)
        {
            writer.WriteUInt16Be((ushort)signature.Length);
            writer.WriteUInt16Be((ushort)signature.Length);
            writer.Write(signature);
        }
    }
}
