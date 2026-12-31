using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace LeagueAncients.Core.Models.Relics;

/// Mark combats for additional relic rewards
[Pool(typeof(EventRelicPool))]
public class Aurora : LeagueAncientsRelicModel
{
    private const string COMBATS = "Combats";
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new(COMBATS, 8)];

    [SavedProperty]
    private int AuroraActIndex
    {
        get;
        set
        {
            AssertMutable();
            field = value;
        }
    }

    [SavedProperty] private int[] AuroraCoordCols { get; set; } = [];

    [SavedProperty] private int[] AuroraCoordRows { get; set; } = [];

    [SavedProperty] private bool AuroraCoordsSet { get; set; }

    public override Task AfterObtained()
    {
        AuroraActIndex = Owner.RunState.CurrentActIndex;
        AddMarkedRooms(Owner.RunState.Map);
        return Task.CompletedTask;
    }

    public override ActMap ModifyGeneratedMapLate(IRunState runState, ActMap map, int actIndex) => AddMarkedRooms(map);
    

    private ActMap AddMarkedRooms(ActMap map)
    {
        if (Owner.RunState.CurrentActIndex != AuroraActIndex)  return map;
        
        var markedCoords = GetMarkedCoords();
        // TODO: Check if `HasPoint` is necessary (does GetPoint crash if HasPoint would be false?)
        //if(markedCoords is not null && markedCoords.TrueForAll(c => map.GetPoint(c)?.PointType is MapPointType.Monster or MapPointType.Elite))
        if(markedCoords is not null && markedCoords.TrueForAll(c => map.HasPoint(c) && map.GetPoint(c)!.PointType is MapPointType.Monster or MapPointType.Elite))
        {
            foreach (var item2 in markedCoords)
            {
                var point = map.GetPoint(item2);
                if (point is null)  throw new InvalidOperationException($"Loaded an aurora map with coordinate {item2}, but the generated map does not contain that coordinate!");
                point.AddQuest(this);
            }
        }
        else
        {
            // Multiple player might choose this relic
            var rng = new Rng(Owner, Id);
            var chosenMapPoints = map.GetAllMapPoints()
                        .Where(p => p.PointType is MapPointType.Monster or MapPointType.Elite && !p.Quests.Any(q => q is Aurora))
                        .ToList()
                        .UnstableShuffle(rng)
                        .Take(DynamicVars["Combats"].IntValue).ToList();
            
            AuroraCoordCols = new int[chosenMapPoints.Count];
            AuroraCoordRows = new int[chosenMapPoints.Count];
            for (var i = 0; i < chosenMapPoints.Count; i++)
            {
                AuroraCoordCols[i] = chosenMapPoints[i].coord.col;
                AuroraCoordRows[i] = chosenMapPoints[i].coord.row;
                chosenMapPoints[i].AddQuest(this);
            }
            AuroraCoordsSet = true;
        }
        return map;
    }

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        var markedCoords = GetMarkedCoords();
        if (markedCoords is null || !markedCoords.Contains(Owner.RunState.CurrentMapPoint!.coord))
            return false;
        // TODO: What is this used for? Do I care?
        //var currentMapPointHistoryEntry = Owner.RunState.CurrentMapPointHistoryEntry;
        //currentMapPointHistoryEntry?.GetEntry(Owner.NetId).IsAffectedByFurCoat = true;
        Flash();
        rewards.Add(new RelicReward(Owner));
        return true;
    }

    private List<MapCoord>? GetMarkedCoords() => !AuroraCoordsSet ? null : AuroraCoordCols.Select((c, r) => new MapCoord { col = c, row = AuroraCoordRows[r]}).ToList();
    
}