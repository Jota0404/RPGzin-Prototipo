using System;
using System.Diagnostics;
using System.Globalization;
using RPGzin.Core;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int warmup = 20;
const int samples = 200;

var smallArena = new DungeonMap(7, 5);
var smallActor = new TacticalUnit { id = 10, x = 1, y = 2, monster = true };
var smallUnits = new[]
{
    smallActor,
    new TacticalUnit { id = 1, x = 4, y = 1, hp = 9, reaction = false },
    new TacticalUnit { id = 2, x = 4, y = 3, hp = 3, reaction = false }
};

var openMap = new DungeonMap(32, 24);
var dividedMap = new DungeonMap(32, 24);
for (int y = 0; y < dividedMap.Height; y++)
    dividedMap.Set(15, y, Terrain.Wall);
var wideActor = new TacticalUnit { id = 10, x = 4, y = 12, monster = true };
var wideUnits = new[]
{
    wideActor,
    new TacticalUnit { id = 1, x = 18, y = 8, hp = 20, reaction = false },
    new TacticalUnit { id = 2, x = 18, y = 12, hp = 15, reaction = false },
    new TacticalUnit { id = 3, x = 20, y = 17, hp = 10, reaction = false }
};

Console.WriteLine($"Aquecimento={warmup}; amostras/caso={samples}; percentil=posto mais próximo");
Console.WriteLine("caso,p50_ms,p95_ms,max_ms,bytes_alocados_por_chamada");
Measure("arena-7x5", smallArena, smallUnits, smallActor, 3, 2);
Measure("aberto-32x24", openMap, wideUnits, wideActor, RequestedMovement(openMap), 2);
Measure("isolado-32x24", dividedMap, wideUnits, wideActor, RequestedMovement(dividedMap), null);

void Measure(string name, DungeonMap map, TacticalUnit[] units, TacticalUnit actor,
    int movement, int? expectedTarget)
{
    for (int i = 0; i < warmup; i++)
        CheckTarget(MonsterPlanning.FindMeleePlan(map, units, actor, movement), expectedTarget, name);

    var ticks = new long[samples];
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < samples; i++)
    {
        long start = Stopwatch.GetTimestamp();
        var plan = MonsterPlanning.FindMeleePlan(map, units, actor, movement);
        ticks[i] = Stopwatch.GetTimestamp() - start;
        CheckTarget(plan, expectedTarget, name);
    }
    long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
    Array.Sort(ticks);
    Console.WriteLine($"{name},{Milliseconds(Percentile(ticks, 0.50)):F4}," +
        $"{Milliseconds(Percentile(ticks, 0.95)):F4},{Milliseconds(ticks[^1]):F4},{allocated / samples}");
}

static int RequestedMovement(DungeonMap map) => Math.Min(768, map.Width * map.Height);

static void CheckTarget(MonsterPlan plan, int? expectedTarget, string name)
{
    if (plan?.targetId != expectedTarget)
        throw new InvalidOperationException($"Alvo divergente no cenário {name}.");
}

static long Percentile(long[] sorted, double fraction) =>
    sorted[(int)Math.Ceiling(sorted.Length * fraction) - 1];

static double Milliseconds(long ticks) => ticks * 1000d / Stopwatch.Frequency;
