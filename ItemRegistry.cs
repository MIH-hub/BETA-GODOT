
using Godot;
using System.Collections.Generic;

namespace MinecraftClone.InventorySystem;

public static class ItemRegistry
{
	private static readonly Dictionary<ItemType, Color> Colors = new()
	{
		[ItemType.Dirt] = new Color(0.45f, 0.27f, 0.14f),
		[ItemType.Grass] = new Color(0.25f, 0.65f, 0.2f),
		[ItemType.Stone] = new Color(0.48f, 0.49f, 0.52f),
		[ItemType.Wood] = new Color(0.48f, 0.29f, 0.12f),
		[ItemType.Planks] = new Color(0.7f, 0.49f, 0.25f),
		[ItemType.Stick] = new Color(0.7f, 0.53f, 0.3f),
		[ItemType.CraftingTable] = new Color(0.65f, 0.39f, 0.15f),
		[ItemType.Furnace] = new Color(0.35f, 0.35f, 0.37f),
		[ItemType.Coal] = new Color(0.12f, 0.12f, 0.13f),
		[ItemType.IronOre] = new Color(0.65f, 0.45f, 0.36f),
		[ItemType.IronIngot] = new Color(0.8f, 0.8f, 0.82f),

		[ItemType.RawPork] = new Color(0.9f, 0.45f, 0.5f),
		[ItemType.CookedPork] = new Color(0.55f, 0.25f, 0.18f),
		[ItemType.RawBeef] = new Color(0.7f, 0.2f, 0.2f),
		[ItemType.CookedBeef] = new Color(0.4f, 0.16f, 0.12f),
		[ItemType.RawMutton] = new Color(0.8f, 0.35f, 0.35f),
		[ItemType.CookedMutton] = new Color(0.48f, 0.2f, 0.16f),

		[ItemType.WoodenPickaxe] = new Color(0.55f, 0.35f, 0.18f),
		[ItemType.StonePickaxe] = new Color(0.55f, 0.56f, 0.58f),
		[ItemType.IronPickaxe] = new Color(0.8f, 0.8f, 0.84f),
		[ItemType.WoodenSword] = new Color(0.6f, 0.4f, 0.2f),
		[ItemType.StoneSword] = new Color(0.55f, 0.56f, 0.58f),
		[ItemType.IronSword] = new Color(0.82f, 0.82f, 0.86f)
	};

	public static string GetName(ItemType item)
	{
		return item switch
		{
			ItemType.None => "",
			ItemType.IronOre => "Железная руда",
			ItemType.IronIngot => "Железный слиток",
			ItemType.RawPork => "Сырая свинина",
			ItemType.CookedPork => "Жареная свинина",
			ItemType.RawBeef => "Сырая говядина",
			ItemType.CookedBeef => "Жареная говядина",
			ItemType.RawMutton => "Сырая баранина",
			ItemType.CookedMutton => "Жареная баранина",
			ItemType.CraftingTable => "Верстак",
			ItemType.WoodenPickaxe => "Деревянная кирка",
			ItemType.StonePickaxe => "Каменная кирка",
			ItemType.IronPickaxe => "Железная кирка",
			ItemType.WoodenSword => "Деревянный меч",
			ItemType.StoneSword => "Каменный меч",
			ItemType.IronSword => "Железный меч",
			_ => item.ToString()
		};
	}

	public static Color GetColor(ItemType item)
	{
		return Colors.TryGetValue(item, out Color color)
			? color
			: Colors[ItemType.Stone];
	}

	public static bool IsPlaceable(ItemType item)
	{
		return item is
			ItemType.Dirt or
			ItemType.Grass or
			ItemType.Stone or
			ItemType.Wood or
			ItemType.Planks or
			ItemType.CraftingTable or
			ItemType.Furnace;
	}

	public static BlockType ToBlock(ItemType item)
	{
		return item switch
		{
			ItemType.Dirt => BlockType.Dirt,
			ItemType.Grass => BlockType.Grass,
			ItemType.Stone => BlockType.Stone,
			ItemType.Wood => BlockType.Wood,
			ItemType.Planks => BlockType.Planks,
			ItemType.CraftingTable => BlockType.CraftingTable,
			ItemType.Furnace => BlockType.Furnace,
			_ => BlockType.Air
		};
	}

	public static ItemType FromBlock(BlockType block)
	{
		return block switch
		{
			BlockType.Dirt => ItemType.Dirt,
			BlockType.Grass => ItemType.Grass,
			BlockType.Stone => ItemType.Stone,
			BlockType.Wood => ItemType.Wood,
			BlockType.Planks => ItemType.Planks,
			BlockType.CraftingTable => ItemType.CraftingTable,
			BlockType.Furnace => ItemType.Furnace,
			_ => ItemType.None
		};
	}
}
