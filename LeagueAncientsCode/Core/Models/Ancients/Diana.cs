using Godot;
using LeagueAncients.Core.Models.Relics;
using LeagueAncients.Core.Models.Multiplayer;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;

namespace LeagueAncients.Core.Models.Ancients;

public class Diana : LeagueAncientsAncientModel
{
    public override string CustomMapIconPath => "res://LeagueAncients/images/placeholder/100_100/purple.png";
    public override string CustomMapIconOutlinePath => "res://LeagueAncients/images/placeholder/150_150/black.png";
    public override string CustomRunHistoryIconPath => "res://LeagueAncients/images/placeholder/100_100/white.png";
    public override string CustomRunHistoryIconOutlinePath => "res://LeagueAncients/images/placeholder/150_150/black.png";
    public override string CustomScenePath => "res://LeagueAncients/scenes/events/background_scenes/diana.tscn";

    public override Color ButtonColor => new(0.05f, 0.06f, 0.12f, 0.8f);
    public override Color DialogueColor => new("3C1931");

    /*
     Relics: revelation

      <> Every third attack (in a turn?) deals 10 extra damage
      <> The third time you take damage each combat, gain 20 Block and deal 20 damage to ALL enemies
      <> Gain 2 Energy on every Odd turn.

      <Tear of the goddess> conserve mana into next combat
      <Dusk and Dawn> The first Power you play each combat is played twice
      <>

      <>
      <>

     */

    public override IEnumerable<EventOption> AllPossibleEventOptions => [..OptionPool1, ..OptionPool2, ..OptionPool3];

    private IEnumerable<EventOption> OptionPool1 =>
    [
                RelicOption<DaughterOfTheMoon>(),
                RelicOption<SisterOfTheMoon>(),
                RelicOption<MoonRocks>(),
    ];

    private IEnumerable<EventOption> OptionPool2 =>
    [
                RelicOption<Aurora>(),
                RelicOption<LeftHalfOfALocket>(), // TODO: This and Pale Cascade below give block, which is not in vein of the locket idea
                RelicOption<PaleCascade>(),
                RelicOption<LunariAmulet>(),
    ];

    private IEnumerable<EventOption> OptionPool3 =>
    [
                RelicOption<MoonSilver>(),
                RelicOption<FullMoon>(),
                RelicOption<RedMoon>(),
    ];

    public override bool IsValidForAct(ActModel act)
    {
        return !RunConfigSnapshot.Active.DisableLeagueAncients && act.Index == 2;
    }

    protected override IReadOnlyList<EventOption> GenerateInitialEventOptions()
    {
        var firstOption = Rng.NextItem(OptionPool1)!;
        var secondOption = Rng.NextItem(OptionPool2)!;
        var thirdOption = Rng.NextItem(OptionPool3)!;

        return
        [
                    firstOption,
                    secondOption,
                    thirdOption
        ];
    }
}