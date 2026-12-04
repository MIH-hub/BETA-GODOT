using Godot;
using System;

namespace MinecraftClone;

public partial class MainMenu : Control
{
	public event Action<int> StartRequested;

	private CharacterSelector _selector;
	private Button _startButton;
	private Label _statusLabel;

	public override void _Ready()
	{
		Name = "MainMenu";
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		CreateBackground();
		CreateMenu();
	}

	private void CreateBackground()
	{
		ColorRect background = new()
		{
			Color = new Color("#182432")
		};
		background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		AddChild(background);
	}

	private void CreateMenu()
	{
		CenterContainer center = new();
		center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		AddChild(center);

		VBoxContainer layout = new()
		{
			CustomMinimumSize = new Vector2(380, 0),
			Alignment = BoxContainer.AlignmentMode.Center
		};
		layout.AddThemeConstantOverride("separation", 4);
		center.AddChild(layout);

		Label title = new()
		{
			Text = "MINECRAFT CLONE",
			HorizontalAlignment = HorizontalAlignment.Center
		};
		title.AddThemeFontSizeOverride("font_size", 26);
		layout.AddChild(title);

		Label subtitle = new()
		{
			Text = "Воксельный мир начинается здесь",
			HorizontalAlignment = HorizontalAlignment.Center
		};
		subtitle.AddThemeFontSizeOverride("font_size", 13);
		layout.AddChild(subtitle);

		_selector = new CharacterSelector
		{
			Name = "CharacterSelector",
			Alignment = BoxContainer.AlignmentMode.Center
		};
		layout.AddChild(_selector);

		_selector.CharacterSelected += OnCharacterSelected;

		_statusLabel = new Label
		{
			Text = "Выбери персонажа",
			HorizontalAlignment = HorizontalAlignment.Center
		};
		layout.AddChild(_statusLabel);

		_startButton = new Button
		{
			Text = "НАЧАТЬ ИГРУ",
			CustomMinimumSize = new Vector2(220, 40)
		};
		_startButton.Pressed += OnStartPressed;
		layout.AddChild(_startButton);

		Label controls = new()
		{
			Text = "WASD — движение | SPACE — прыжок | SHIFT — бег | F5 — камера | E — инвентарь",
			HorizontalAlignment = HorizontalAlignment.Center
		};
		controls.AddThemeFontSizeOverride("font_size", 12);
		layout.AddChild(controls);
	}

	private void OnCharacterSelected(int characterId)
	{
		string[] names =
		{
			"Виндяй 32",
			"Виктор Реактор",
			"Пухляш"
		};

		_statusLabel.Text = $"Готов к приключению: {names[characterId]}";
	}

	private void OnStartPressed()
	{
		int characterId = _selector.GetSelectedCharacter();
		StartRequested?.Invoke(characterId);
	}

	public void SetStartEnabled(bool enabled)
	{
		_startButton.Disabled = !enabled;
	}
}
