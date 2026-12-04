
using Godot;

namespace MinecraftClone.InventorySystem;

public partial class FurnaceUI : Control
{
	private FurnaceSystem _furnace = null!;
	private Inventory _inventory = null!;

	private Label _inputLabel = null!;
	private Label _fuelLabel = null!;
	private Label _outputLabel = null!;
	private ProgressBar _progress = null!;

	public override void _Ready()
	{
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		var panel = new PanelContainer
		{
			AnchorLeft = 0.5f,
			AnchorRight = 0.5f,
			AnchorTop = 0.5f,
			AnchorBottom = 0.5f,
			OffsetLeft = -180,
			OffsetRight = 180,
			OffsetTop = -150,
			OffsetBottom = 150
		};

		AddChild(panel);

		var column = new VBoxContainer();
		panel.AddChild(column);

		column.AddChild(new Label
		{
			Text = "Печь",
			HorizontalAlignment = HorizontalAlignment.Center
		});

		_inputLabel = AddSlot(column, "Вход");
		_fuelLabel = AddSlot(column, "Топливо");
		_outputLabel = AddSlot(column, "Выход");

		_progress = new ProgressBar
		{
			MinValue = 0,
			MaxValue = FurnaceSystem.SmeltDuration,
			CustomMinimumSize = new Vector2(280, 24)
		};

		column.AddChild(_progress);

		var inputButton = new Button
		{
			Text = "Положить предмет из выбранного слота"
		};

		inputButton.Pressed += PutInput;
		column.AddChild(inputButton);

		var fuelButton = new Button
		{
			Text = "Положить топливо из выбранного слота"
		};

		fuelButton.Pressed += PutFuel;
		column.AddChild(fuelButton);

		var outputButton = new Button
		{
			Text = "Забрать результат"
		};

		outputButton.Pressed += TakeOutput;
		column.AddChild(outputButton);

		var closeButton = new Button { Text = "Закрыть" };
		closeButton.Pressed += () => Visible = false;
		column.AddChild(closeButton);

		Visible = false;
	}

	private Label AddSlot(VBoxContainer parent, string title)
	{
		var label = new Label
		{
			Text = title,
			HorizontalAlignment = HorizontalAlignment.Center
		};

		parent.AddChild(label);
		return label;
	}

	public void Initialize(FurnaceSystem furnace, Inventory inventory)
	{
		_furnace = furnace;
		_inventory = inventory;

		_furnace.Changed += Refresh;
		Refresh();
	}

	public void Open()
	{
		Visible = true;
		Input.MouseMode = Input.MouseModeEnum.Visible;
		Refresh();
	}

	private void PutInput()
	{
		ItemStack selected = _inventory.GetSelectedStack();

		if (selected.IsEmpty)
			return;

		if (_furnace.PutInput(selected.Item, 1))
			_inventory.TryConsumeSelected(1);

		Refresh();
	}

	private void PutFuel()
	{
		ItemStack selected = _inventory.GetSelectedStack();

		if (selected.IsEmpty)
			return;

		if (_furnace.PutFuel(selected.Item, 1))
			_inventory.TryConsumeSelected(1);

		Refresh();
	}

	private void TakeOutput()
	{
		_furnace.TakeOutput(_inventory);
		Refresh();
	}

	private void Refresh()
	{
		if (_furnace == null)
			return;

		_inputLabel.Text =
			$"Вход: {Format(_furnace.Input)}";

		_fuelLabel.Text =
			$"Топливо: {Format(_furnace.Fuel)}";

		_outputLabel.Text =
			$"Выход: {Format(_furnace.Output)}";

		_progress.Value = _furnace.Progress;
	}

	private static string Format(ItemStack stack)
	{
		return stack.IsEmpty
			? "пусто"
			: $"{ItemRegistry.GetName(stack.Item)} × {stack.Count}";
	}

	public override void _ExitTree()
	{
		if (_furnace != null)
			_furnace.Changed -= Refresh;
	}
}
