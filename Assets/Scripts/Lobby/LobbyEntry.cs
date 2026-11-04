using System;
using Unity.Collections;
using Unity.Netcode;

public struct LobbyEntry : INetworkSerializable, IEquatable<LobbyEntry>
{
    public ulong ClientId;
    public FixedString32Bytes Name;
    public bool Ready;

    public void NetworkSerialize<T>(BufferSerializer<T> s)
        where T : IReaderWriter
    {
        s.SerializeValue(ref ClientId);
        s.SerializeValue(ref Name);
        s.SerializeValue(ref Ready);
    }

    public bool Equals(LobbyEntry other) =>
        ClientId == other.ClientId && Name == other.Name
        && Ready == other.Ready;
}