
using Godot;
using System;

namespace MinecraftClone.InventorySystem;

public partial class Inventory : Node
{
	public const int SlotCount = 36;
	public const int HotbarSize = 9;

	private readonly ItemStack[] _slots = new ItemStack[SlotCount];

	public int SelectedHotbarSlot { get; private set; }

	public event Action? Changed;

	public Inventory()
	{
		for (int i = 0; i < SlotCount; i++)
			_slots[i] = new ItemStack();
	}

	public ItemStack GetSlot(int index)
	{
		if (index < 0 || index >= SlotCount)
			return new ItemStack();

		return _slots[index];
	}

	public ItemStack GetSelectedStack()
	{
		return _slots[SelectedHotbarSlot];
	}

	public void SelectHotbar(int index)
	{
		if (index < 0 || index >= HotbarSize)
			return;

		SelectedHotbarSlot = index;
		Changed?.Invoke();
	}

	public bool AddItem(ItemType item, int amount = 1)
	{
		if (item == ItemType.None || amount <= 0)
			return false;

		int remaining = amount;

		// Сначала заполняем уже существующие стопки.
		for (int i = 0; i < SlotCount && remaining > 0; i++)
		{
			ItemStack stack = _slots[i];

			if (stack.Item != item || stack.Count >= ItemStack.MaxStack)
				continue;

			int added = Math.Min(
				ItemStack.MaxStack - stack.Count,
				remaining
			);

			stack.Count += added;
			remaining -= added;
		}

		// Затем занимаем пустые слоты.
		for (int i = 0; i < SlotCount && remaining > 0; i++)
		{
			if (!_slots[i].IsEmpty)
				continue;

			int added = Math.Min(ItemStack.MaxStack, remaining);

			_slots[i].Item = item;
			_slots[i].Count = added;

			remaining -= added;
		}

		Changed?.Invoke();
		return remaining == 0;
	}

	public int CountItem(ItemType item)
	{
		int count = 0;

		foreach (ItemStack stack in _slots)
		{
			if (stack.Item == item)
				count += stack.Count;
		}

		return count;
	}

	public bool HasItem(ItemType item, int amount)
	{
		return CountItem(item) >= amount;
	}

	public bool RemoveItem(ItemType item, int amount = 1)
	{
		if (amount <= 0 || !HasItem(item, amount))
			return false;

		int remaining = amount;

		for (int i = SlotCount - 1; i >= 0 && remaining > 0; i--)
		{
			ItemStack stack = _slots[i];

			if (stack.Item != item)
				continue;

			int removed = Math.Min(stack.Count, remaining);

			stack.Count -= removed;
			remaining -= removed;

			if (stack.Count <= 0)
				stack.Clear();
		}

		Changed?.Invoke();
		return true;
	}

	public bool RemoveFromSlot(int index, int amount = 1)
	{
		if (index < 0 || index >= SlotCount || amount <= 0)
			return false;

		ItemStack stack = _slots[index];

		if (stack.Count < amount)
			return false;

		stack.Count -= amount;

		if (stack.Count <= 0)
			stack.Clear();

		Changed?.Invoke();
		return true;
	}

	public bool TryConsumeSelected(int amount = 1)
	{
		return RemoveFromSlot(SelectedHotbarSlot, amount);
	}

	public void AddStartingItems()
	{
		AddItem(ItemType.Dirt, 32);
		AddItem(ItemType.Wood, 12);
		AddItem(ItemType.Stone, 16);
		AddItem(ItemType.Coal, 8);
	}
}
