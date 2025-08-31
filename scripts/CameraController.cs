using Godot;
using System;

public partial class CameraController : Camera3D
{
	// Movement settings editable in the Godot editor
	[Export] public float MoveSpeed { get; set; } = 20f;          // Max horizontal speed (units / sec)
	[Export] public float Acceleration { get; set; } = 40f;       // Acceleration when starting / changing direction
	[Export] public float Deceleration { get; set; } = 80f;       // Deceleration when no input (should be >= Acceleration for snappy stop)
	[Export] public float RotationSpeedDeg { get; set; } = 90f;   // Q/E yaw rotation speed (degrees / sec)

	// Zoom settings (camera height for top‑down view)
	[Export] public float MinZoomHeight { get; set; } = 8f;       // Closest (lowest Y) camera height
	[Export] public float MaxZoomHeight { get; set; } = 45f;      // Farthest (highest Y) camera height
	[Export] public float ZoomStep { get; set; } = 3f;            // Wheel step amount (height units)
	[Export] public float ZoomSmoothing { get; set; } = 10f;      // Higher = snappier zoom interpolation

	// World bounds (cannot export nullable types; use enable flags instead)
	[ExportGroup("World Bounds")]
	[Export] public bool LimitX { get; set; } = false;
	[Export] public Vector2 WorldLimitX { get; set; } = new Vector2(-100f, 100f); // (min, max)
	[Export] public bool LimitZ { get; set; } = false;
	[Export] public Vector2 WorldLimitZ { get; set; } = new Vector2(-100f, 100f); // (min, max)

	private Vector3 _velocity = Vector3.Zero;
	private float _targetHeight;   // Desired Y based on zoom input
	private float _currentHeight;  // Smoothed Y applied to camera

	public override void _Ready()
	{
		_currentHeight = GlobalPosition.Y;
		_currentHeight = Mathf.Clamp(_currentHeight, MinZoomHeight, MaxZoomHeight);
		_targetHeight = _currentHeight;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.Pressed)
		{
			if (mb.ButtonIndex == MouseButton.WheelUp)
			{
				_targetHeight -= ZoomStep; // Zoom in (lower height)
			}
			else if (mb.ButtonIndex == MouseButton.WheelDown)
			{
				_targetHeight += ZoomStep; // Zoom out (raise height)
			}
			_targetHeight = Mathf.Clamp(_targetHeight, MinZoomHeight, MaxZoomHeight);
		}
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;

		// Handle rotation (Q/E or mapped actions)
		int rotDir = GetRotationInput();
		if (rotDir != 0)
		{
			RotateY(Mathf.DegToRad(rotDir * RotationSpeedDeg * dt));
		}

		Vector2 input2D = GetMovementInput();
		Vector3 desiredVelocity = Vector3.Zero;
		bool hasInput = input2D.LengthSquared() > 0.0001f;
		if (hasInput)
		{
			input2D = input2D.Normalized();
			// Movement relative to current camera orientation (flattened)
			Vector3 forward = -GlobalTransform.Basis.Z; // Camera forward
			forward.Y = 0f; forward = forward.Normalized();
			Vector3 right = GlobalTransform.Basis.X; right.Y = 0f; right = right.Normalized();
			desiredVelocity = (right * input2D.X + forward * input2D.Y) * MoveSpeed;
		}

		// Use separate accel / decel
		float accel = hasInput ? Acceleration : Deceleration;
		_velocity = _velocity.MoveToward(desiredVelocity, accel * dt);
		// Snap tiny residual velocity to zero when no input
		if (!hasInput && _velocity.LengthSquared() < 0.0001f)
			_velocity = Vector3.Zero;

		// Integrate position (keep Y managed by zoom system)
		Vector3 pos = GlobalPosition;
		pos += _velocity * dt;

		// Apply world bounds if enabled
		if (LimitX)
			pos.X = Mathf.Clamp(pos.X, WorldLimitX.X, WorldLimitX.Y);
		if (LimitZ)
			pos.Z = Mathf.Clamp(pos.Z, WorldLimitZ.X, WorldLimitZ.Y);

		// Smooth zoom height interpolation (exponential smoothing)
		_currentHeight = Mathf.Lerp(_currentHeight, _targetHeight, 1f - Mathf.Exp(-ZoomSmoothing * dt));
		pos.Y = _currentHeight;

		GlobalPosition = pos;
	}

	private Vector2 GetMovementInput()
	{
		// Support custom actions if user mapped them; fallback to WASD keys directly.
		float x = 0f;
		float y = 0f;

		bool forward = Input.IsActionPressed("move_forward") || Input.IsActionPressed("ui_up") || Input.IsPhysicalKeyPressed(Key.W);
		bool back = Input.IsActionPressed("move_back") || Input.IsActionPressed("ui_down") || Input.IsPhysicalKeyPressed(Key.S);
		bool left = Input.IsActionPressed("move_left") || Input.IsActionPressed("ui_left") || Input.IsPhysicalKeyPressed(Key.A);
		bool right = Input.IsActionPressed("move_right") || Input.IsActionPressed("ui_right") || Input.IsPhysicalKeyPressed(Key.D);

		if (forward) y += 1f;
		if (back) y -= 1f;
		if (left) x -= 1f;
		if (right) x += 1f;

		return new Vector2(x, y);
	}

	private int GetRotationInput()
	{
		int dir = 0;
		bool left = Input.IsActionPressed("rotate_left") || Input.IsPhysicalKeyPressed(Key.Q);
		bool right = Input.IsActionPressed("rotate_right") || Input.IsPhysicalKeyPressed(Key.E);
		if (left) dir -= 1;
		if (right) dir += 1;
		return dir;
	}
}
