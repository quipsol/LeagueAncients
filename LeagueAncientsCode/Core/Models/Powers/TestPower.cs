using LeagueAncients.Core.Models;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace LeagueAncients.Core.Models.Powers;

public class TestPower : LeagueAncientsPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}