
using Godot;

namespace MinecraftClone;

public static class GameConfig
{
	public const int ChunkSize = 16;
	public const int WorldHeight = 128;

	public const int ChunkVolume =
		ChunkSize * ChunkSize * WorldHeight;

	public const int RenderDistance = 4;

	public const float BlockSize = 1.0f;

	public const int MaxConcurrentChunkJobs = 4;

	public const int SeaLevel = 42;

	public const int BaseTerrainHeight = 48;

	public const float MouseSensitivity = 0.0025f;

	public const float PlayerSpeed = 5.0f;

	public const float SprintSpeed = 8.0f;

	public const float Gravity = 24.0f;

	public const int PlayerMaxHealth = 20;

	public const int PlayerMaxHunger = 20;

	public static readonly Vector3I ChunkDimensions =
		new(
			ChunkSize,
			WorldHeight,
			ChunkSize
		);

	public static Vector2I WorldToChunk(Vector3 worldPosition)
	{
		return new Vector2I(
			Mathf.FloorToInt(worldPosition.X / ChunkSize),
			Mathf.FloorToInt(worldPosition.Z / ChunkSize)
		);
	}

	public static Vector3I WorldToBlock(Vector3 worldPosition)
	{
		return new Vector3I(
			Mathf.FloorToInt(worldPosition.X),
			Mathf.FloorToInt(worldPosition.Y),
			Mathf.FloorToInt(worldPosition.Z)
		);
	}

	public static int GetBlockIndex(int x, int y, int z)
	{
		return x + ChunkSize * (z + ChunkSize * y);
	}
}
