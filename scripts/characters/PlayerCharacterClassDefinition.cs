using Godot;
using System;
using System.Collections.Generic;

// Basic class/archetype data container (SRD-derived summary, not full text)
[GlobalClass]
public partial class PlayerCharacterClassDefinition : Resource
{
    [Export] public string Id { get; set; } = "";                // e.g. fighter
    [Export] public string DisplayName { get; protected set; } = "";       // Fighter (read-only after construction)
    [Export] public string Summary { get; set; } = "";           // Short description

    // Core progression
    [Export] public int HitDie { get; set; } = 8;                 // e.g. 10 for Fighter (d10)
    [Export] public Godot.Collections.Array<string> PrimaryAbilities { get; set; } = new(); // STR / DEX etc.
    [Export] public Godot.Collections.Array<string> SavingThrows { get; set; } = new();     // e.g. STR, CON

    // Proficiencies
    [Export] public Godot.Collections.Array<string> ArmorTraining { get; set; } = new();
    [Export] public Godot.Collections.Array<string> WeaponProficiencies { get; set; } = new();
    [Export] public Godot.Collections.Array<string> ToolProficiencies { get; set; } = new();

    // Skills
    [Export] public int SkillChoicesCount { get; set; } = 0;
    [Export] public Godot.Collections.Array<string> SkillChoiceOptions { get; set; } = new();

    // Feature list by level (only names + very short reminder; full rules kept externally)
    [Export] public Godot.Collections.Dictionary<int, Godot.Collections.Array<string>> FeaturesByLevel { get; set; } = new();

    // Optional icon / portrait (class symbol)
    [Export] public Texture2D Icon { get; set; }

    // Helper: get features unlocked at a level
    public Godot.Collections.Array<string> GetFeaturesAtLevel(int level)
    {
        if (FeaturesByLevel.TryGetValue(level, out var arr))
            return arr;
        return new Godot.Collections.Array<string>();
    }
}
