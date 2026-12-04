using Godot;
using MinecraftClone.InventorySystem;

namespace MinecraftClone.Mobs;

/// <summary>
/// Пассивный моб (свинья / корова / овца): блуждание, гравитация,
/// получение урона, смерть с дропом предметов.
/// </summary>
public partial class PassiveMob : CharacterBody3D
{
	#region Константы

	private const float MoveSpeed = 1.7f;
	private const float Gravity = 20f;

	#endregion

	#region Свойства

	public string MobType { get; private set; } = "pig";
	public int Health { get; private set; } = 10;

	#endregion

	#region Поля

	private Node3D _model = null!;
	private MeshInstance3D _head = null!;
	private AudioStreamPlayer3D _audio = null!;

	private Vector3 _targetDirection;
	private float _wanderTimer;
	private float _ambientTimer;
	private float _knockbackTimer;

	// Защита от повторного вызова Die() и двойного дропа лута.
	private bool _isDead;

	private readonly RandomNumberGenerator _random = new();

	#endregion

	#region Методы жизненного цикла

	public override void _Ready()
	{
		_random.Randomize();

		AddToGroup("passive_mobs");

		var collider = new CollisionShape3D
		{
			Shape = new CapsuleShape3D
			{
				Radius = 0.42f,
				Height = 1.25f
			},
			Position = new Vector3(0, 0.62f, 0)
		};

		AddChild(collider);

		BuildModel();

		_audio = new AudioStreamPlayer3D
		{
			UnitSize = 8,
			MaxDistance = 25
		};

		AddChild(_audio);

		ChooseDirection();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isDead)
			return;

		float dt = (float)delta;

		if (!IsOnFloor())
			Velocity += Vector3.Down * Gravity * dt;
		else if (Velocity.Y < 0)
			Velocity = new Vector3(Velocity.X, 0, Velocity.Z);

		if (_knockbackTimer > 0)
		{
			_knockbackTimer -= dt;
		}
		else
		{
			_wanderTimer -= dt;

			if (_wanderTimer <= 0)
				ChooseDirection();

			Vector3 horizontal = _targetDirection * MoveSpeed;

			Velocity = new Vector3(
				horizontal.X,
				Velocity.Y,
				horizontal.Z
			);

			if (_targetDirection.LengthSquared() > 0.01f)
			{
				float angle = Mathf.Atan2(
					_targetDirection.X,
					_targetDirection.Z
				);

				if (_model != null && IsInstanceValid(_model))
					_model.Rotation = new Vector3(0, angle, 0);
			}

			// Простая реакция на препятствие.
			if (IsOnFloor() && IsCollidingWithObstacle())
				Velocity = new Vector3(Velocity.X, 5f, Velocity.Z);
		}

		MoveAndSlide();

		_ambientTimer -= dt;

		if (_ambientTimer <= 0)
		{
			_ambientTimer = _random.RandfRange(8f, 18f);
			PlaySound("ambient");
		}
	}

	#endregion

	#region Пользовательские методы

	/// <summary>
	/// Должен вызываться ДО AddChild(mob), чтобы BuildModel() в _Ready()
	/// построил меш с правильным цветом (иначе все мобы были белые).
	/// </summary>
	public void Initialize(string mobType)
	{
		MobType = mobType;
	}

	public void TakeDamage(int damage, Vector3 attackerPosition)
	{
		if (_isDead || Health <= 0)
			return;

		Health -= damage;

		Vector3 knockback = GlobalPosition - attackerPosition;
		knockback.Y = 0;

		if (knockback.LengthSquared() > 0.001f)
			knockback = knockback.Normalized();

		Velocity = knockback * 5f + Vector3.Up * 2f;
		_knockbackTimer = 0.3f;

		PlaySound("hurt");

		if (Health <= 0)
			Die();
	}

	private void Die()
	{
		// Защита от двойной смерти и повторного дропа.
		if (_isDead)
			return;

		_isDead = true;

		// Моб больше не должен взаимодействовать с миром.
		SetCollisionLayerValue(1, false);
		SetCollisionMaskValue(1, false);
		SetPhysicsProcess(false);

		DropLoot();

		QueueFree();
	}

	private void DropLoot()
	{
		ItemType drop = MobType switch
		{
			"pig" => ItemType.RawPork,
			"cow" => ItemType.RawBeef,
			"sheep" => ItemType.RawMutton,
			_ => ItemType.None
		};

		Node? parent = GetParent();

		if (drop == ItemType.None || parent == null)
			return;

		var dropped = new DroppedItem();

		// Инициализация до добавления в дерево: цвет материала
		// создаётся в _Ready() и должен получить корректный предмет.
		dropped.Initialize(drop, 1);

		parent.AddChild(dropped);
		dropped.GlobalPosition = GlobalPosition + Vector3.Up * 0.5f;
	}

	private void BuildModel()
	{
		_model = new Node3D();
		AddChild(_model);

		Color bodyColor = MobType switch
		{
			"pig" => new Color(0.9f, 0.55f, 0.62f),
			"cow" => new Color(0.75f, 0.68f, 0.55f),
			"sheep" => new Color(0.88f, 0.87f, 0.82f),
			_ => Colors.White
		};

		AddCube(
			new Vector3(0, 0.7f, 0),
			new Vector3(0.9f, 0.7f, 1.2f),
			bodyColor
		);

		_head = AddCube(
			new Vector3(0, 1.15f, -0.65f),
			new Vector3(0.65f, 0.65f, 0.65f),
			bodyColor
		);

		AddCube(
			new Vector3(-0.25f, 0.28f, -0.35f),
			new Vector3(0.2f, 0.55f, 0.2f),
			bodyColor
		);

		AddCube(
			new Vector3(0.25f, 0.28f, -0.35f),
			new Vector3(0.2f, 0.55f, 0.2f),
			bodyColor
		);

		AddCube(
			new Vector3(-0.25f, 0.28f, 0.35f),
			new Vector3(0.2f, 0.55f, 0.2f),
			bodyColor
		);

		AddCube(
			new Vector3(0.25f, 0.28f, 0.35f),
			new Vector3(0.2f, 0.55f, 0.2f),
			bodyColor
		);

		if (MobType == "cow")
		{
			AddCube(
				new Vector3(-0.36f, 1.4f, -0.65f),
				new Vector3(0.12f, 0.28f, 0.12f),
				Colors.White
			);

			AddCube(
				new Vector3(0.36f, 1.4f, -0.65f),
				new Vector3(0.12f, 0.28f, 0.12f),
				Colors.White
			);
		}

		if (MobType == "sheep")
		{
			for (int i = 0; i < 5; i++)
			{
				float x = (i - 2) * 0.18f;

				AddCube(
					new Vector3(x, 1.05f, 0),
					new Vector3(0.3f, 0.3f, 0.3f),
					new Color(0.95f, 0.94f, 0.9f)
				);
			}
		}
	}

	private MeshInstance3D AddCube(Vector3 position, Vector3 size, Color color)
	{
		var mesh = new MeshInstance3D
		{
			Position = position,
			Mesh = new BoxMesh { Size = size },
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = color
			}
		};

		_model.AddChild(mesh);
		return mesh;
	}

	private bool IsCollidingWithObstacle()
	{
		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			KinematicCollision3D? collision = GetSlideCollision(i);

			if (collision != null && Mathf.Abs(collision.GetNormal().Y) < 0.5f)
				return true;
		}

		return false;
	}

	private void ChooseDirection()
	{
		_wanderTimer = _random.RandfRange(2f, 5f);

		float angle = _random.RandfRange(0, Mathf.Tau);

		_targetDirection = new Vector3(
			Mathf.Cos(angle),
			0,
			Mathf.Sin(angle)
		);

		if (_random.Randf() < 0.25f)
			_targetDirection = Vector3.Zero;
	}

	private void PlaySound(string action)
	{
		AudioManager? audio = AudioManager.Instance;

		if (audio != null && _audio != null && IsInstanceValid(_audio))
		{
			audio.PlayMobSound(_audio, MobType, action);
			return;
		}

		// Запасной путь: если AudioManager ещё не создан,
		// грузим звук напрямую (без кэша).
		if (_audio == null || !IsInstanceValid(_audio))
			return;

		string basePath = $"res://audio/mobs/0/{MobType}_{action}";

		string[] extensions = { ".ogg", ".wav" };

		foreach (string extension in extensions)
		{
			string path = basePath + extension;

			if (!ResourceLoader.Exists(path))
				continue;

			AudioStream? stream = GD.Load<AudioStream>(path);

			if (stream == null)
				continue;

			_audio.Stream = stream;
			_audio.Play();
			return;
		}
	}

	#endregion
}
