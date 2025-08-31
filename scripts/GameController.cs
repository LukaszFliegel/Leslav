using Godot;
using System;

public partial class GameController : Node3D
{
	[Signal] public delegate void SelectedCharacterChangedEventHandler(PlayerCharacterController newCharacter, PlayerCharacterController oldCharacter);
	[Export] public NodePath CameraPath { get; set; } // Assign a Camera3D (e.g., your CameraController) in the editor
	[Export] public float RaycastMaxDistance { get; set; } = 500f;
	[Export] public string AdventurerGroup { get; set; } = "PlayerCharacterController"; // Group name used by CharacterController
	[Export] public bool DebugSelection { get; set; } = true; // Enable verbose selection debug
	[Export] public string[] SelectionMarkerNodeNames { get; set; } = new [] { "Outline", "SelectionRing", "SelectionIndicator" }; // restored

	private Camera3D _camera;
	private PlayerCharacterController _selected;

	public override void _Ready()
	{
		AddToGroup("Service.GameController");
		
		if (CameraPath != null && !CameraPath.IsEmpty)
		{
			_camera = GetNodeOrNull<Camera3D>(CameraPath);
		}
		if (_camera == null)
		{
			// Try to find one automatically
			_camera = GetViewport().GetCamera3D();
		}		
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (_camera == null)
			return;

		if (@event is InputEventMouseButton mb && mb.Pressed)
		{
			if (mb.ButtonIndex == MouseButton.Left)
			{
				HandleSelection(mb.Position);
			}
			else if (mb.ButtonIndex == MouseButton.Right)
			{
				HandleMoveCommand(mb.Position);
			}
		}
	}

	private void HandleSelection(Vector2 screenPos)
	{
		if (DebugSelection) GD.Print($"[Select] Click at screen {screenPos}");
		var hit = RaycastFromScreen(screenPos);
		if (DebugSelection) GD.Print($"[Select] Hit={hit.Hit} Pos={(hit.Hit?hit.Position.ToString():"<none>")} Collider={(hit.Collider as Node)?.GetPath() ?? hit.Collider?.ToString() ?? "<null>"}");
		if (hit.Hit && hit.Collider is Node colliderNode)
		{
			var selectable = ResolveSelectable(colliderNode);
			if (selectable != null)
			{
				if (DebugSelection) GD.Print($"[Select] Resolved selectable: {selectable.GetPath()}");
				SetSelected(selectable as PlayerCharacterController);
				return;
			}
			else if (DebugSelection) GD.Print("[Select] No selectable ancestor in group");
		}
		// Clicked empty space / non-adventurer => deselect
		if (DebugSelection) GD.Print("[Select] Deselecting (empty space)");
		SetSelected(null);
	}

	private void HandleMoveCommand(Vector2 screenPos)
	{
		if (_selected == null) { if (DebugSelection) GD.Print("[Move] No selection to move"); return; }
		if (DebugSelection) GD.Print($"[Move] Click at screen {screenPos}");
		var hit = RaycastFromScreen(screenPos, collideWithAreas: false, collideWithBodies: true);
		if (DebugSelection) GD.Print($"[Move] Hit={hit.Hit} Pos={(hit.Hit?hit.Position.ToString():"<none>")} Collider={(hit.Collider as Node)?.GetPath() ?? hit.Collider?.ToString() ?? "<null>"}");
		if (!hit.Hit) { if (DebugSelection) GD.Print("[Move] No hit"); return; }

		if (hit.Collider is Node n)
		{
			var selectable = ResolveSelectable(n);
			if (selectable != null && selectable != _selected)
			{
				if (DebugSelection) GD.Print($"[Move] Clicked another selectable; switching to {selectable.Name}");
				SetSelected(selectable as PlayerCharacterController);
				return;
			}
		}

		var targetPoint = hit.Position;
		if (DebugSelection) GD.Print($"[Move] Issuing move to {targetPoint}");
		_selected?.MoveTo(targetPoint);
	}

	private void SetSelected(PlayerCharacterController newSelection)
	{
		if (_selected == newSelection)
			return;

		var old = _selected;
		if (old != null)
		{
			old.Deselect();
			ToggleSelectionMarkers(old, false); // hide old outline
		}
		_selected = newSelection;
		if (_selected != null)
		{
			_selected.Select();
			ToggleSelectionMarkers(_selected, true); // show new outline
		}
		EmitSignal(SignalName.SelectedCharacterChanged, _selected, old);
		GD.Print($"Selected: {_selected?.Name ?? "<none>"}");
	}

	private Node3D ResolveSelectable(Node node)
	{
		if (DebugSelection) GD.Print($"[Resolve] Start from {(node as Node)?.GetPath()}");
		while (node != null)
		{
			if (node is Node3D n3)
			{
				if (DebugSelection) GD.Print($"[Resolve] Check {n3.GetPath()} Groups=[{string.Join(',', n3.GetGroups())}]");
				if (n3.IsInGroup(AdventurerGroup))
				{
					if (DebugSelection) GD.Print($"[Resolve] Found selectable {n3.Name}");
					return n3;
				}
			}
			node = node.GetParent();
		}
		if (DebugSelection) GD.Print("[Resolve] No selectable ancestor");
		return null;
	}

	private void ToggleSelectionMarkers(Node3D unit, bool on)
	{
		if (unit == null) return;
		foreach (var name in SelectionMarkerNodeNames)
		{
			if (string.IsNullOrEmpty(name)) continue;
			var marker = unit.FindChild(name, true, false) as Node3D;
			if (marker != null)
			{
				marker.Visible = on;
				if (DebugSelection) GD.Print($"[Marker] {(on?"Show":"Hide")} '{name}' under {unit.Name}");
			}
		}
	}

	private (bool Hit, Vector3 Position, object Collider) RaycastFromScreen(Vector2 screenPos, bool collideWithBodies = true, bool collideWithAreas = true)
	{
		var viewport = GetViewport();
		if (_camera == null)
		{
			if (DebugSelection) GD.Print("[Raycast] No camera");
			return (false, Vector3.Zero, null);
		}

		Vector3 from = _camera.ProjectRayOrigin(screenPos);
		Vector3 dir = _camera.ProjectRayNormal(screenPos);
		Vector3 to = from + dir * RaycastMaxDistance;

		var space = GetWorld3D().DirectSpaceState;
		var query = PhysicsRayQueryParameters3D.Create(from, to);
		query.CollideWithBodies = collideWithBodies;
		query.CollideWithAreas = collideWithAreas;
		var result = space.IntersectRay(query);
		if (result.Count == 0)
		{
			if (DebugSelection) GD.Print("[Raycast] No hit");
			return (false, Vector3.Zero, null);
		}

		var pos = (Vector3)result["position"].As<Vector3>();
		var colliderVariant = result["collider"]; // Variant
		Node colliderNode = colliderVariant.VariantType == Variant.Type.Object ? colliderVariant.As<Node>() : null;
		if (DebugSelection) GD.Print($"[Raycast] Hit at {pos} collider={(colliderNode != null ? colliderNode.GetPath() : colliderVariant.ToString())}");
		return (true, pos, colliderNode ?? (object)colliderVariant);
	}
}
