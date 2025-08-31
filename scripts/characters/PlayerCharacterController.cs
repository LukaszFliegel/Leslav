using Godot;
using System;

public partial class PlayerCharacterController : CharacterBody3D
{
	[Export] public float MoveSpeed { get; set; } = 4f;
	[Export] public float Acceleration { get; set; } = 20f;
	[Export] public float Deceleration { get; set; } = 20f;
	[Export] public string AgentNodeName { get; set; } = "NavigationAgent3D";
	[Export] public string SelectionIndicatorNodeName { get; set; } = "SelectionIndicator";
	[Export] public string GroupName { get; set; } = "PlayerCharacterController";
	[Export] public PlayerCharacterDefinition PlayerCharacterDefinition { get; set; }

	private NavigationAgent3D _agent;
	private Node3D _selectionIndicator;
	private bool _selected;

	public override void _Ready()
	{
		_agent = GetNodeOrNull<NavigationAgent3D>(AgentNodeName);
		if (_agent == null)
			GD.PrintErr($"[PlayerCharacterController] NavigationAgent3D '{AgentNodeName}' not found under {Name}");

		_selectionIndicator = GetNodeOrNull<Node3D>(SelectionIndicatorNodeName);

		if (_selectionIndicator != null)
			_selectionIndicator.Visible = _selected; // ensure initial state

		if (!IsInGroup(GroupName))
			AddToGroup(GroupName);
	}

	public void Select()
	{
		_selected = true;
		if (_selectionIndicator != null)
			_selectionIndicator.Visible = true;
	}

	public void Deselect()
	{
		_selected = false;
		if (_selectionIndicator != null)
			_selectionIndicator.Visible = false;
	}

	public Texture2D GetPortrait() => PlayerCharacterDefinition?.Portrait;
	public string GetDisplayName() => PlayerCharacterDefinition?.DisplayName ?? Name;

	public void MoveTo(Vector3 pos)
	{
		if (_agent == null) return;
		_agent.TargetPosition = pos;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_agent == null) return;
		float dt = (float)delta;

		Vector3 vel = Velocity;

		if (_agent.IsNavigationFinished())
		{
			// Decelerate to stop
			Vector3 horiz = new Vector3(vel.X, 0f, vel.Z);
			horiz = horiz.MoveToward(Vector3.Zero, Deceleration * dt);
			vel.X = horiz.X;
			vel.Z = horiz.Z;
			Velocity = vel;
			MoveAndSlide();
			return;
		}

		Vector3 nextPos = _agent.GetNextPathPosition();
		Vector3 dir = nextPos - GlobalPosition;
		dir.Y = 0f;
		float dist = dir.Length();
		if (dist > 0.05f)
		{
			dir = dir / dist; // normalize
			Vector3 desired = dir * MoveSpeed;
			Vector3 currentHoriz = new Vector3(vel.X, 0f, vel.Z);
			currentHoriz = currentHoriz.MoveToward(desired, Acceleration * dt);
			vel.X = currentHoriz.X;
			vel.Z = currentHoriz.Z;

			// Face movement direction
			if (currentHoriz.LengthSquared() > 0.0004f)
			{
				LookAt(GlobalPosition + new Vector3(currentHoriz.X, 0f, currentHoriz.Z), Vector3.Up);
			}
		}
		else
		{
			// Close enough to next waypoint
			Vector3 horiz = new Vector3(vel.X, 0f, vel.Z);
			horiz = horiz.MoveToward(Vector3.Zero, Deceleration * dt);
			vel.X = horiz.X;
			vel.Z = horiz.Z;
		}

		Velocity = vel;
		MoveAndSlide();
	}
}
