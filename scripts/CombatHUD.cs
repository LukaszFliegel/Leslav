using Godot;
using System;

// Basic HUD script: shows selected character portrait & name; dims when not that character's turn.
public partial class CombatHUD : Control
{
	[Export] public NodePath GameControllerPath { get; set; }
	[Export] public NodePath CombatManagerPath { get; set; }
	[Export] public NodePath PortraitTextureRectPath { get; set; }
	[Export] public NodePath NameLabelPath { get; set; }
	[Export] public Color InactiveTurnTint { get; set; } = new Color(0.75f, 0.75f, 0.75f, 1f);
	[Export] public Color ActiveTurnTint { get; set; } = Colors.White;
	// [Export] public bool AutoFindOnReady { get; set; } = true; // Try to auto locate nodes if paths not set

	private GameController _gameController;
	private CombatManager _combatManager;
	private TextureRect _portrait;
    private Label _nameLabel;
	private PlayerCharacterController _selected;

	public override void _Ready()
	{
		ResolveNodeRefs();
		ConnectSignals();
		Refresh();        
	}

    private void ResolveNodeRefs()
    {
        if (GameControllerPath != null && !GameControllerPath.IsEmpty)
            _gameController = GetNodeOrNull<GameController>(GameControllerPath);
        if (CombatManagerPath != null && !CombatManagerPath.IsEmpty)
            _combatManager = GetNodeOrNull<CombatManager>(CombatManagerPath);
        if (PortraitTextureRectPath != null && !PortraitTextureRectPath.IsEmpty)
            _portrait = GetNodeOrNull<TextureRect>(PortraitTextureRectPath);
        if (NameLabelPath != null && !NameLabelPath.IsEmpty)
            _nameLabel = GetNodeOrNull<Label>(NameLabelPath);

        if (_gameController == null)
        {
            var list = GetTree().GetNodesInGroup("Service.GameController");

            if (list.Count > 0)
                _gameController = (GameController)list[0];
        }

        if (_combatManager == null)
        {
            var list = GetTree().GetNodesInGroup("Service.CombatManager");

            if (list.Count > 0)
                _combatManager = (CombatManager)list[0];
        }

		// if (AutoFindOnReady)
        // {
        // 	// Fallbacks if not explicitly set
        // 	_gameController ??= GetTree().Root.FindChild("GameController", true, false) as GameController;
        // 	_combatManager ??= GetTree().Root.FindChild("CombatManager", true, false) as CombatManager;
        // 	_portrait ??= FindChild("Portrait", true, false) as TextureRect;
        // 	_nameLabel ??= FindChild("NameLabel", true, false) as Label;
        // }
    }

	private void ConnectSignals()
	{
		if (_gameController != null)
		{
			_gameController.Connect(GameController.SignalName.SelectedCharacterChanged, new Callable(this, nameof(OnSelectedChanged)));
		}
		if (_combatManager != null)
		{
			_combatManager.Connect(CombatManager.SignalName.TurnStarted, new Callable(this, nameof(OnTurnStarted)));
		}
	}

	private void OnSelectedChanged(PlayerCharacterController newPc, PlayerCharacterController oldPc)
	{
		GD.Print($"Selected character changed: {newPc?.GetDisplayName()}");
		_selected = newPc;
		Refresh();
	}

	private void OnTurnStarted()
	{
		// Turn advanced, re-evaluate tint
		Refresh();
	}

	private void Refresh()
	{
		if (_portrait != null)
		{
			GD.Print($"Updating portrait for: {_selected?.GetDisplayName()}");
			_portrait.Texture = _selected?.GetPortrait();
			GD.Print($"Updated portrait to: {_portrait.Texture != null}");
		}


		if (_nameLabel != null)
            _nameLabel.Text = _selected?.GetDisplayName() ?? "";

		// Tint HUD depending on if selected can act
		bool active = _selected != null && _combatManager != null && _combatManager.CanAcceptOrders(_selected);
		Modulate = active ? ActiveTurnTint : InactiveTurnTint;
	}
}
