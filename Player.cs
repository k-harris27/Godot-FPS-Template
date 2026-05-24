using Godot;

[GlobalClass]
public partial class Player : CharacterBody3D
{
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;

	public Camera3D Camera;

	public override void _Ready()
	{
		Camera = GetNode<Camera3D>("Camera3D");
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.

		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.

		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.

		Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (Input.MouseMode == Input.MouseModeEnum.Captured && @event is InputEventMouseMotion mouseMotionEvent)
		{
			// Rotate player around y, rotate camera around x.
			RotateY(-mouseMotionEvent.Relative.X * 0.005f);
			Camera.RotateX(-mouseMotionEvent.Relative.Y * 0.005f);
			Camera.RotationDegrees = Camera.RotationDegrees with { X = Mathf.Clamp(Camera.RotationDegrees.X, -85, 85) };
		}
		if (@event is InputEventKey keyPressEvent)
		{
			if (keyPressEvent.Keycode == Key.Escape && keyPressEvent.Pressed)
			{
				Input.MouseMode = Input.MouseModeEnum.Visible;
			}
		}
		if (@event is InputEventMouseButton mouseButtonEvent)
		{
			if (mouseButtonEvent.ButtonIndex == MouseButton.Left && mouseButtonEvent.Pressed)
			{
				Input.MouseMode = Input.MouseModeEnum.Captured;
			}
		}
	}
}
