
using Godot;

using MinecraftClone.Player;
using MinecraftClone.InventorySystem;
using MinecraftClone.WorldSystem;
using MinecraftClone.Mobs;

namespace MinecraftClone;

public partial class Main : Node3D
{
	public static Main Instance { get; private set; } = null!;

	public GameManager Game { get; private set; } = null!;

	public WorldManager World { get; private set; } = null!;

	public PlayerController Player { get; private set; } = null!;

	public HUD HUD { get; private set; } = null!;

	public InventoryUI InventoryUI { get; private set; } = null!;

	public FurnaceUI FurnaceUI { get; private set; } = null!;

	public StationManager Stations { get; private set; } = null!;

	public MobSpawner MobSpawner { get; private set; } = null!;

	private MainMenu _mainMenu = null!;

	private CanvasLayer _gameUI = null!;

	private bool _gameCreated;

	// ---------------------------------------------------------
	// Инициализация
	// ---------------------------------------------------------

	public override void _EnterTree()
	{
		if (Instance != null && Instance != this)
		{
			QueueFree();
			return;
		}

		Instance = this;
	}

	public override void _Ready()
	{
		CreateGameManager();
		CreateAudioManager();
		CreateEnvironment();
		CreateMainMenu();
	}

	public override void _ExitTree()
	{
		if (Instance == this)
			Instance = null!;
	}

	// ---------------------------------------------------------
	// GameManager
	// ---------------------------------------------------------

	private void CreateGameManager()
	{
		Game = GameManager.Instance;

		if (Game == null)
		{
			Game = new GameManager
			{
				Name = "GameManager"
			};

			AddChild(Game);
		}
	}

	// ---------------------------------------------------------
	// AudioManager
	// ---------------------------------------------------------

	private void CreateAudioManager()
	{
		if (AudioManager.Instance != null)
			return;

		var audio = new AudioManager
		{
			Name = "AudioManager"
		};

		AddChild(audio);
	}

	// ---------------------------------------------------------
	// Окружение
	// ---------------------------------------------------------

	private void CreateEnvironment()
	{
		var environment = new WorldEnvironment
		{
			Name = "WorldEnvironment"
		};

		var env = new Godot.Environment
		{
			BackgroundMode = Godot.Environment.BGMode.Sky,
			AmbientLightSource = Godot.Environment.AmbientSource.Sky,
			AmbientLightEnergy = 0.8f,
			TonemapMode = Godot.Environment.ToneMapper.Filmic
		};

		var sky = new Sky
		{
			SkyMaterial = new ProceduralSkyMaterial
			{
				SkyTopColor = new Color(0.18f, 0.42f, 0.78f),
				SkyHorizonColor = new Color(0.65f, 0.8f, 0.95f),
				GroundBottomColor = new Color(0.16f, 0.16f, 0.18f),
				GroundHorizonColor = new Color(0.55f, 0.62f, 0.7f)
			}
		};

		env.Sky = sky;
		environment.Environment = env;

		AddChild(environment);

		var sunlight = new DirectionalLight3D
		{
			Name = "Sun",
			RotationDegrees = new Vector3(-50, -30, 0),
			LightEnergy = 1.2f,
			ShadowEnabled = true
		};

		AddChild(sunlight);
	}

	// ---------------------------------------------------------
	// Главное меню
	// ---------------------------------------------------------

	private void CreateMainMenu()
	{
		var layer = new CanvasLayer
		{
			Name = "MenuLayer"
		};

		AddChild(layer);

		_mainMenu = new MainMenu
		{
			Name = "MainMenu"
		};

		layer.AddChild(_mainMenu);

		_mainMenu.StartRequested += (id) => OnStartGameRequested((GameManager.CharacterId)id);
	}

	private void OnStartGameRequested(
		GameManager.CharacterId character)
	{
		if (_gameCreated)
			return;

		Game.SelectCharacter(character);
		Game.StartGame();

		_mainMenu.Visible = false;

		CreateGameWorld();
		CreatePlayer();
		CreateGameInterface();
		CreateStations();
		CreateMobSpawner();

		_gameCreated = true;

		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	// ---------------------------------------------------------
	// Мир
	// ---------------------------------------------------------

	private void CreateGameWorld()
	{
		World = new WorldManager
		{
			Name = "WorldManager"
		};

		AddChild(World);

		Game.World = World;
	}

	// ---------------------------------------------------------
	// Игрок
	// ---------------------------------------------------------

	private void CreatePlayer()
	{
		Player = new PlayerController
		{
			Name = "Player"
		};

		AddChild(Player);

		Player.World = World;

		Player.TeleportTo(new Vector3(8, 90, 8));

		World.SetFocusPosition(Player.GlobalPosition);
	}

	// ---------------------------------------------------------
	// Интерфейс
	// ---------------------------------------------------------

	private void CreateGameInterface()
	{
		_gameUI = new CanvasLayer
		{
			Name = "GameUI"
		};

		AddChild(_gameUI);

		// HUD.
		HUD = new HUD
		{
			Name = "HUD"
		};

		_gameUI.AddChild(HUD);

		// Инвентарь и хотбар.
		InventoryUI = new InventoryUI
		{
			Name = "InventoryUI"
		};

		_gameUI.AddChild(InventoryUI);
		InventoryUI.Initialize(Player.Inventory);

		// Печь.
		FurnaceUI = new FurnaceUI
		{
			Name = "FurnaceUI"
		};

		_gameUI.AddChild(FurnaceUI);
		InventoryUI.Visible = false;
FurnaceUI.Visible = false;


		// Передаём интерфейсы игроку.
		Player.SetInventoryUI(InventoryUI);
		Player.SetFurnaceUI(FurnaceUI);

		// HUD получает ссылки на игрока и менеджер игры,
		// если в его реализации предусмотрены такие методы.
		if (HUD.HasMethod("SetPlayer"))
			HUD.Call("SetPlayer", Player);
	}

	// ---------------------------------------------------------
	// Станции
	// ---------------------------------------------------------

	private void CreateStations()
	{
		Stations = new StationManager
		{
			Name = "StationManager"
		};

		AddChild(Stations);

		Player.SetStationManager(Stations);
	}

	// ---------------------------------------------------------
	// Мобы
	// ---------------------------------------------------------

	private void CreateMobSpawner()
	{
		MobSpawner = new MobSpawner
		{
			Name = "MobSpawner"
		};

		AddChild(MobSpawner);

		MobSpawner.Initialize(Player, World);
	}

	// ---------------------------------------------------------
	// Игровой цикл
	// ---------------------------------------------------------

	public override void _Process(double delta)
	{
		if (!_gameCreated)
			return;

		if (World != null && Player != null)
			World.SetFocusPosition(Player.GlobalPosition);
	}

	// ---------------------------------------------------------
	// Управление паузой
	// ---------------------------------------------------------

	public void PauseGame()
	{
		if (!_gameCreated)
			return;

		Game.SetPaused(true);

		Player.SetControlsEnabled(false);

		Input.MouseMode = Input.MouseModeEnum.Visible;
	}

	public void ResumeGame()
	{
		if (!_gameCreated)
			return;

		Game.SetPaused(false);

		Player.SetControlsEnabled(true);

		Input.MouseMode = Input.MouseModeEnum.Captured;
	}
}
