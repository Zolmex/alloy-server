using System;
using System.Buffers;
using Common.Game;
using Common.Resources.World;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Network;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

public struct EntityProjectiles : IEntityIdentifiable, IDisposable {
    public const int MAX_PROJECTILES = 2000; // Maximum amount of concurrent projectiles
    
    public const int MAX_SERVER_SHOTS = 256; // Their ids are sent as a byte
    
    public EntityId Id { get; set; }

    private readonly World _world;
    private EntityId[] _localToGlobalIds; // Most entities never shoot, so it's only created when needed
    private ushort _nextProjId;
    private byte _nextServerShotId;
    
    public EntityProjectiles(World world, ref Entity en) {
        Id = en.Id;
        _world = world;
    }

    // For enemies. Their projectiles don't have global ids, each player that sees them keeps track of its own. Returns the
    // first local id, the rest go after it because clients only get told about that one
    public ushort Reserve(int count) {
        if (_nextProjId + count > MAX_PROJECTILES)
            _nextProjId = 0;

        var ret = _nextProjId;
        _nextProjId += (ushort)count;
        return ret;
    }

    public ushort Add(EntityId globalId) { // Returns local projectile id
        if (_nextProjId >= MAX_PROJECTILES)
            _nextProjId = 0;
        
        var ret = _nextProjId++;
        SetGlobalId(ret, globalId);
        return ret;
    }

    // The client counts its own projectiles to know their ids, so the ones it doesn't know about need separate ids
    public ushort AddServerShot(EntityId globalId) {
        var ret = (ushort)(MAX_PROJECTILES + _nextServerShotId++);
        SetGlobalId(ret, globalId);
        return ret;
    }

    public void SkipOddServerShot() {
        if (_nextServerShotId % 2 != 0)
            _nextServerShotId++;
    }

    private void SetGlobalId(ushort localId, EntityId globalId) {
        if (_localToGlobalIds == null) {
            _localToGlobalIds = ArrayPool<EntityId>.Shared.Rent(MAX_PROJECTILES + MAX_SERVER_SHOTS);
            Array.Clear(_localToGlobalIds); // Rented arrays aren't empty
        }

        _localToGlobalIds[localId] = globalId;
    }

    public void Remove(int localId, EntityId globalId) {
        if (GetGlobalId(localId) == globalId) // A newer projectile could be using the same local id
            _localToGlobalIds[localId] = EntityId.Null;
    }

    public EntityId GetGlobalId(int localId) {
        return _localToGlobalIds == null || localId is < 0 or >= MAX_PROJECTILES + MAX_SERVER_SHOTS ? EntityId.Null : _localToGlobalIds[localId];
    }

    public void Dispose() {
        if (_localToGlobalIds != null)
            ArrayPool<EntityId>.Shared.Return(_localToGlobalIds);
    }
}