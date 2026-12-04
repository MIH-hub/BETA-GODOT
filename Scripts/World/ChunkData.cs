
using Godot;

namespace MinecraftClone;

public sealed class ChunkData
{
	public readonly Vector2I ChunkPosition;

	public readonly byte[] Blocks;

	public Vector3[] Vertices = System.Array.Empty<Vector3>();

	public Vector3[] Normals = System.Array.Empty<Vector3>();

	public Vector2[] UVs = System.Array.Empty<Vector2>();

	public Color[] Colors = System.Array.Empty<Color>();

	public int[] Indices = System.Array.Empty<int>();

	public ChunkData(Vector2I position)
	{
		ChunkPosition = position;

		Blocks = new byte[GameConfig.ChunkVolume];
	}

	public BlockType GetBlock(int x, int y, int z)
	{
		if (!IsInside(x, y, z))
			return BlockType.Air;

		int index = GameConfig.GetBlockIndex(x, y, z);

		return (BlockType)Blocks[index];
	}

	public void SetBlock(int x, int y, int z, BlockType type)
	{
		if (!IsInside(x, y, z))
			return;

		int index = GameConfig.GetBlockIndex(x, y, z);

		Blocks[index] = (byte)type;
	}

	public static bool IsInside(int x, int y, int z)
	{
		return x >= 0 &&
			   x < GameConfig.ChunkSize &&
			   z >= 0 &&
			   z < GameConfig.ChunkSize &&
			   y >= 0 &&
			   y < GameConfig.WorldHeight;
	}
}
