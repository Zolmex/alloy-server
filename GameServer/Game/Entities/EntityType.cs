namespace GameServer.Game.Entities;

public enum EntityType : byte {
    GameObject,
    StaticObject,
    Portal,
    Merchant,
    Character,
    Enemy,
    Container,
    Player,
    Ally // Never comes from the XMLs, any other type can be spawned as an ally of a player
}