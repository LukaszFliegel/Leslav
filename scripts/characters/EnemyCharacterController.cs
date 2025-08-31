using Godot;
using System;

public partial class EnemyCharacterController : CharacterBody3D
{
    [Export] public EnemyCharacterDefinition Definition { get; set; }

    [Export] public string DisplayName { get; set; } = "Enemy";
    [Export] public CreatureSize Size { get; set; } = CreatureSize.Medium;
    [Export] public Texture2D Portrait { get; set; }
    [Export] public Alignment Alignment { get; set; } = Alignment.Unaligned;

    [Export] public int ArmorClass { get; set; } = 12; // fallback
    [Export] public int MaxHitPoints { get; set; } = 5; // fallback
    [Export] public int CurrentHitPoints { get; set; } = 5;
    [Export] public float WalkSpeed { get; set; } = 6f; // fallback
    [Export] public float MoveAcceleration { get; set; } = 24f;
    [Export] public float MoveDeceleration { get; set; } = 24f;
    [Export] public float NavigationStopEpsilon { get; set; } = 0.1f;

    [Export] public int Strength { get; set; } = 10; // fallbacks only
    [Export] public int Dexterity { get; set; } = 10;
    [Export] public int Constitution { get; set; } = 10;
    [Export] public int Intelligence { get; set; } = 10;
    [Export] public int Wisdom { get; set; } = 10;
    [Export] public int Charisma { get; set; } = 10;

    protected int ProficiencyBonus => Definition?.ComputedProficiencyBonus ?? 2;
    [Export] public float ChallengeRating { get; set; } = 0.25f; // fallback only

    [Export] public string AgentNodeName { get; set; } = "NavigationAgent3D";
    [Export] public string SelectionIndicatorNodeName { get; set; } = "SelectionIndicator";
    [Export] public PackedScene ModelPrefab { get; set; }    
    [Export] public string GroupName { get; set; } = "EnemyCharacter";

    [Export] public Godot.Collections.Array<string> Traits { get; set; } = new(); // fallback only
    [Export] public Godot.Collections.Array<string> Actions { get; set; } = new();
    [Export] public Godot.Collections.Array<string> Reactions { get; set; } = new();

    private NavigationAgent3D _agent;
    private Node3D _selectionIndicator;
    private bool _selected;

    public override void _Ready()
    {
        _agent = GetNodeOrNull<NavigationAgent3D>(AgentNodeName);
        _selectionIndicator = GetNodeOrNull<Node3D>(SelectionIndicatorNodeName);
        if (_selectionIndicator != null)
            _selectionIndicator.Visible = false;
        if (!IsInGroup(GroupName))
            AddToGroup(GroupName);

        ApplyDefinition();
        if (CurrentHitPoints <= 0)
            CurrentHitPoints = EffectiveMaxHitPoints;
        if (ModelPrefab != null && FindChild("_EnemyModel", false, false) == null)
        {
            var inst = ModelPrefab.Instantiate<Node3D>();
            inst.Name = "_EnemyModel";
            AddChild(inst);
        }
        Name = DisplayName;
    }

    public void Select()
    {
        _selected = true;
        if (_selectionIndicator != null) _selectionIndicator.Visible = true;
    }
    public void Deselect()
    {
        _selected = false;
        if (_selectionIndicator != null) _selectionIndicator.Visible = false;
    }

    public int GetAbilityScore(AbilityScore ability)
    {
        if (Definition != null)
            return Definition.GetAbilityScore(ability);
        return ability switch
        {
            AbilityScore.Strength => Strength,
            AbilityScore.Dexterity => Dexterity,
            AbilityScore.Constitution => Constitution,
            AbilityScore.Intelligence => Intelligence,
            AbilityScore.Wisdom => Wisdom,
            AbilityScore.Charisma => Charisma,
            _ => 0
        };
    }

    public int EffectiveArmorClass => Definition?.ArmorClass ?? ArmorClass;
    public int EffectiveMaxHitPoints => Definition?.MaxHitPoints ?? MaxHitPoints;
    public float EffectiveWalkSpeed => Definition?.WalkSpeed ?? WalkSpeed;

    public bool IsDead => CurrentHitPoints <= 0;
    public void TakeDamage(int amount)
    {
        if (IsDead) return;
        CurrentHitPoints -= Math.Max(0, amount);
        if (CurrentHitPoints <= 0)
        {
            CurrentHitPoints = 0;
            OnDeath();
        }
    }
    public void Heal(int amount)
    {
        if (IsDead) return;
        CurrentHitPoints = Math.Min(EffectiveMaxHitPoints, CurrentHitPoints + Math.Max(0, amount));
    }
    private void OnDeath()
    {
        GD.Print($"[EnemyCharacter] {Name} died.");
    }

    public void MoveTo(Vector3 worldPos)
    {
        if (_agent == null) return;
        _agent.TargetPosition = worldPos;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_agent == null || IsDead) return;
        float dt = (float)delta;
        Vector3 vel = Velocity;

        if (_agent.IsNavigationFinished())
        {
            Vector3 horiz = new Vector3(vel.X, 0, vel.Z).MoveToward(Vector3.Zero, MoveDeceleration * dt);
            vel.X = horiz.X; vel.Z = horiz.Z;
            Velocity = vel;
            MoveAndSlide();
            return;
        }

        Vector3 next = _agent.GetNextPathPosition();
        Vector3 dir = next - GlobalPosition; dir.Y = 0;
        float dist = dir.Length();
        if (dist > NavigationStopEpsilon)
        {
            dir /= dist;
            Vector3 desired = dir * EffectiveWalkSpeed;
            Vector3 horiz = new Vector3(vel.X, 0, vel.Z).MoveToward(desired, MoveAcceleration * dt);
            vel.X = horiz.X; vel.Z = horiz.Z;
            if (horiz.LengthSquared() > 0.0004f)
                LookAt(GlobalPosition + new Vector3(horiz.X, 0, horiz.Z), Vector3.Up);
        }
        else
        {
            Vector3 horiz = new Vector3(vel.X, 0, vel.Z).MoveToward(Vector3.Zero, MoveDeceleration * dt);
            vel.X = horiz.X; vel.Z = horiz.Z;
        }
        Velocity = vel;
        MoveAndSlide();
    }

    public int GetInitiativeDexMod()
    {
        if (Definition != null)
            return Definition.GetDexModifier();
        return (Dexterity - 10) / 2;
    }

    private void ApplyDefinition()
    {
        if (Definition != null)
        {
            if ((string.IsNullOrEmpty(DisplayName) || DisplayName == "Enemy") && !string.IsNullOrEmpty(Definition.DisplayName))
                DisplayName = Definition.DisplayName;
            if (Portrait == null && Definition.Portrait != null)
                Portrait = Definition.Portrait;
            if (ModelPrefab == null && Definition.ModelPrefab != null && FindChild("_EnemyModel", false, false) == null)
            {
                var inst = Definition.ModelPrefab.Instantiate<Node3D>();
                inst.Name = "_EnemyModel";
                AddChild(inst);
            }
        }
    }
}
