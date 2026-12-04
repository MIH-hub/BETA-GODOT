
using Godot;

namespace MinecraftClone;

public partial class GameManager : Node
{
	public static GameManager Instance { get; private set; }

	public enum CharacterId
	{
		Windyai32 = 0,
		ViktorReactor = 1,
		Puffyash = 2
	}

	public CharacterId SelectedCharacter { get; private set; }
		= CharacterId.Windyai32;

	public WorldManager World { get; set; }

	public int Health { get; private set; }
		= GameConfig.PlayerMaxHealth;

	public int Hunger { get; private set; }
		= GameConfig.PlayerMaxHunger;

	public bool IsGameStarted { get; private set; }


	public bool IsPaused { get; set; }

	public float HungerTimer { get; set; }

	[Signal]
	public delegate void HealthChangedEventHandler(int value);

	[Signal]
	public delegate void HungerChangedEventHandler(int value);

	[Signal]
	public delegate void CharacterChangedEventHandler(int characterId);

	[Signal]
	public delegate void GameStartedEventHandler();

	public override void _EnterTree()
	{
		if (Instance != null && Instance != this)
		{
			QueueFree();
			return;
		}

		Instance = this;

		ProcessMode = ProcessModeEnum.Always;
	}

	public override void _Ready()
	{
		Health = GameConfig.PlayerMaxHealth;
		Hunger = GameConfig.PlayerMaxHunger;
	}

	public void SelectCharacter(CharacterId character)
	{
		SelectedCharacter = character;

		EmitSignal(
			SignalName.CharacterChanged,
			(int)character
		);
	}

	public void StartGame()
	{
		IsGameStarted = true;

		EmitSignal(SignalName.GameStarted);
	}

	public void DamagePlayer(int amount)
	{
		if (amount <= 0 || Health <= 0)
			return;

		Health = Mathf.Max(0, Health - amount);

		EmitSignal(SignalName.HealthChanged, Health);
	}

	public void HealPlayer(int amount)
	{
		if (amount <= 0 || Health <= 0)
			return;

		Health = Mathf.Min(
			GameConfig.PlayerMaxHealth,
			Health + amount
		);

		EmitSignal(SignalName.HealthChanged, Health);
	}

	public void ChangeHunger(int amount)
	{
		Hunger = Mathf.Clamp(
			Hunger + amount,
			0,
			GameConfig.PlayerMaxHunger
		);

		EmitSignal(SignalName.HungerChanged, Hunger);
	}

	public override void _Process(double delta)
	{
		if (!IsGameStarted || IsPaused)

			return;

		HungerTimer += (float)delta;

		if (HungerTimer >= 30.0f)
		{
			HungerTimer = 0.0f;

			if (Hunger > 0)
			{
				ChangeHunger(-1);
			}
			else
			{
				DamagePlayer(1);
			}
		}

		if (Hunger >= 18 && Health < GameConfig.PlayerMaxHealth)
		{
			HealPlayer(1);
			ChangeHunger(-1);
		}
	}

	public override void _ExitTree()
	{
		if (Instance == this)
			Instance = null;
	}
	public void SetPaused(bool paused)
{
	IsPaused = paused;
}

}
