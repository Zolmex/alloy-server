namespace GameServer.Game.Entities.Behaviors.Actions;

// Everyone in the world sees that the key was found, also the ones who enter later
public record ShowKey : BehaviorScript {
    private readonly string _color;

    // Purple, green, red or yellow
    public ShowKey(string color) {
        _color = color;
    }

    public override void Start(ref EntityView host) {
        host.World.ShowKey(_color);
    }
}
