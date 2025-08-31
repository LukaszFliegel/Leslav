// Standard six ability scores
public enum AbilityScore
{
	Strength,
	Dexterity,
	Constitution,
	Intelligence,
	Wisdom,
	Charisma
}

public static class AbilityScoreExtensions
{
	public static string ToAbbrev(this AbilityScore a) => a switch
	{
		AbilityScore.Strength => "STR",
		AbilityScore.Dexterity => "DEX",
		AbilityScore.Constitution => "CON",
		AbilityScore.Intelligence => "INT",
		AbilityScore.Wisdom => "WIS",
		AbilityScore.Charisma => "CHA",
		_ => "?"
	};
}
