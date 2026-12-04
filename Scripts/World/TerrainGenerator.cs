
using Godot;
using System;

namespace MinecraftClone;

public sealed class TerrainInputs
{
	public int[,] Heights { get; }
	public float[,] OreNoise { get; }
	public bool[,] TreePositions { get; }

	public TerrainInputs()
	{
		int size = GameConfig.ChunkSize;

		Heights = new int[size, size];
		OreNoise = new float[size, size];
		TreePositions = new bool[size, size];
	}
}

public sealed class TerrainGenerator
{
	private readonly FastNoiseLite _terrainNoise;
	private readonly FastNoiseLite _detailNoise;
	private readonly FastNoiseLite _oreNoise;
	private readonly FastNoiseLite _treeNoise;

	public TerrainGenerator(int seed)
	{
		_terrainNoise = new FastNoiseLite
		{
			Seed = seed,
			NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex,
			Frequency = 0.0035f,
			FractalOctaves = 4,
			FractalGain = 0.5f
		};

		_detailNoise = new FastNoiseLite
		{
			Seed = seed + 1000,
			NoiseType = FastNoiseLite.NoiseTypeEnum.Perlin,
			Frequency = 0.025f,
			FractalOctaves = 3
		};

		_oreNoise = new FastNoiseLite
		{
			Seed = seed + 2000,
			NoiseType = FastNoiseLite.NoiseTypeEnum.Cellular,
			Frequency = 0.12f
		};

		_treeNoise = new FastNoiseLite
		{
			Seed = seed + 3000,
			NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex,
			Frequency = 0.08f
		};
	}

	public TerrainInputs PrepareInputs(Vector2I position)
	{
		TerrainInputs inputs = new();

		for (int x = 0; x < GameConfig.ChunkSize; x++)
		{
			for (int z = 0; z < GameConfig.ChunkSize; z++)
			{
				int worldX =
					position.X * GameConfig.ChunkSize + x;

				int worldZ =
					position.Y * GameConfig.ChunkSize + z;

				float baseNoise =
					_terrainNoise.GetNoise2D(worldX, worldZ);

				float detail =
					_detailNoise.GetNoise2D(worldX, worldZ);

				float ore =
					_oreNoise.GetNoise2D(worldX, worldZ);

				float tree =
					_treeNoise.GetNoise2D(worldX, worldZ);

				int height =
					GameConfig.BaseTerrainHeight +
					Mathf.RoundToInt(baseNoise * 25.0f) +
					Mathf.RoundToInt(detail * 5.0f);

				inputs.Heights[x, z] = Mathf.Clamp(
					height,
					4,
					GameConfig.WorldHeight - 10
				);

				inputs.OreNoise[x, z] = ore;

				inputs.TreePositions[x, z] = tree > 0.68f;
			}
		}

		return inputs;
	}

	// Этот метод выполняется в Task.Run.
	// Он не обращается к Godot Object или Resource.

	public static ChunkData GenerateChunk(
		Vector2I position,
		TerrainInputs inputs)
	{
		ChunkData chunk = new(position);

		for (int x = 0; x < GameConfig.ChunkSize; x++)
		{
			for (int z = 0; z < GameConfig.ChunkSize; z++)
			{
				int height = inputs.Heights[x, z];

				float oreNoise = inputs.OreNoise[x, z];

				for (int y = 0; y <= height; y++)
				{
					BlockType block;

					if (y == 0)
					{
						block = BlockType.Bedrock;
					}
					else if (y == height)
					{
						block = BlockType.Grass;
					}
					else if (y > height - 4)
					{
						block = BlockType.Dirt;
					}
					else
					{
						block = BlockType.Stone;
					}

					if (block == BlockType.Stone)
					{
						float depthFactor =
							1.0f - y / (float)GameConfig.WorldHeight;

						float value =
							oreNoise +
							MathF.Sin(y * 0.37f) * 0.18f;

						if (y < 18 && value > 0.67f)
						{
							block = BlockType.DiamondOre;
						}
						else if (y < 38 && value > 0.48f)
						{
							block = BlockType.GoldOre;
						}
						else if (value > 0.30f && depthFactor > 0.4f)
						{
							block = BlockType.IronOre;
						}
						else if (value < -0.25f)
						{
							block = BlockType.CoalOre;
						}
					}

					chunk.SetBlock(x, y, z, block);
				}
			}
		}

		GenerateTrees(chunk, inputs);

		return chunk;
	}

	private static void GenerateTrees(
		ChunkData chunk,
		TerrainInputs inputs)
	{
		for (int x = 2; x < GameConfig.ChunkSize - 2; x++)
		{
			for (int z = 2; z < GameConfig.ChunkSize - 2; z++)
			{
				if (!inputs.TreePositions[x, z])
					continue;

				int groundY = inputs.Heights[x, z];

				if (groundY + 7 >= GameConfig.WorldHeight)
					continue;

				for (int i = 1; i <= 4; i++)
				{
					chunk.SetBlock(
						x,
						groundY + i,
						z,
						BlockType.Wood
					);
				}

				for (int lx = -2; lx <= 2; lx++)
				{
					for (int lz = -2; lz <= 2; lz++)
					{
						for (int ly = 3; ly <= 5; ly++)
						{
							if (Math.Abs(lx) == 2 &&
								Math.Abs(lz) == 2 &&
								ly == 3)
								continue;

							int leafY = groundY + ly;

							if (leafY >= GameConfig.WorldHeight)
								continue;

							if (chunk.GetBlock(
								x + lx,
								leafY,
								z + lz) == BlockType.Air)
							{
								chunk.SetBlock(
									x + lx,
									leafY,
									z + lz,
									BlockType.Leaves
								);
							}
						}
					}
				}
			}
		}
	}
}
