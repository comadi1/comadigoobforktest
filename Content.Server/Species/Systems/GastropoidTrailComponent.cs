using Content.Shared.Actions;
using Robust.Shared.Maths;

namespace Content.Server.Species.Systems;

[RegisterComponent]
public sealed partial class GastropoidTrailComponent : Component
{
    [DataField("action")]
    public string Action = "ActionGastropoidTrail";

    public EntityUid? ActionEntity;

    public Vector2i LastTile = Vector2i.Zero;

    public bool FirstStep = true;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float HungerCost = 2f;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float LubeAmount = 52f;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float SlimeAmount = 8f;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float WaterAmount = 5f;
}

[RegisterComponent]
public sealed partial class GastropoidTrailActiveComponent : Component { }