using Godot;
using System;

using MinecraftClone.InventorySystem;
using MinecraftClone.WorldSystem;
using MinecraftClone.Mobs;

namespace MinecraftClone.Player;

public partial class PlayerController : CharacterBody3D
{
	// ---------------------------------------------------------
	// Публичные ссылки
	// ---------------------------------------------------------

	public WorldManager World { get; set; } = null!;

	public Inventory Inventory { get; private set; } = null!;

	public InventoryUI InventoryUI { get; set; } = null!;

	public FurnaceUI FurnaceUI { get; set; } = null!;

	public StationManager Stations { get; set; } = null!;

	public PlayerModel Model { get; private set; } = null!;

	public Camera3D Camera { get; private set; } = null!;

	// ---------------------------------------------------------
	// Настройки
	// ---------------------------------------------------------

	private const float WalkSpeed = 5f;
	private const float SprintSpeed = 8f;
	private const float JumpVelocity = 7f;
	private const float Gravity = 20f;

	private const float MouseSensitivity = 0.0025f;
	private const float InteractionDistance = 6f;

	private const float MaxCameraPitch = 1.45f;

	// ---------------------------------------------------------
	// Внутренние узлы
	// ---------------------------------------------------------

	private Node3D _cameraPivot = null!;

	private RayCast3D _interactionRay = null!;

	private Label _debugLabel = null!;

	private float _cameraPitch;
	private float _attackCooldown;

	public bool _thirdPerson;
	private bool _controlsEnabled = true;

	private bool _inventoryInitialized;

	// ---------------------------------------------------------
	// Инициализация
	// ---------------------------------------------------------

	public override void _Ready()
	{
		AddToGroup("player");

		CreateInputActions();
		CreateCollision();
		CreateModel();
		CreateCamera();
		CreateInteractionRay();
		CreateDebugLabel();

		CreateInventory();

		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	private void CreateInputActions()
	{
		AddKeyAction("move_forward", Key.W);
		AddKeyAction("move_backward", Key.S);
		AddKeyAction("move_left", Key.A);
		AddKeyAction("move_right", Key.D);

		AddKeyAction("jump", Key.Space);
		AddKeyAction("sprint", Key.Shift);

		AddKeyAction("inventory", Key.E);

		AddKeyAction("camera_toggle", Key.F5);

		for (int i = 0; i < 9; i++)
		{
			AddKeyAction(
				$"hotbar_{i}",
				(Key)((int)Key.Key1 + i)
			);
		}

		AddMouseAction("hotbar_wheel_up", MouseButton.WheelUp);
		AddMouseAction("hotbar_wheel_down", MouseButton.WheelDown);

		AddMouseAction("attack", MouseButton.Left);
		AddMouseAction("place_block", MouseButton.Right);
	}

	private static void AddKeyAction(string action, Key key)
	{
		if (!InputMap.HasAction(action))
			InputMap.AddAction(action);

		foreach (InputEvent existing in InputMap.ActionGetEvents(action))
		{
			if (existing is InputEventKey existingKey &&
				existingKey.PhysicalKeycode == key)
			{
				return;
			}
		}

		InputMap.ActionAddEvent(
			action,
			new InputEventKey
			{
				PhysicalKeycode = key
			}
		);
	}

	private static void AddMouseAction(
		string action,
		MouseButton button)
	{
		if (!InputMap.HasAction(action))
			InputMap.AddAction(action);

		foreach (InputEvent existing in InputMap.ActionGetEvents(action))
		{
			if (existing is InputEventMouseButton existingMouse &&
				existingMouse.ButtonIndex == button)
			{
				return;
			}
		}

		InputMap.ActionAddEvent(
			action,
			new InputEventMouseButton
			{
				ButtonIndex = button
			}
		);
	}

	// ---------------------------------------------------------
	// Коллизия
	// ---------------------------------------------------------

	private void CreateCollision()
	{
		var collision = new CollisionShape3D
		{
			Name = "PlayerCollision",
			Shape = new CapsuleShape3D
			{
				Radius = 0.35f,
				Height = 1.8f
			},
			Position = new Vector3(0, 0.9f, 0)
		};

		AddChild(collision);
	}

	// ---------------------------------------------------------
	// Модель игрока
	// ---------------------------------------------------------

	private void CreateModel()
	{
		Model = new PlayerModel
		{
			Name = "PlayerModel"
		};

		AddChild(Model);

		if (GameManager.Instance != null)
		{
			Model.SetCharacter(
				(int)GameManager.Instance.SelectedCharacter
			);
		}

		Model.SetVisible(_thirdPerson);
	}

	// ---------------------------------------------------------
	// Камера
	// ---------------------------------------------------------

	private void CreateCamera()
	{
		_cameraPivot = new Node3D
		{
			Name = "CameraPivot",
			Position = new Vector3(0, 1.55f, 0)
		};

		AddChild(_cameraPivot);

		Camera = new Camera3D
		{
			Name = "PlayerCamera",
			Current = true,
			Fov = 75f,
			Near = 0.05f,
			Far = 1000f,
			Position = new Vector3(0, 0, 0)
		};

		_cameraPivot.AddChild(Camera);
	}

	private void CreateInteractionRay()
	{
		_interactionRay = new RayCast3D
		{
			Name = "InteractionRay",
			TargetPosition = new Vector3(0, 0, -InteractionDistance),
			Enabled = true,
			CollideWithBodies = true,
			CollideWithAreas = false
		};

		Camera.AddChild(_interactionRay);
	}

	private void CreateDebugLabel()
	{
		_debugLabel = new Label
		{
			Name = "PlayerDebug",
			Position = new Vector2(12, 12),
			Text = ""
		};
	}

	// ---------------------------------------------------------
	// Инвентарь
	// ---------------------------------------------------------

	private void CreateInventory()
	{
		if (_inventoryInitialized)
			return;

		Inventory = new Inventory
		{
			Name = "PlayerInventory"
		};

		AddChild(Inventory);

		Inventory.AddStartingItems();

		_inventoryInitialized = true;
	}

	public void SetInventoryUI(InventoryUI ui)
	{
		InventoryUI = ui;

		if (InventoryUI != null)
			InventoryUI.Initialize(Inventory);
	}

	public void SetFurnaceUI(FurnaceUI ui)
	{
		FurnaceUI = ui;
	}

	public void SetStationManager(StationManager manager)
	{
		Stations = manager;
	}

	// ---------------------------------------------------------
	// Обработка ввода
	// ---------------------------------------------------------

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventKey keyEvent &&
			keyEvent.Pressed &&
			!keyEvent.Echo &&
			keyEvent.Keycode == Key.Escape)
		{
			if (InventoryUI != null &&
				InventoryUI.IsInventoryVisible)
			{
				InventoryUI.SetInventoryVisible(false);
				return;
			}

			if (FurnaceUI != null && FurnaceUI.Visible)
			{
				FurnaceUI.Visible = false;
				Input.MouseMode = Input.MouseModeEnum.Captured;
				return;
			}

			if (Input.MouseMode == Input.MouseModeEnum.Captured)
				Input.MouseMode = Input.MouseModeEnum.Visible;
			else
				Input.MouseMode = Input.MouseModeEnum.Captured;

			return;
		}

		if (@event is InputEventMouseMotion mouseMotion &&
			Input.MouseMode == Input.MouseModeEnum.Captured &&
			_controlsEnabled)
		{
			RotateCamera(mouseMotion.Relative);
		}
	}

	public override void _Process(double delta)
	{
		if (!_controlsEnabled)
			return;

		HandleHotbarInput();
		HandleInventoryInput();
		HandleCameraInput();

		UpdateDebugLabel();
	}

	private void HandleHotbarInput()
	{
		if (Inventory == null)
			return;

		for (int i = 0; i < 9; i++)
		{
			if (Input.IsActionJustPressed($"hotbar_{i}"))
				Inventory.SelectHotbar(i);
		}

		if (Input.IsActionJustPressed("hotbar_wheel_up"))
		{
			Inventory.SelectHotbar(
				(Inventory.SelectedHotbarSlot + 1) % 9
			);
		}
		else if (Input.IsActionJustPressed("hotbar_wheel_down"))
		{
			Inventory.SelectHotbar(
				(Inventory.SelectedHotbarSlot + 8) % 9
			);
		}
	}

	private void HandleInventoryInput()
	{
		if (!Input.IsActionJustPressed("inventory"))
			return;

		if (InventoryUI == null)
			return;

		if (FurnaceUI != null && FurnaceUI.Visible)
			return;

		InventoryUI.SetInventoryVisible(
			!InventoryUI.IsInventoryVisible
		);
	}

	private void HandleCameraInput()
	{
		if (Input.IsActionJustPressed("camera_toggle"))
			ToggleCameraMode();
	}

	private void RotateCamera(Vector2 motion)
	{
		RotateY(-motion.X * MouseSensitivity);

		_cameraPitch -= motion.Y * MouseSensitivity;

		_cameraPitch = Mathf.Clamp(
			_cameraPitch,
			-MaxCameraPitch,
			MaxCameraPitch
		);

		_cameraPivot.Rotation = new Vector3(
			_cameraPitch,
			0,
			0
		);
	}

	private void ToggleCameraMode()
	{
		_thirdPerson = !_thirdPerson;

		if (_thirdPerson)
		{
			Camera.Position = new Vector3(0, 0.5f, 3.5f);
			Camera.Rotation = new Vector3(0, Mathf.Pi, 0);
		}
		else
		{
			Camera.Position = Vector3.Zero;
			Camera.Rotation = Vector3.Zero;
		}

		Model.SetVisible(_thirdPerson);
	}

	// ---------------------------------------------------------
	// Физика и движение
	// ---------------------------------------------------------

	public override void _PhysicsProcess(double delta)
	{
		if (!_controlsEnabled ||
			Input.MouseMode != Input.MouseModeEnum.Captured ||
			IsAnyWindowOpen())
		{
			Velocity = new Vector3(0, Velocity.Y, 0);

			if (!IsOnFloor())
				Velocity += Vector3.Down * Gravity * (float)delta;

			MoveAndSlide();
			return;
		}

		float dt = (float)delta;

		HandleMovement(dt);
		HandleActions(dt);

		MoveAndSlide();

		if (World != null)
			World.SetFocusPosition(GlobalPosition);

		if (Model != null)
		{
			Vector2 movement = new Vector2(
				Velocity.X,
				Velocity.Z
			);

			if (movement.LengthSquared() > 0.1f)
				Model.AnimateWalk(dt * movement.Length());
			else
				Model.StopAnimation();
		}
	}

	private bool IsAnyWindowOpen()
	{
		return
			(InventoryUI != null &&
			 InventoryUI.IsInventoryVisible) ||
			(FurnaceUI != null &&
			 FurnaceUI.Visible);
	}

	private void HandleMovement(float delta)
	{
		Vector2 input = Input.GetVector(
			"move_left",
			"move_right",
			"move_forward",
			"move_backward"
		);

		Vector3 direction =
			Transform.Basis * new Vector3(input.X, 0, input.Y);

		direction.Y = 0;

		if (direction.LengthSquared() > 0.001f)
			direction = direction.Normalized();

		bool sprinting = Input.IsActionPressed("sprint");
		float speed = sprinting ? SprintSpeed : WalkSpeed;

		Velocity = new Vector3(
			direction.X * speed,
			Velocity.Y,
			direction.Z * speed
		);

		if (!IsOnFloor())
		{
			Velocity += Vector3.Down * Gravity * delta;
		}
		else if (Velocity.Y < 0)
		{
			Velocity = new Vector3(
				Velocity.X,
				0,
				Velocity.Z
			);
		}

		if (IsOnFloor() && Input.IsActionJustPressed("jump"))
			Velocity = new Vector3(Velocity.X, JumpVelocity, Velocity.Z);

		if (sprinting && input.LengthSquared() > 0.1f &&
			GameManager.Instance != null)
		{
			GameManager.Instance.HungerTimer += delta * 2f;
		}
	}

	// ---------------------------------------------------------
	// Атака и взаимодействие
	// ---------------------------------------------------------

	private void HandleActions(float delta)
	{
		_attackCooldown -= delta;

		if (_attackCooldown > 0)
			return;

		if (Input.IsActionJustPressed("attack"))
		{
			Attack();
			_attackCooldown = 0.35f;
		}

		if (Input.IsActionJustPressed("place_block"))
		{
			if (!TryOpenStation())
				PlaceSelectedBlock();

			_attackCooldown = 0.2f;
		}
	}

	private bool TryGetRayHit(out Godot.Collections.Dictionary hit)
	{
		hit = new Godot.Collections.Dictionary();

		if (Camera == null)
			return false;

		Vector3 from = Camera.GlobalPosition;

		Vector3 to =
			from +
			-Camera.GlobalTransform.Basis.Z * InteractionDistance;

		var query = PhysicsRayQueryParameters3D.Create(from, to);

		query.Exclude = new Godot.Collections.Array<Rid>
{
	GetRid()
};


		hit = GetWorld3D().DirectSpaceState.IntersectRay(query);

		return hit.Count > 0;
	}

	private void Attack()
	{
		if (!TryGetRayHit(out var hit))
			return;

		if (!hit.ContainsKey("collider"))
			return;

		Node collider = hit["collider"].AsGodotObject() as Node;

		if (collider is PassiveMob mob)
		{
			mob.TakeDamage(1, GlobalPosition);
			return;
		}

		if (World == null)
			return;

		Vector3 position = (Vector3)hit["position"];
		Vector3 normal = (Vector3)hit["normal"];

		Vector3 blockPoint = position - normal * 0.02f;

		Vector3I blockPosition = new(
			Mathf.FloorToInt(blockPoint.X),
			Mathf.FloorToInt(blockPoint.Y),
			Mathf.FloorToInt(blockPoint.Z)
		);

		BlockType block = World.GetBlock(
			blockPosition.X,
			blockPosition.Y,
			blockPosition.Z
		);

		if (block == BlockType.Air || block == BlockType.Bedrock)
			return;

		ItemType drop = ItemRegistry.FromBlock(block);

		if (World.SetBlock(
			blockPosition.X,
			blockPosition.Y,
			blockPosition.Z,
			BlockType.Air))
		{
			if (drop != ItemType.None)
				Inventory.AddItem(drop, 1);

			AudioManager.Instance?.PlayBlockBreak();
		}
	}

	private bool TryOpenStation()
	{
		if (World == null || Stations == null)
			return false;

		if (!TryGetRayHit(out var hit))
			return false;

		Vector3 position = (Vector3)hit["position"];
		Vector3 normal = (Vector3)hit["normal"];

		Vector3 blockPoint = position - normal * 0.02f;

		Vector3I blockPosition = new(
			Mathf.FloorToInt(blockPoint.X),
			Mathf.FloorToInt(blockPoint.Y),
			Mathf.FloorToInt(blockPoint.Z)
		);

		BlockType block = World.GetBlock(
			blockPosition.X,
			blockPosition.Y,
			blockPosition.Z
		);

		if (block == BlockType.Furnace)
		{
			if (FurnaceUI == null)
				return false;

			FurnaceSystem furnace =
				Stations.GetFurnace(blockPosition);

			FurnaceUI.Initialize(furnace, Inventory);
			FurnaceUI.Open();

			return true;
		}

		if (block == BlockType.CraftingTable)
		{
			if (InventoryUI == null)
				return false;

			InventoryUI.SetInventoryVisible(true);

			return true;
		}

		return false;
	}

	private void PlaceSelectedBlock()
	{
		if (World == null || Inventory == null)
			return;

		ItemStack selected = Inventory.GetSelectedStack();

		if (selected.IsEmpty ||
			!ItemRegistry.IsPlaceable(selected.Item))
		{
			return;
		}

		if (!TryGetRayHit(out var hit))
			return;

		Vector3 position = (Vector3)hit["position"];
		Vector3 normal = (Vector3)hit["normal"];

		Vector3 target = position + normal * 0.51f;

		Vector3I blockPosition = new(
			Mathf.FloorToInt(target.X),
			Mathf.FloorToInt(target.Y),
			Mathf.FloorToInt(target.Z)
		);

		if (World.GetBlock(
			blockPosition.X,
			blockPosition.Y,
			blockPosition.Z) != BlockType.Air)
		{
			return;
		}

		Vector3 blockCenter = new(
			blockPosition.X + 0.5f,
			blockPosition.Y + 0.5f,
			blockPosition.Z + 0.5f
		);

		if (blockCenter.DistanceTo(GlobalPosition) < 1.1f)
			return;

		BlockType block = ItemRegistry.ToBlock(selected.Item);

		if (block == BlockType.Air)
			return;

		if (World.SetBlock(
			blockPosition.X,
			blockPosition.Y,
			blockPosition.Z,
			block))
		{
			Inventory.TryConsumeSelected(1);
			AudioManager.Instance?.PlayBlockPlace();
		}
	}

	// ---------------------------------------------------------
	// Дополнительные методы
	// ---------------------------------------------------------

	public void SetControlsEnabled(bool enabled)
	{
		_controlsEnabled = enabled;

		if (!enabled)
			Velocity = Vector3.Zero;
	}

	private void UpdateDebugLabel()
	{
	}

	public void TeleportTo(Vector3 position)
	{
		GlobalPosition = position;
		Velocity = Vector3.Zero;
	}
}
