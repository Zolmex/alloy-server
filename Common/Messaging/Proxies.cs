using System;
using System.Threading.Tasks;
using Common.Game;
using Common.Structs;
using PolyType;
using StreamJsonRpc;

namespace Common.Messaging;

[JsonRpcContract]
[GenerateShape(IncludeMethods = MethodShapeFlags.PublicInstance)]
public partial interface IGameServerRpc {
    Task<bool> GlobalAnnouncement(string from, string message);
    Task<ServerInfo> GetGameServer();
    Task<GameInfoDto?> GetUserInfo(string name, int accountId);
    Task WaitForSave(int accountId);

    // These return null if the account isn't in use there
    Task<BuyStatus?> BuySkin(int accountId, int skinType);
    Task<BuyStatus?> BuyCharSlot(int accountId);
    Task<RenameStatus?> ChangeName(int accountId, string newName);
    Task<DeleteCharStatus?> DeleteCharacter(int accountId, int charId);
}

[JsonRpcContract]
[GenerateShape(IncludeMethods = MethodShapeFlags.PublicInstance)]
public partial interface IAccountServerRpc {
    Task GameServerConnected(Guid gameServerId);
    Task<GameInfoDto?> GetUserInfo(string name, int accountId);
}

public interface IAccountServerHandler : IAccountServerRpc {
    Guid ServerId { get; set; }
    void Attach(IGameServerRpc proxy);
    void Close();
}