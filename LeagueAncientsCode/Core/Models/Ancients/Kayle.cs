using Godot;
using LeagueAncients.Core.Models.Relics;
using LeagueAncients.Core.Models;
using LeagueAncients.Core.Models.Multiplayer;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;

namespace LeagueAncients.Core.Models.Ancients;

public class Kayle : LeagueAncientsAncientModel
{
    public override string CustomMapIconPath => "res://LeagueAncients/images/placeholder/100_100/purple.png";
    public override string CustomMapIconOutlinePath => "res://LeagueAncients/images/placeholder/150_150/black.png";
    public override string CustomRunHistoryIconPath => "res://LeagueAncients/images/placeholder/100_100/white.png";
    public override string CustomRunHistoryIconOutlinePath => "res://LeagueAncients/images/placeholder/150_150/black.png";
    public override string CustomScenePath => "res://LeagueAncients/scenes/events/background_scenes/kayle.tscn";

    public override Color ButtonColor => new(0.05f, 0.06f, 0.12f, 0.8f);
    public override Color DialogueColor => new("3C1931");


    /*
    - <Zenith> While you are at or above 70% health, gain 3 Strength and Dexterity.


 */

    public override IEnumerable<EventOption> AllPossibleEventOptions => [..OptionPool1, ..OptionPool2, ..OptionPool3];

    private IEnumerable<EventOption> OptionPool1 =>
    [
                RelicOption<DivineFeather>(),
                RelicOption<DivineHelmet>(),
                RelicOption<DivineIdol>()
    ];

    private IEnumerable<EventOption> OptionPool2 =>
    [
                RelicOption<BloodiedRing>(),
                RelicOption<EssenceOfAnAngelKayle>(),
                RelicOption<GuidingLight>(),
                RelicOption<Zenith>()
    ];

    private IEnumerable<EventOption> OptionPool3 =>
    [
                RelicOption<JusticarsSpear>(),
                RelicOption<JusticarsSword>(),
                RelicOption<JusticarsFlail>()
    ];

    public override bool IsValidForAct(ActModel act)
    {
        return !RunConfigSnapshot.Active.DisableLeagueAncients && act.Index == 1;
    }

    protected override IReadOnlyList<EventOption> GenerateInitialEventOptions()
    {
        return
        [
                    Rng.NextItem(OptionPool1)!,
                    Rng.NextItem(OptionPool2)!,
                    Rng.NextItem(OptionPool3)!
        ];
    }
}