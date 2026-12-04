using Godot;
using MinecraftClone.WorldSystem;

namespace MinecraftClone.Mobs;

/// <summary>
/// Спавнер пассивных мобов вокруг игрока. Периодически проверяет
/// количество живых мобов в группе и создаёт новых на поверхности мира.
/// </summary>
public partial class MobSpawner : Node3D
{
	#region Экспортируемые свойства

	[Export] public int MaxMobs { get; set; } = 12;
	[Export] public float SpawnRadius { get; set; } = 24f;
	[Export] public float SpawnInterval { get; set; } = 5f;

	#endregion

	#region Поля

	private Node3D? _player;
	private WorldManager? _world;

	private readonly RandomNumberGenerator _random = new();

	private float _spawnTimer;

	// Переиспользуемый буфер для GetNodesInGroup — избегает
	// аллокации нового массива Variant[] при каждой проверке.
	private Godot.Collections.Array<Node> _mobBuffer = new();

	#endregion

	#region Методы жизненного цикла

	public override void _Ready()
	{
		_random.Randomize();
		_spawnTimer = 3f;
	}

	public override void _Process(double delta)
	{
		if (_player == null || !GodotObject.IsInstanceValid(_player) || _world == null)
			return;

		_spawnTimer -= (float)delta;

		if (_spawnTimer > 0)
			return;

		_spawnTimer = SpawnInterval;

		// Подсчёт мобов без лишнего выделения памяти.
		int mobCount = 0;
		_mobBuffer.Clear();
		GetTree().GetNodesInGroup("passive_mobs", _mobBuffer);

		foreach (Node? node in _mobBuffer)
		{
			if (node != null && GodotObject.IsInstanceValid(node))
				mobCount++;
		}

		if (mobCount >= MaxMobs)
			return;

		SpawnMob();
	}

	#endregion

	#region Пользовательские методы

	public void Initialize(Node3D player, WorldManager world)
	{
		_player = player;
		_world = world;
	}

	private void SpawnMob()
	{
		if (_player == null || _world == null)
			return;

		for (int attempt = 0; attempt < 12; attempt++)
		{
			float angle = _random.RandfRange(0, Mathf.Tau);
			float distance = _random.RandfRange(10f, SpawnRadius);

			int x = Mathf.RoundToInt(
				_player.GlobalPosition.X + Mathf.Cos(angle) * distance
			);

			int z = Mathf.RoundToInt(
				_player.GlobalPosition.Z + Mathf.Sin(angle) * distance
			);

			int y = FindSurface(x, z);

			if (y < 1)
				continue;

			var mob = new PassiveMob();

			string type = MobTypes[_random.RandiRange(0, MobTypes.Length - 1)];

			// ВАЖНО: Initialize вызывается ДО AddChild, иначе _Ready()
			// построит модель до установки MobType (белые мобы).
			mob.Initialize(type);

			AddChild(mob);
			mob.GlobalPosition = new Vector3(x + 0.5f, y + 1.2f, z + 0.5f);

			return;
		}
	}

	private int FindSurface(int x, int z)
	{
		if (_world == null)
			return -1;

		for (int y = GameConfig.WorldHeight - 2; y >= 1; y--)
		{
			BlockType block = _world.GetBlock(x, y, z);

			if (block != BlockType.Air)
				return y;
		}

		return -1;
	}

	// Статический массив типов — без аллокации каждый спавн.
	private static readonly string[] MobTypes = { "pig", "cow", "sheep" };

	#endregion
}
