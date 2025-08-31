using Godot;
using System;

// Fighter class definition derived from D&D 5e SRD (condensed summary, not verbatim rules)
[GlobalClass]
public partial class FighterClassDefinition : PlayerCharacterClassDefinition
{
	public FighterClassDefinition()
	{
		Id = "fighter";
		DisplayName = "Fighter";
		Summary = "Versatile martial combatant excelling with weapons and battlefield adaptability.";
		HitDie = 10; // d10

		PrimaryAbilities.Clear();
		PrimaryAbilities.Add("Strength");
		PrimaryAbilities.Add("Dexterity");

		SavingThrows.Clear();
		SavingThrows.Add("Strength");
		SavingThrows.Add("Constitution");

		ArmorTraining.Clear();
		ArmorTraining.AddRange(new[]{"Light","Medium","Heavy","Shields"});

		WeaponProficiencies.Clear();
		WeaponProficiencies.Add("Simple Weapons");
		WeaponProficiencies.Add("Martial Weapons");

		ToolProficiencies.Clear(); // none by default

		SkillChoicesCount = 2;
		SkillChoiceOptions.Clear();
		SkillChoiceOptions.AddRange(new[]{
			"Acrobatics","Animal Handling","Athletics","History","Insight","Intimidation","Persuasion","Perception","Survival"
		});

		FeaturesByLevel.Clear();
		AddFeature(1, "Fighting Style");
		AddFeature(1, "Second Wind");
		AddFeature(1, "Weapon Mastery");
		AddFeature(2, "Action Surge (1 use)");
		AddFeature(2, "Tactical Mind");
		AddFeature(3, "Subclass Feature");
		AddFeature(4, "Ability Score Improvement");
		AddFeature(5, "Extra Attack (2 attacks)");
		AddFeature(5, "Tactical Shift");
		AddFeature(6, "Ability Score Improvement");
		AddFeature(7, "Subclass Feature");
		AddFeature(8, "Ability Score Improvement");
		AddFeature(9, "Indomitable (1 use)");
		AddFeature(9, "Tactical Master");
		AddFeature(10, "Subclass Feature");
		AddFeature(11, "Two Extra Attacks (3 attacks)");
		AddFeature(12, "Ability Score Improvement");
		AddFeature(13, "Indomitable (2 uses)");
		AddFeature(13, "Studied Attacks");
		AddFeature(14, "Ability Score Improvement");
		AddFeature(15, "Subclass Feature");
		AddFeature(16, "Ability Score Improvement");
		AddFeature(17, "Action Surge (2 uses)");
		AddFeature(17, "Indomitable (3 uses)");
		AddFeature(18, "Subclass Feature");
		AddFeature(19, "Epic Boon");
		AddFeature(20, "Three Extra Attacks (4 attacks)");
	}

	private void AddFeature(int level, string name)
	{
		if (!FeaturesByLevel.ContainsKey(level))
			FeaturesByLevel[level] = new Godot.Collections.Array<string>();
		FeaturesByLevel[level].Add(name);
	}
}
