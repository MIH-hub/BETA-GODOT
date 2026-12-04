using System;
using Godot;

namespace MinecraftClone.InventorySystem;

/// <summary>
/// Инвентарь игрока: 36 слотов, из них первые 9 — хотбар.
/// </summary>
public partial class Inventory : Node
{
	#region Константы

	public const int SlotCount = 36;
	public const int HotbarSize = 9;

	/// <summary>
	/// Общий «пустой» экземпляр для выхода за границы массива.
	/// Позволяет избежать лишних аллокаций в горячих путях (UI, дроп).
	/// </summary>
	private static readonly ItemStack EmptyStack = new();

	#endregion

	#region Поля

	private readonly ItemStack[] _slots = new ItemStack[SlotCount];

	#endregion

	#region Свойства

	public int SelectedHotbarSlot { get; private set; }

	#endregion

	#region Сигналы / События

	public event Action? Changed;

	#endregion

	#region Методы жизненного цикла

	public Inventory()
	{
		for (int i = 0; i < SlotCount; i++)
			_slots[i] = new ItemStack();
	}

	#endregion

	#region Пользовательские методы

	public ItemStack GetSlot(int index)
	{
		if (index < 0 || index >= SlotCount)
			return EmptyStack;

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

	/// <summary>
	/// Быстрая проверка, есть ли место для добавления amount штук item.
	/// Не изменяет состояние инвентаря и не выделяет память.
	/// </summary>
	public bool CanAdd(ItemType item, int amount)
	{
		if (item == ItemType.None || amount <= 0)
			return false;

		int availableSpace = 0;

		for (int i = 0; i < SlotCount; i++)
		{
			ItemStack stack = _slots[i];

			if (stack.IsEmpty)
				availableSpace += ItemStack.MaxStack;
			else if (stack.Item == item)
				availableSpace += ItemStack.MaxStack - stack.Count;

			if (availableSpace >= amount)
				return true;
		}

		return false;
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

		// Сигналим только если что-то реально изменилось.
		if (remaining != amount)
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

	#endregion
}
