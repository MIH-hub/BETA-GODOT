
using Godot;
using System;

namespace MinecraftClone.InventorySystem;

public partial class InventoryUI : Control
{
	private Inventory _inventory = null!;

	private readonly Button[] _hotbarButtons = new Button[9];
	private readonly Button[] _inventoryButtons = new Button[36];
	private readonly Button[] _craftButtons = new Button[4];

	private readonly ItemStack[] _craftGrid =
	{
		new(), new(), new(), new()
	};

	private VBoxContainer _window = null!;
	private Label _resultLabel = null!;
	private Button _craftResultButton = null!;

	private bool _visible;
	private bool _isUpdating;

	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		BuildHotbar();
		BuildInventoryWindow();

		Visible = true;
		_window.Visible = false;
		Refresh();
	}

	public void Initialize(Inventory inventory)
	{
		_inventory = inventory;
		_inventory.Changed += Refresh;
		Refresh();
	}

	private void BuildHotbar()
	{
		var panel = new PanelContainer
		{
			AnchorLeft = 0.5f,
			AnchorRight = 0.5f,
			AnchorTop = 1,
			AnchorBottom = 1,
			OffsetLeft = -270,
			OffsetRight = 270,
			OffsetTop = -70,
			OffsetBottom = -12
		};

		AddChild(panel);

		var row = new HBoxContainer
		{
			Alignment = BoxContainer.AlignmentMode.Center,
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
		};

		panel.AddChild(row);

		for (int i = 0; i < 9; i++)
		{
			int index = i;

			Button button = CreateSlotButton();

			button.CustomMinimumSize = new Vector2(54, 48);
			button.Pressed += () =>
			{
				_inventory.SelectHotbar(index);
				Refresh();
			};

			_hotbarButtons[i] = button;
			row.AddChild(button);
		}
	}

	private void BuildInventoryWindow()
	{
		_window = new VBoxContainer
		{
			AnchorLeft = 0.5f,
			AnchorRight = 0.5f,
			AnchorTop = 0.5f,
			AnchorBottom = 0.5f,
			OffsetLeft = -230,
			OffsetRight = 230,
			OffsetTop = -240,
			OffsetBottom = 240
		};

		AddChild(_window);

		var title = new Label
		{
			Text = "Инвентарь",
			HorizontalAlignment = HorizontalAlignment.Center
		};

		_window.AddChild(title);

		var grid = new GridContainer
		{
			Columns = 9,
			SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter
		};

		_window.AddChild(grid);

		for (int i = 0; i < 36; i++)
		{
			int index = i;

			Button button = CreateSlotButton();
			button.CustomMinimumSize = new Vector2(42, 42);

			button.Pressed += () => SelectInventorySlot(index);

			_inventoryButtons[i] = button;
			grid.AddChild(button);
		}

		_window.AddChild(new HSeparator());

		_window.AddChild(new Label
		{
			Text = "Крафт 2×2",
			HorizontalAlignment = HorizontalAlignment.Center
		});

		var craftGrid = new GridContainer
		{
			Columns = 2,
			SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter
		};

		_window.AddChild(craftGrid);

		for (int i = 0; i < 4; i++)
		{
			int index = i;

			Button button = CreateSlotButton();
			button.CustomMinimumSize = new Vector2(54, 54);

			button.Pressed += () => PutSelectedItemIntoCraft(index);

			_craftButtons[i] = button;
			craftGrid.AddChild(button);
		}

		_craftResultButton = new Button
		{
			Text = "Результат",
			CustomMinimumSize = new Vector2(150, 42)
		};

		_craftResultButton.Pressed += Craft;

		_window.AddChild(_craftResultButton);

		_resultLabel = new Label
		{
			HorizontalAlignment = HorizontalAlignment.Center
		};

		_window.AddChild(_resultLabel);

		var close = new Button { Text = "Закрыть" };
		close.Pressed += () => SetInventoryVisible(false);
		_window.AddChild(close);
	}

	private Button CreateSlotButton()
	{
		return new Button
		{
			FocusMode = FocusModeEnum.None,
			CustomMinimumSize = new Vector2(48, 48)
		};
	}

	private void SelectInventorySlot(int index)
	{
		if (_inventory == null)
			return;

		// Для простоты клик по слоту выбирает его,
		// если он находится в хотбаре.
		if (index < Inventory.HotbarSize)
			_inventory.SelectHotbar(index);

		Refresh();
	}

	private void PutSelectedItemIntoCraft(int index)
	{
		if (_inventory == null)
			return;

		ItemStack selected = _inventory.GetSelectedStack();

		if (selected.IsEmpty)
			return;

		ItemStack target = _craftGrid[index];

		if (!target.IsEmpty && target.Item != selected.Item)
			return;

		if (!target.IsEmpty && target.Count >= ItemStack.MaxStack)
			return;

		if (!_inventory.TryConsumeSelected(1))
			return;

		if (target.IsEmpty)
			target.Item = selected.Item;

		target.Count++;

		Refresh();
	}

	private void Craft()
	{
		if (_inventory == null)
			return;

		CraftingRecipe? recipe = CraftingSystem.FindRecipe(
			_craftGrid,
			2,
			2
		);

		if (recipe == null)
		{
			_resultLabel.Text = "Нет подходящего рецепта";
			return;
		}

		// Проверяем возможность принять результат до расхода.
		if (!CanAdd(recipe.Result, recipe.ResultCount))
		{
			_resultLabel.Text = "Недостаточно места";
			return;
		}

		foreach (ItemStack stack in _craftGrid)
		{
			if (stack.IsEmpty)
				continue;

			stack.Count--;

			if (stack.Count <= 0)
				stack.Clear();
		}

		_inventory.AddItem(recipe.Result, recipe.ResultCount);

		_resultLabel.Text =
			$"Создано: {ItemRegistry.GetName(recipe.Result)}";

		Refresh();
	}

	private bool CanAdd(ItemType item, int count)
	{
		int available = 0;

		for (int i = 0; i < Inventory.SlotCount; i++)
		{
			ItemStack stack = _inventory.GetSlot(i);

			if (stack.IsEmpty)
				available += ItemStack.MaxStack;
			else if (stack.Item == item)
				available += ItemStack.MaxStack - stack.Count;
		}

		return available >= count;
	}

	public void SetInventoryVisible(bool visible)
	{
		_visible = visible;
		_window.Visible = visible;

		Input.MouseMode = visible
			? Input.MouseModeEnum.Visible
			: Input.MouseModeEnum.Captured;

		Refresh();
	}

	public bool IsInventoryVisible => _visible;

	public override void _ExitTree()
	{
		if (_inventory != null)
			_inventory.Changed -= Refresh;
	}

	private void Refresh()
	{
		if (_inventory == null || !IsInstanceValid(_inventory))
			return;

		if (_isUpdating)
			return;

		_isUpdating = true;

		for (int i = 0; i < 9; i++)
		{
			ItemStack stack = _inventory.GetSlot(i);

			_hotbarButtons[i].Text = FormatStack(stack);
			_hotbarButtons[i].Modulate =
				i == _inventory.SelectedHotbarSlot
					? new Color(1f, 0.9f, 0.5f)
					: Colors.White;
		}

		for (int i = 0; i < 36; i++)
		{
			_inventoryButtons[i].Text =
				FormatStack(_inventory.GetSlot(i));
		}

		for (int i = 0; i < 4; i++)
		{
			_craftButtons[i].Text = FormatStack(_craftGrid[i]);
		}

		_isUpdating = false;
	}

	private static string FormatStack(ItemStack stack)
	{
		if (stack.IsEmpty)
			return "";

		return $"{ItemRegistry.GetName(stack.Item)}\n{stack.Count}";
	}
}
