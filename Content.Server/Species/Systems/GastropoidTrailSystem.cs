using Content.Shared.Species;
using Content.Shared.Actions;
using Content.Shared.Actions.Components;
using Content.Shared.Nutrition.Components;
using Content.Shared.Nutrition.EntitySystems;
using Content.Server.Fluids.EntitySystems;
using Content.Shared.Chemistry.Components;
using Content.Shared.FixedPoint;
using Robust.Shared.Map;

namespace Content.Server.Species.Systems;

public sealed class GastropoidTrailSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actions = default!;
    [Dependency] private readonly HungerSystem _hunger = default!;
    [Dependency] private readonly PuddleSystem _puddle = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    public override void Initialize()
    {
        base.Initialize();
        
        SubscribeLocalEvent<GastropoidTrailComponent, ComponentStartup>(OnComponentStartup);
        SubscribeLocalEvent<GastropoidTrailComponent, ComponentShutdown>(OnComponentShutdown);
        SubscribeLocalEvent<GastropoidTrailComponent, GastropoidTrailActionEvent>(OnTrailToggle);
    }

    private void OnComponentStartup(EntityUid uid, GastropoidTrailComponent component, ComponentStartup args)
    {
        _actions.AddAction(uid, ref component.ActionEntity, component.Action);
    }

    private void OnComponentShutdown(EntityUid uid, GastropoidTrailComponent component, ComponentShutdown args)
    {
        _actions.RemoveAction(uid, component.ActionEntity);
    }

    private void OnTrailToggle(EntityUid uid, GastropoidTrailComponent component, GastropoidTrailActionEvent args)
    {
        args.Handled = true;

        if (TryComp<HungerComponent>(uid, out var hunger) && hunger.CurrentThreshold <= HungerThreshold.Starving)
        {
            return;
        }

        if (HasComp<GastropoidTrailActiveComponent>(uid))
        {
            RemComp<GastropoidTrailActiveComponent>(uid);
            _actions.SetToggled(component.ActionEntity, false);
        }
        else
        {
            component.FirstStep = true;
            AddComp<GastropoidTrailActiveComponent>(uid);
            _actions.SetToggled(component.ActionEntity, true);
        }
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<GastropoidTrailActiveComponent, GastropoidTrailComponent, HungerComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out _, out var trail, out var hunger, out var xform))
        {
            if (hunger.CurrentThreshold <= HungerThreshold.Starving)
            {
                RemComp<GastropoidTrailActiveComponent>(uid);
                _actions.SetToggled(trail.ActionEntity, false);
                continue;
            }

            var currentTile = _transform.GetGridOrMapTilePosition(uid, xform);

            if (!trail.FirstStep && currentTile == trail.LastTile)
                continue;

            trail.LastTile = currentTile;
            trail.FirstStep = false;

            // Deducts hunger per tile moved
            _hunger.ModifyHunger(uid, -trail.HungerCost, hunger);

            var trailSolution = new Solution();
            
            if (trail.LubeAmount > 0)
                trailSolution.AddReagent("SpaceLube", FixedPoint2.New(trail.LubeAmount));
                
            if (trail.SlimeAmount > 0)
                trailSolution.AddReagent("Slime", FixedPoint2.New(trail.SlimeAmount));

            if (trail.WaterAmount > 0)
                trailSolution.AddReagent("Water", FixedPoint2.New(trail.WaterAmount));

            _puddle.TrySpillAt(xform.Coordinates, trailSolution, out _, sound: true);
        }
    }
}
