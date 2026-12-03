using System;
using System.Linq;
using RPGzin.Core;
using RPGzin.Lab;

var damageControl = MeasureDamage(false);
var damage = MeasureDamage(true);
var healControl = MeasureHealing(false);
var heal = MeasureHealing(true);

if (damageControl.Before != damage.Before || damageControl.Before != damageControl.After ||
    damage.After.Hp >= damage.Before.Hp || damage.After.Mana >= damage.Before.Mana ||
    healControl.Before != heal.Before || healControl.Before != healControl.After ||
    heal.After.Hp <= heal.Before.Hp || heal.After.Mana >= heal.Before.Mana)
    throw new InvalidOperationException("O piloto perdeu o pareamento ou o efeito esperado.");

if (damage != MeasureDamage(true) || heal != MeasureHealing(true))
    throw new InvalidOperationException("O piloto divergiu ao repetir a mesma semente.");

Console.WriteLine($"Perfil={E1NumericProfile.Experimental.Id}; semente={E1LabSession.Seed}");
Console.WriteLine("caso,rodada,pv_antes,pv_depois,mana_do_autor_antes,mana_do_autor_depois,sobrecura");
Print("dano-controle", damageControl);
Print("dano-ativo", damage);
Print("cura-controle", healControl);
Print("cura-ativa", heal);

static Measurement MeasureDamage(bool useDamage)
{
    var pilot = new Pilot();
    return pilot.Measure(0, pilot.Guard, useDamage, E1LabSession.Direct);
}

static Measurement MeasureHealing(bool useHeal)
{
    var pilot = new Pilot();
    pilot.Cast(0, E1LabSession.Direct);
    pilot.Pass(0);
    pilot.Pass(0);
    pilot.Choose(1, pilot.Mage);
    pilot.Pass(1);
    pilot.Choose(3, pilot.Shaman);
    return pilot.Measure(3, pilot.Shaman, useHeal, E1LabSession.Heal);
}

static void Print(string name, Measurement result) =>
    Console.WriteLine($"{name},{result.Before.Round},{result.Before.Hp},{result.After.Hp}," +
        $"{result.Before.Mana},{result.After.Mana},{result.Overheal}");

readonly record struct Snapshot(int Round, int Hp, int Mana);
readonly record struct Measurement(Snapshot Before, Snapshot After, int Overheal);

sealed class Pilot
{
    readonly E1LabSession lab = new(() => 0);
    public int Mage => lab.UnitFor(1);
    public int Shaman => lab.UnitFor(3);
    public int Guard { get; }

    public Pilot()
    {
        if (lab.Profile.Id != "e1-num-0")
            throw new InvalidOperationException("Perfil numérico inesperado.");

        Guard = lab.Board.actors.First(actor => actor.monster).id;
        Choose(1, Mage);
        Send(1, "path", Mage, choice: "2,2;3,2", x: 3, y: 2);
        Send(1, "attack", Mage, Guard);
        Send(1, "ability", Mage, Guard, E1LabSession.Prepared);
        Pass(1);
        Choose(3, Shaman);
        Send(3, "ability", Shaman, Guard, E1LabSession.Periodic);
        Pass(3);
        Pass(2);
        Send(0, "choose", Guard);
    }

    public void Choose(ulong role, int actor)
    {
        Send(1, "nominate", actor);
        Send(role, "accept", actor);
    }

    public void Pass(ulong role) => Send(role, "turn", lab.Board.turnId);

    public void Cast(ulong role, string ability) =>
        Send(role, "ability", lab.Board.turnId, Mage, ability);

    public Measurement Measure(ulong role, int caster, bool cast, string ability)
    {
        if (lab.Board.turnId != caster) throw new InvalidOperationException("Turno divergente.");
        var before = Read(caster);
        if (cast) Cast(role, ability);
        int overheal = cast && ability == E1LabSession.Heal ? lab.Game.NumericResults.Last().Overheal : 0;
        return new Measurement(before, Read(caster), overheal);
    }

    Snapshot Read(int caster)
    {
        if (!lab.Game.TryGetResource(caster, out var resource))
            throw new InvalidOperationException("Mana ausente na fixture.");
        var mage = lab.Board.actors.Single(actor => actor.id == Mage);
        return new Snapshot(lab.Board.round, mage.hp, resource.Current);
    }

    void Send(ulong role, string action, int actor, int target = 0, string choice = null, int x = 0, int y = 0)
    {
        var command = new DungeonCommand { action = action, actor = actor, target = target, choice = choice, x = x, y = y };
        if (!lab.Send(role, command, out string error))
            throw new InvalidOperationException($"{action}: {error}");
    }
}
