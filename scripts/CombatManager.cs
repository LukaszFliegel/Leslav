using Godot;
using System;
using System.Collections.Generic;

// Bare-bones combat manager: gathers actors on load, rolls initiative, stores ordered list.
public partial class CombatManager : Node
{
	[Signal] public delegate void TurnStartedEventHandler(); // placeholder for future when turns advance
	[Export] public string PlayerGroupName { get; set; } = "PlayerCharacterController";
	[Export] public string EnemyGroupName { get; set; } = "EnemyCharacter";

	public class InitiativeEntry
	{
		public Node3D Node;          // Reference to the scene node (PlayerCharacterController / EnemyCharacter)
        public bool IsPlayer;         // True if player-controlled
		public int Roll;              // Final initiative result (d20 + modifiers)
		public int DexMod;            // Dexterity modifier used (for tie-breaker)
		public int OriginalIndex;     // Stable index for final tie fallback
	}

	private readonly List<InitiativeEntry> _initiativeOrder = new();
	private int _currentIndex = -1; // Not used yet, placeholder for turn progression

	public IReadOnlyList<InitiativeEntry> InitiativeOrder => _initiativeOrder;
	public InitiativeEntry CurrentInitiativeEntry => (_currentIndex >= 0 && _currentIndex < _initiativeOrder.Count) ? _initiativeOrder[_currentIndex] : null;

	private RandomNumberGenerator _rng;

    public override void _Ready()
    {
        AddToGroup("Service.CombatManager");

        _rng = new RandomNumberGenerator();
        _rng.Randomize();
        // StartCombat();
        CallDeferred(nameof(StartCombat));
	}

	// Entry point: gather all combatants & build initiative order
	private void StartCombat()
	{
		_initiativeOrder.Clear();

		int original = 0;
		// Players
		foreach (var node in GetTree().GetNodesInGroup(PlayerGroupName))
		{
			if (node is Node3D n3)
			{
				_initiativeOrder.Add(RollInitiativeForNode(n3, true, original++));
			}
		}
		// Enemies
		foreach (var node in GetTree().GetNodesInGroup(EnemyGroupName))
		{
			if (node is Node3D n3)
			{
				_initiativeOrder.Add(RollInitiativeForNode(n3, false, original++));
			}
		}

		// Sort: higher roll first, then DexMod, then original index
		_initiativeOrder.Sort((a, b) =>
		{
			int cmp = b.Roll.CompareTo(a.Roll);
			if (cmp != 0) return cmp;
			cmp = b.DexMod.CompareTo(a.DexMod);
			if (cmp != 0) return cmp;
			return a.OriginalIndex.CompareTo(b.OriginalIndex);
		});

		_currentIndex = _initiativeOrder.Count > 0 ? 0 : -1;

		if (_currentIndex >= 0)
			EmitSignal(SignalName.TurnStarted); // initial turn start

		PrintInitiativeDebug();
	}

	private InitiativeEntry RollInitiativeForNode(Node3D node, bool isPlayer, int originalIndex)
	{
		int dexMod = 0;
        // Attempt to read from PlayerCharacterController definition if available
        if (isPlayer && node is PlayerCharacterController pc && pc.PlayerCharacterDefinition != null)
		{
			dexMod = pc.PlayerCharacterDefinition.GetAbilityModifier(AbilityScore.Dexterity);
		}
		// For enemies, read from EnemyCharacter script
		else if (!isPlayer && node is EnemyCharacterController ec)
		{
			dexMod = ec.GetInitiativeDexMod();
		}
		int d20 = _rng.RandiRange(1, 20);
		int roll = d20 + dexMod; // future: add feats / bonuses
		return new InitiativeEntry
		{
			Node = node,
			IsPlayer = isPlayer,
			Roll = roll,
			DexMod = dexMod,
			OriginalIndex = originalIndex
		};
	}

	private void PrintInitiativeDebug()
	{
		GD.Print("[CombatManager] Initiative order:");
		for (int i = 0; i < _initiativeOrder.Count; i++)
		{
			var e = _initiativeOrder[i];
			string displayName = GetDisplayNameForNode(e.Node, e.IsPlayer);
			GD.Print($"  {i+1}. {displayName}  Roll={e.Roll} (d20+dex) DexMod={e.DexMod} Player={e.IsPlayer}");
		}
	}

	private string GetDisplayNameForNode(Node3D node, bool isPlayer)
	{
		if (isPlayer && node is PlayerCharacterController pc)
		{
			// For players: Character name (Class) - e.g. "Thorin (Fighter)"
			string charName = pc.PlayerCharacterDefinition?.DisplayName ?? pc.Name;
			string className = pc.PlayerCharacterDefinition?.Definition?.DisplayName;
			if (!string.IsNullOrEmpty(className))
				return $"{charName} ({className})";
			return charName;
		}
		if (!isPlayer && node is EnemyCharacterController ec)
		{
			// For enemies: prefer instance DisplayName, then definition DisplayName, then node name
			if (!string.IsNullOrEmpty(ec.DisplayName) && ec.DisplayName != "Enemy")
				return ec.DisplayName;
			if (ec.Definition != null && !string.IsNullOrEmpty(ec.Definition.DisplayName))
				return ec.Definition.DisplayName;
			return ec.Name;
		}
		return node.Name;
	}

	public bool CanAcceptOrders(PlayerCharacterController playerCharacterController)
	{
		if (playerCharacterController == null) return false;
		var currentInitiativeEntry = CurrentInitiativeEntry;
		return currentInitiativeEntry != null && currentInitiativeEntry.IsPlayer && currentInitiativeEntry.Node == playerCharacterController;
	}
}
