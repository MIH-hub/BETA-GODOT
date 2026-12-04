
using Godot;
using System;

namespace MinecraftClone;

public partial class CharacterSelector : VBoxContainer
{
	public event Action<int> CharacterSelected;

	private SubViewport _previewViewport;

	private PlayerModel _previewModel;

	private Label _selectedLabel;

	private int _selectedCharacter;

	private readonly string[] _names =
	{
		"Виндяй 32",
		"Виктор Реактор",
        "Пухляш"
	};

	public override void _Ready()
	{
		AddThemeConstantOverride("separation", 12);

		CreatePreview();

		CreateSelectionButtons();

		SelectCharacter(0);
	}

	private void CreatePreview()
	{
		Label previewTitle = new()
		{
			Text = "ПРЕДПРОСМОТР ПЕРСОНАЖА",
			HorizontalAlignment =
				HorizontalAlignment.Center
		};

		AddChild(previewTitle);

		SubViewportContainer container = new()
		{
			CustomMinimumSize = new Vector2(280, 260),
			Stretch = true
		};

		AddChild(container);

		_previewViewport = new SubViewport
		{
			Size = new Vector2I(560, 520),
			RenderTargetUpdateMode =
				SubViewport.UpdateMode.Always,
			OwnWorld3D = true
		};

		container.AddChild(_previewViewport);

		Node3D previewRoot = new()
		{
			Name = "PreviewRoot"
		};

		_previewViewport.AddChild(previewRoot);

		_previewModel = new PlayerModel
		{
			Name = "PreviewPlayer",
			Position = Vector3.Zero
		};

		previewRoot.AddChild(_previewModel);

		Camera3D camera = new()
		{
			Position = new Vector3(0, 1.0f, 3.2f),
			Fov = 45.0f,
			Current = true
		};

		camera.LookAt(
			new Vector3(0, 1.0f, 0),
			Vector3.Up
		);

		previewRoot.AddChild(camera);

		DirectionalLight3D light = new()
		{
			RotationDegrees = new Vector3(-35, -25, 0),
			LightEnergy = 1.4f,
			ShadowEnabled = false
		};

		previewRoot.AddChild(light);

		WorldEnvironment environment = new();

		environment.Environment = new Godot.Environment
		{
			BackgroundMode =
				Godot.Environment.BGMode.Color,

			BackgroundColor =
				new Color("#263448"),

			AmbientLightSource =
				Godot.Environment.AmbientSource.Color,

			AmbientLightColor = Colors.White,

			AmbientLightEnergy = 0.9f
		};

		previewRoot.AddChild(environment);
	}

	private void CreateSelectionButtons()
	{
		Label chooseLabel = new()
		{
			Text = "ВЫБЕРИ ПЕРСОНАЖА",
			HorizontalAlignment =
				HorizontalAlignment.Center
		};

		AddChild(chooseLabel);

		for (int i = 0; i < _names.Length; i++)
		{
			int id = i;

			Button button = new()
			{
				Text = _names[i],
				CustomMinimumSize = new Vector2(220, 42)
			};

			button.Pressed += () =>
			{
				SelectCharacter(id);
			};

			AddChild(button);
		}

		_selectedLabel = new Label
		{
			Text = "",
			HorizontalAlignment =
				HorizontalAlignment.Center
		};

		AddChild(_selectedLabel);
	}

	public void SelectCharacter(int id)
	{
		if (id < 0 || id >= _names.Length)
			return;

		_selectedCharacter = id;

		if (_previewModel != null)
		{
			_previewModel.SetCharacter(id);
		}

		if (_selectedLabel != null)
		{
			_selectedLabel.Text =
				$"Выбран: {_names[id]}";
		}

		GameManager.Instance?.SelectCharacter(
			(GameManager.CharacterId)id
		);

		CharacterSelected?.Invoke(id);
	}

	public int GetSelectedCharacter()
	{
		return _selectedCharacter;
	}
}
