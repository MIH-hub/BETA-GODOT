
using Godot;

namespace MinecraftClone;

public static class BlockRegistry
{
	public struct BlockDefinition
	{
		public string Name;

		public Color Color;

		public bool IsSolid;

		public bool IsTransparent;

		public bool IsBreakable;

		public float Hardness;

		public BlockDefinition(
			string name,
			Color color,
			bool solid,
			bool transparent,
			bool breakable,
			float hardness)
		{
			Name = name;
			Color = color;
			IsSolid = solid;
			IsTransparent = transparent;
			IsBreakable = breakable;
			Hardness = hardness;
		}
	}

	private static readonly BlockDefinition[] Definitions =
	{
		new("Air", Colors.Transparent, false, true, false, 0),

		new("Grass", new Color("#5D9C35"), true, false, true, 0.6f),

		new("Dirt", new Color("#79502E"), true, false, true, 0.5f),

		new("Stone", new Color("#777777"), true, false, true, 1.5f),

		new("Sand", new Color("#DCCB87"), true, false, true, 0.5f),

		new("Gravel", new Color("#96928B"), true, false, true, 0.6f),

		new("Wood", new Color("#80502B"), true, false, true, 2.0f),

		new("Leaves", new Color("#347D36"), true, true, true, 0.2f),

		new("CoalOre", new Color("#393939"), true, false, true, 3.0f),

		new("IronOre", new Color("#A77C62"), true, false, true, 3.0f),

		new("GoldOre", new Color("#E6BD35"), true, false, true, 3.0f),

		new("DiamondOre", new Color("#38D9C8"), true, false, true, 4.0f),

		new("Planks", new Color("#C18B51"), true, false, true, 2.0f),

		new("CraftingTable", new Color("#A06B38"), true, false, true, 2.5f),

		new("Furnace", new Color("#656565"), true, false, true, 3.5f),

		new("Bedrock", new Color("#333333"), true, false, false, -1),

		new("Water", new Color("#3479D5"), false, true, true, 100)
	};

	public static BlockDefinition Get(BlockType type)
	{
		int index = (int)type;

		if (index < 0 || index >= Definitions.Length)
			return Definitions[0];

		return Definitions[index];
	}

	public static bool IsSolid(BlockType type)
	{
		return Get(type).IsSolid;
	}

	public static bool IsTransparent(BlockType type)
	{
		return Get(type).IsTransparent;
	}

	public static bool IsOpaque(BlockType type)
	{
		return type != BlockType.Air &&
			   !Get(type).IsTransparent;
	}

	public static Color GetColor(BlockType type)
	{
		return Get(type).Color;
	}
}
