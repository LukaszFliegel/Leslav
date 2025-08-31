using Godot;

[GlobalClass]
public partial class PlayerCharacterDefinition : Resource
{
    [Export] public PlayerCharacterClassDefinition Definition { get; set; }

    [Export] public string DisplayName { get; set; } = "Unnamed";
    [Export] public CreatureSize Size { get; set; } = CreatureSize.Medium;
    [Export] public Texture2D Portrait { get; set; } 
    [Export] public Alignment Alignment { get; set; } = Alignment.Unaligned;



    // Level & core stats (modifiable in editor / by leveling system)
    [Export] public int Level { get; set; } = 1;
    [Export] public int Strength { get; set; } = 10;
    [Export] public int Dexterity { get; set; } = 10;
    [Export] public int Constitution { get; set; } = 10;
    [Export] public int Intelligence { get; set; } = 10;
    [Export] public int Wisdom { get; set; } = 10;
    [Export] public int Charisma { get; set; } = 10;



    // Ability identifiers (resolved at runtime to AbilityDefinition resources)
    //[Export] public Godot.Collections.Array<string> AbilityIds { get; set; } = new();

    // Simple derived helpers (example ability modifier like D&D style)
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
        int score = GetAbilityScore(ability);
        return (score - 10) / 2; // integer floor for positive/negative
    }
}
