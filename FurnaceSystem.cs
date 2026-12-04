
using Godot;
using System;
using System.Collections.Generic;

namespace MinecraftClone.InventorySystem;

public partial class FurnaceSystem : Node
{
	public ItemStack Input { get; } = new();
	public ItemStack Fuel { get; } = new();
	public ItemStack Output { get; } = new();

	public float Progress { get; private set; }
	public float FuelRemaining { get; private set; }

	public const float SmeltDuration = 8f;

	public event Action? Changed;

	private static readonly Dictionary<ItemType, ItemType> Recipes = new()
	{
		[ItemType.IronOre] = ItemType.IronIngot,
		[ItemType.RawPork] = ItemType.CookedPork,
		[ItemType.RawBeef] = ItemType.CookedBeef,
		[ItemType.RawMutton] = ItemType.CookedMutton
	};

	public override void _Process(double delta)
	{
		float dt = (float)delta;

		if (FuelRemaining > 0)
			FuelRemaining = Mathf.Max(0, FuelRemaining - dt);

		bool canSmelt = CanSmelt();

		if (canSmelt && FuelRemaining <= 0)
			ConsumeFuel();

		if (canSmelt && FuelRemaining > 0)
		{
			Progress += dt;

			if (Progress >= SmeltDuration)
			{
				Progress = 0;
				CompleteSmelting();
			}
		}
		else
		{
			Progress = Mathf.Max(0, Progress - dt * 0.5f);
		}

		Changed?.Invoke();
	}

	private bool CanSmelt()
	{
		if (Input.IsEmpty)
			return false;

		if (!Recipes.TryGetValue(Input.Item, out ItemType result))
			return false;

		return Output.IsEmpty ||
			   (Output.Item == result &&
				Output.Count < ItemStack.MaxStack);
	}

	private void ConsumeFuel()
	{
		if (Fuel.IsEmpty)
			return;

		float burnTime = Fuel.Item switch
		{
			ItemType.Coal => 80f,
			ItemType.Wood => 15f,
			ItemType.Planks => 15f,
			ItemType.Stick => 5f,
			_ => 0f
		};

		if (burnTime <= 0)
			return;

		Fuel.Count--;

		if (Fuel.Count <= 0)
			Fuel.Clear();

		FuelRemaining = burnTime;
	}

	private void CompleteSmelting()
	{
		if (!CanSmelt())
			return;

		ItemType result = Recipes[Input.Item];

		Input.Count--;

		if (Input.Count <= 0)
			Input.Clear();

		if (Output.IsEmpty)
			Output.Item = result;

		Output.Count++;

		Changed?.Invoke();
	}

	public bool PutInput(ItemType item, int amount = 1)
	{
		return PutIntoSlot(Input, item, amount);
	}

	public bool PutFuel(ItemType item, int amount = 1)
	{
		if (item is not (
			ItemType.Coal or
			ItemType.Wood or
			ItemType.Planks or
			ItemType.Stick))
		{
			return false;
		}

		return PutIntoSlot(Fuel, item, amount);
	}

	private bool PutIntoSlot(ItemStack slot, ItemType item, int amount)
	{
		if (amount <= 0 || item == ItemType.None)
			return false;

		if (!slot.IsEmpty && slot.Item != item)
			return false;

		if (slot.Count + amount > ItemStack.MaxStack)
			return false;

		if (slot.IsEmpty)
			slot.Item = item;

		slot.Count += amount;

		Changed?.Invoke();
		return true;
	}

	public bool TakeOutput(Inventory inventory)
	{
		if (Output.IsEmpty)
			return false;

		int amount = Output.Count;

		// Не забираем предметы, если они не помещаются.
		int free = 0;

		for (int i = 0; i < Inventory.SlotCount; i++)
		{
			ItemStack stack = inventory.GetSlot(i);

			if (stack.IsEmpty)
				free += ItemStack.MaxStack;
			else if (stack.Item == Output.Item)
				free += ItemStack.MaxStack - stack.Count;
		}

		if (free < amount)
			return false;

		inventory.AddItem(Output.Item, amount);
		Output.Clear();

		Changed?.Invoke();
		return true;
	}
}
