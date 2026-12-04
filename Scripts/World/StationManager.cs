
using Godot;
using System.Collections.Generic;
using MinecraftClone.InventorySystem;

namespace MinecraftClone.WorldSystem;

public partial class StationManager : Node
{
	private readonly Dictionary<Vector3I, FurnaceSystem> _furnaces = new();

	public FurnaceSystem GetFurnace(Vector3I position)
	{
		if (_furnaces.TryGetValue(position, out FurnaceSystem? existing))
			return existing;

		var furnace = new FurnaceSystem();

		AddChild(furnace);
		_furnaces[position] = furnace;

		return furnace;
	}
}
