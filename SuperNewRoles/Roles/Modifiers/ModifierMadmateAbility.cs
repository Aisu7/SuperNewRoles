using System;
using System.Collections.Generic;
using SuperNewRoles.Modules;
using SuperNewRoles.Roles.Ability;
using SuperNewRoles.Roles.Impostor;
using UnityEngine;

namespace SuperNewRoles.Roles.Modifiers;

class ModifierMadmate : ModifierBase<ModifierMadmate>
{
    public override ModifierRoleId ModifierRole => ModifierRoleId.ModifierMadmate;

    public override Color32 RoleColor => Palette.ImpostorRed;

    public override List<Func<AbilityBase>> Abilities => [
        () => new MadmateAbility(new(
            ModifierMadmateHasImpostorVision,
            ModifierMadmateCouldUseVent,
            ModifierMadmateCanKnowImpostors,
            ModifierMadmateNeededTaskCount,
            ModifierMadmateIsSpecialTasks ? MadmateSpecialTasks : null)
            )];

    public override QuoteMod QuoteMod => QuoteMod.SuperNewRoles;

    public override List<AssignedTeamType> AssignedTeams => [AssignedTeamType.Crewmate];

    public override WinnerTeamType WinnerTeam => WinnerTeamType.Impostor;

    public override RoleTag[] RoleTags => [];

    public override short IntroNum => 1;
    public override string ModifierSymbol => "狂";
    public override bool AssignFilter => true;
    public override RoleId[] DoNotAssignRoles => [RoleId.BlackCat,RoleId.BlackSanta,RoleId.Madmate, RoleId.MadHawk, RoleId.MadJester, RoleId.MadRaccoon];
    //public override bool UseTeamSpecificAssignment => true;

    [CustomOptionBool("ModifierMadmateCanKnowImpostors", false)]
    public static bool ModifierMadmateCanKnowImpostors;
    [CustomOptionInt("ModifierMadmateNeededTaskCount", 0, 30, 1, 6, parentFieldName: nameof(ModifierMadmateCanKnowImpostors))]
    public static int ModifierMadmateNeededTaskCount;
    [CustomOptionBool("ModifierMadmateIsSpecialTasks", false, parentFieldName: nameof(ModifierMadmateCanKnowImpostors))]
    public static bool ModifierMadmateIsSpecialTasks;
    [CustomOptionTask("ModifierMadmateSpecialTasks", 1, 1, 1, parentFieldName: nameof(ModifierMadmateIsSpecialTasks))]
    public static TaskOptionData MadmateSpecialTasks;

    [CustomOptionBool("ModifierMadmateCouldUseVent", false, translationName: "CanUseVent")]
    public static bool ModifierMadmateCouldUseVent;
    [CustomOptionBool("ModifierMadmateHasImpostorVision", false, translationName: "HasImpostorVision")]
    public static bool ModifierMadmateHasImpostorVision;

}
