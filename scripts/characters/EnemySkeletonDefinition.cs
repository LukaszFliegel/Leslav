using Godot;

// Pre-configured Skeleton enemy definition (SRD-inspired, abbreviated text kept minimal)
[GlobalClass]
public partial class EnemySkeletonDefinition : EnemyCharacterDefinition
{
	public EnemySkeletonDefinition()
	{
		InternalId = "skeleton_standard";
		DisplayName = "Skeleton";
		Size = CreatureSize.Medium;
		CreatureType = "Undead";
		Alignment = Alignment.LawfulEvil;
		ArmorClass = 14; // natural + armor (leather + shield abstraction)
		MaxHitPoints = 13; // 2d8 +4 average
		HitDiceFormula = "2d8+4";
		WalkSpeed = 6f; // 30 ft approximated to 6 m for grid (adjust to 9 if using exact metric)
		Strength = 10;
		Dexterity = 16;
		Constitution = 15;
		Intelligence = 6;
		Wisdom = 8;
		Charisma = 5;
		ChallengeRating = 0.25f; // 1/4
		PassivePerception = 9;
		DarkvisionRange = 18; // 60 ft ~ 18.288 m -> round to 18
		Languages.Add("Common");
		DamageVulnerabilities.Add("Bludgeoning");
		DamageImmunities.Add("Poison");
		ConditionImmunities.Add("Exhaustion");
		ConditionImmunities.Add("Poisoned");
		Gear.Add("Shortbow");
		Gear.Add("Shortsword");

		Actions.Add("Shortsword: Melee +5 (reach 5) Hit 1d6+3 piercing (avg 6)");
		Actions.Add("Shortbow: Ranged +5 (80/320) Hit 1d6+3 piercing (avg 6)");
	}
}
