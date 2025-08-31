using Godot;
using System;

// Data-only resource for enemy / monster stat blocks (condensed SRD fields)
[GlobalClass]
public partial class EnemyCharacterDefinition : Resource
{
	// Identity
	[Export] public string InternalId { get; set; } = ""; // e.g. skeleton_basic
	[Export] public string DisplayName { get; set; } = "Enemy";
	[Export] public CreatureSize Size { get; set; } = CreatureSize.Medium; // Grid footprint category
	[Export] public string CreatureType { get; set; } = "Humanoid";
	[Export] public Alignment Alignment { get; set; } = Alignment.Unaligned;

	// Core combat
	[Export] public int ArmorClass { get; set; } = 10;
	[Export] public int MaxHitPoints { get; set; } = 5; // Pre-rolled average HP
	[Export] public string HitDiceFormula { get; set; } = "1d8"; // Original dice expression for reference
	[Export] public float WalkSpeed { get; set; } = 6f; // meters / second assumption (30 ft ~ 9.144m -> choose 6m baseline grid)

	// Ability scores
	[Export] public int Strength { get; set; } = 10;
	[Export] public int Dexterity { get; set; } = 10;
	[Export] public int Constitution { get; set; } = 10;
	[Export] public int Intelligence { get; set; } = 10;
	[Export] public int Wisdom { get; set; } = 10;
	[Export] public int Charisma { get; set; } = 10;

	[Export] public float ChallengeRating { get; set; } = 0f;

	// Defensive traits
	[Export] public Godot.Collections.Array<string> DamageVulnerabilities { get; set; } = new();
	[Export] public Godot.Collections.Array<string> DamageResistances { get; set; } = new();
	[Export] public Godot.Collections.Array<string> DamageImmunities { get; set; } = new();
	[Export] public Godot.Collections.Array<string> ConditionImmunities { get; set; } = new();

	// Senses & languages
	[Export] public int PassivePerception { get; set; } = 10;
	[Export] public int DarkvisionRange { get; set; } = 0; // in meters (convert from ft if needed)
	[Export] public Godot.Collections.Array<string> Languages { get; set; } = new();

	// Equipment / descriptive
	[Export] public Godot.Collections.Array<string> Gear { get; set; } = new();

	// Actions / Traits / Reactions (simple summary lines; expanded rules elsewhere)
	[Export] public Godot.Collections.Array<string> Traits { get; set; } = new();
	[Export] public Godot.Collections.Array<string> Actions { get; set; } = new();
	[Export] public Godot.Collections.Array<string> Reactions { get; set; } = new();

	// Portrait / optional model prefab
	[Export] public Texture2D Portrait { get; set; }
	[Export] public PackedScene ModelPrefab { get; set; }

	public int GetAbilityScore(AbilityScore ability) => ability switch
	{
		AbilityScore.Strength => Strength,
		AbilityScore.Dexterity => Dexterity,
		AbilityScore.Constitution => Constitution,
		AbilityScore.Intelligence => Intelligence,
		AbilityScore.Wisdom => Wisdom,
		AbilityScore.Charisma => Charisma,
		_ => 0
	};
	public int GetAbilityModifier(AbilityScore ability)
	{
		int s = GetAbilityScore(ability);
		return (s - 10) / 2;
	}
	public int GetDexModifier() => GetAbilityModifier(AbilityScore.Dexterity);

	// Computed proficiency bonus from CR per SRD progression
	public int ComputedProficiencyBonus => CalculateProficiencyBonus();

	public int CalculateProficiencyBonus()
	{
		float cr = ChallengeRating;
		// Treat negative / unset as 0
		if (cr <= 4f) return 2;      // CR 0-4
		if (cr <= 8f) return 3;      // 5-8
		if (cr <= 12f) return 4;     // 9-12
		if (cr <= 16f) return 5;     // 13-16
		if (cr <= 20f) return 6;     // 17-20
		if (cr <= 24f) return 7;     // 21-24
		if (cr <= 28f) return 8;     // 25-28
		return 9;                    // 29-30 (cap)
	}
}
