using Godot;
using System;

public partial class Player : CharacterBody3D
{

	//movement
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;

	//Rolling
	public float rollLength = 500f;
	private const float RollSpeed = 12.0f;
	private const float RollDuration = 0.3f;

	private float RollTimer;
	private Vector3 RollDirection;

	//camera
	public Camera3D camera; 
	private SpringArm3D cameraPivot = null!;
	private float yaw;
	private float pitch;
	private const float Sensitivity = 0.003f;


	public override void _Ready()
    {
        camera = GetNode<Camera3D>("SpringArm3D/Camera3D");

		Input.MouseMode = Input.MouseModeEnum.Captured;

		cameraPivot = GetNode<SpringArm3D>("SpringArm3D");
		yaw = cameraPivot.Rotation.Y;
		pitch = cameraPivot.Rotation.X;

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
		Vector2 inputDir = Input.GetVector("a", "d", "w", "s");
		Vector3 direction = camera.GlobalBasis * new Vector3(inputDir.X, 0, inputDir.Y);

		direction.Y = 0;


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



		roll(direction);

		Velocity = velocity;
		MoveAndSlide();
	}

    public override void _UnhandledInput(InputEvent @event)
    {

		//Capture mouse
		if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.Escape)
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
		{
			Input.MouseMode = Input.MouseModeEnum.Captured;
		}

		//Move camera based on mouse movement
		if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			yaw -= motion.Relative.X * Sensitivity;
			pitch = Mathf.Clamp(
				pitch - motion.Relative.Y * Sensitivity,
				Mathf.DegToRad(-70.0f),
				Mathf.DegToRad(35.0f));

			cameraPivot.Rotation = new Vector3(pitch, yaw, 0);
		}
	
    }

	public void roll(Vector3 direction)
	{

		direction.Y = 0;
		direction = direction.Normalized();

		if (Input.IsActionJustPressed("Roll") && RollTimer <= 0)
		{
			RollDirection = direction;

			if (RollDirection.LengthSquared() < 0.0001f)
			{
				RollDirection = -camera.GlobalBasis.Z;
				RollDirection.Y = 0;
				RollDirection = RollDirection.Normalized();
			}

			RollTimer = RollDuration;
		}

		
		Vector3 velocity = Velocity;

		GD.Print("roll");

		if (RollTimer > 0)
		{
			velocity.X = RollDirection.X * RollSpeed;
			velocity.Z = RollDirection.Z * RollSpeed;
			RollTimer = Mathf.Max(0, RollTimer - (float)GetProcessDeltaTime());
		}
		else if (direction != Vector3.Zero)
		{
			velocity.X = direction.X *Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(velocity.Z, 0, Speed);
		}

		Velocity = velocity;

		MoveAndSlide();
		
	}


}
