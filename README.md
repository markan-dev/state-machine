[Godot Engine]: https://godotengine.org/download/

# State Machine

## Overview

![showcase](examples/showcase.png)

**State Machine** is a simple character movement system written in `C#` in the
`Godot Engine`.

It uses a `state machine` to separate the `state logic`.

```csharp
// src/Game/Player/Player.cs

// ...

private readonly StateMachine _stateMachine;

public Player()
{
    _stateMachine = new(
        this,
        new StateBase[] {
            new PlayerStateFalling(Enum.StateId.Falling),
            new PlayerStateFlying(Enum.StateId.Flying),
            new PlayerStateIdle(Enum.StateId.Idle),
            new PlayerStateJumping(Enum.StateId.Jumping),
            new PlayerStateLanding(Enum.StateId.Landing),
            new PlayerStateWalking(Enum.StateId.Walking),
        },
        Enum.StateId.Idle);
}

// ...
```

```csharp
// src/Game/Player/States/Falling.cs

public partial class PlayerStateFalling : StateBase
{
    public PlayerStateFalling(Enum.StateId id) : base(id) { }

    public override void Enter(Enum.StateId previousStateId) { }

    public override void Route()
    {
        var player = Node as Player;
        if (player.IsOnFloor())
            RequestChange(Enum.StateId.Landing);
        else if (player.IsFlying() && player.Velocity.Y >= 0)
            RequestChange(Enum.StateId.Flying);
    }

    public override void PhysicsProcess(double delta)
    {
        var player = Node as Player;
        player.Velocity = new(
            player.Velocity.X,
            player.Velocity.Y + player.GetGravity().Y * (float)delta);
    }

    public override void Exit() { }
}
```

## Prerequisites

- [Godot Engine]

## Running

1. Open the [Godot Engine].

1. Import the [project.godot](project.godot) file.

1. Press `F5` to run the project.

## License

This project is licensed under the `MIT` License. See the [LICENSE](LICENSE)
file for details.
