using System.Text.RegularExpressions;
using Content.Server.Speech.Components;
using Content.Shared.Speech;
using Robust.Shared.Random;

namespace Content.Server.Speech.EntitySystems;

public sealed class GastropoidAccentSystem : EntitySystem
{
    [Dependency] private readonly IRobustRandom _random = default!;

    // Clean lookaround regex templates to ensure words don't flatten out
    private static readonly Regex RegexLowerS = new(@"(?<!s)s(?!s)");
    private static readonly Regex RegexUpperS = new(@"(?<!S)S(?!S)");
    private static readonly Regex RegexLowerV = new(@"(?<!v)v(?!v)");
    private static readonly Regex RegexUpperV = new(@"(?<!V)V(?!V)");
    private static readonly Regex RegexLowerL = new(@"(?<!l)l(?!l)");
    private static readonly Regex RegexUpperL = new(@"(?<!L)L(?!L)");

    public override void Initialize()
    {
        base.Initialize();
        // Subscribe cleanly to your own component event channel
        SubscribeLocalEvent<GastropoidAccentComponent, AccentGetEvent>(OnAccent);
    }

    private void OnAccent(EntityUid uid, GastropoidAccentComponent component, AccentGetEvent args)
    {
        var message = args.Message;

        if (_random.Prob(0.80f)) 
        {
            message = RegexLowerS.Replace(message, "ss");
            message = RegexUpperS.Replace(message, "SS");
        }
        
        if (_random.Prob(0.80f))
        {
            message = RegexLowerV.Replace(message, "vv");
            message = RegexUpperV.Replace(message, "VV");
        }

        if (_random.Prob(0.80f))
        {
            message = RegexLowerL.Replace(message, "ll");
            message = RegexUpperL.Replace(message, "LL");
        }

        args.Message = message;
    }
}
