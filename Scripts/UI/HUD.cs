
using Godot;
using MinecraftClone.Player;


namespace MinecraftClone;

public partial class HUD : Control
{
	private ProgressBar _healthBar;

	private ProgressBar _hungerBar;

	private Label _healthLabel;

	private Label _hungerLabel;

	private Label _coordinatesLabel;

	private Label _cameraLabel;

	private Label _crosshair;

	private PlayerController _player;

	public override void _Ready()
	{
		Name = "HUD";

		SetAnchorsAndOffsetsPreset(
			LayoutPreset.FullRect
		);

		CreateStatusPanel();

		CreateCrosshair();

		CreateInformationPanel();

		ConnectSignals();

		UpdateValues();
	}

	public void SetPlayer(PlayerController player)
	{
		_player = player;
	}

	private void CreateStatusPanel()
	{
		VBoxContainer panel = new()
		{
			Name = "StatusPanel",
			Position = new Vector2(20, 20),
			CustomMinimumSize = new Vector2(260, 100)
		};

		AddChild(panel);

		_healthLabel = new Label
		{
			Text = "Здоровье: 20 / 20"
		};

		panel.AddChild(_healthLabel);

		_healthBar = new ProgressBar
		{
			MinValue = 0,
			MaxValue = GameConfig.PlayerMaxHealth,
			Value = GameConfig.PlayerMaxHealth,
			ShowPercentage = false,
			CustomMinimumSize = new Vector2(240, 18)
		};

		panel.AddChild(_healthBar);

		_hungerLabel = new Label
		{
			Text = "Голод: 20 / 20"
		};

		panel.AddChild(_hungerLabel);

		_hungerBar = new ProgressBar
		{
			MinValue = 0,
			MaxValue = GameConfig.PlayerMaxHunger,
			Value = GameConfig.PlayerMaxHunger,
			ShowPercentage = false,
			CustomMinimumSize = new Vector2(240, 18)
		};

		panel.AddChild(_hungerBar);
	}

	private void CreateCrosshair()
	{
		_crosshair = new Label
		{
			Text = "+",
			HorizontalAlignment =
				HorizontalAlignment.Center,

			VerticalAlignment =
				VerticalAlignment.Center
		};

		_crosshair.AddThemeFontSizeOverride(
			"font_size",
			28
		);

		_crosshair.SetAnchorsPreset(
			LayoutPreset.Center
		);

		_crosshair.Position = new Vector2(-12, -18);

		_crosshair.Size = new Vector2(24, 36);

		AddChild(_crosshair);
	}

	private void CreateInformationPanel()
	{
		VBoxContainer panel = new()
		{
			Name = "InformationPanel"
		};

		panel.SetAnchorsPreset(
			LayoutPreset.TopRight
		);

		panel.Position = new Vector2(-240, 20);

		panel.Size = new Vector2(220, 90);

		AddChild(panel);

		_coordinatesLabel = new Label
		{
			Text = "X: 0 Y: 0 Z: 0"
		};

		panel.AddChild(_coordinatesLabel);

		_cameraLabel = new Label
		{
			Text = "Камера: First Person"
		};

		panel.AddChild(_cameraLabel);
	}

	private void ConnectSignals()
	{
		if (GameManager.Instance == null)
			return;

		GameManager.Instance.HealthChanged +=
			OnHealthChanged;

		GameManager.Instance.HungerChanged +=
			OnHungerChanged;
	}

	private void OnHealthChanged(int value)
	{
		_healthBar.Value = value;

		_healthLabel.Text =
			$"Здоровье: {value} / " +
			$"{GameConfig.PlayerMaxHealth}";
	}

	private void OnHungerChanged(int value)
	{
		_hungerBar.Value = value;

		_hungerLabel.Text =
			$"Голод: {value} / " +
			$"{GameConfig.PlayerMaxHunger}";
	}

	private void UpdateValues()
	{
		if (GameManager.Instance == null)
			return;

		OnHealthChanged(GameManager.Instance.Health);

		OnHungerChanged(GameManager.Instance.Hunger);
	}

	public override void _Process(double delta)
	{
		if (_player == null)
			return;

		Vector3 position = _player.GlobalPosition;

		_coordinatesLabel.Text =
			$"X: {Mathf.FloorToInt(position.X)} " +
			$"Y: {Mathf.FloorToInt(position.Y)} " +
			$"Z: {Mathf.FloorToInt(position.Z)}";

		_cameraLabel.Text = _player._thirdPerson
			? "Камера: Third Person"
			: "Камера: First Person";
	}

	public override void _ExitTree()
	{
		if (GameManager.Instance != null)
		{
			GameManager.Instance.HealthChanged -=
				OnHealthChanged;

			GameManager.Instance.HungerChanged -=
				OnHungerChanged;
		}
	}
}
