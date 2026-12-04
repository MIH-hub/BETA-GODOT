
using Godot;
using System;
using System.Collections.Generic;

namespace MinecraftClone;

public static class ChunkMeshBuilder
{
	private static readonly Vector3I[] Directions =
	{
		new(1, 0, 0),
		new(-1, 0, 0),
		new(0, 1, 0),
		new(0, -1, 0),
		new(0, 0, 1),
		new(0, 0, -1)
	};

	private static readonly Vector3[][] FaceCorners =
	{
		// +X
		new Vector3[]
		{
			new(1, 0, 0),
			new(1, 1, 0),
			new(1, 1, 1),
			new(1, 0, 1)
		},

		// -X
		new Vector3[]
		{
			new(0, 0, 1),
			new(0, 1, 1),
			new(0, 1, 0),
			new(0, 0, 0)
		},

		// +Y
		new Vector3[]
		{
			new(0, 1, 1),
			new(1, 1, 1),
			new(1, 1, 0),
			new(0, 1, 0)
		},

		// -Y
		new Vector3[]
		{
			new(0, 0, 0),
			new(1, 0, 0),
			new(1, 0, 1),
			new(0, 0, 1)
		},

		// +Z
		new Vector3[]
		{
			new(1, 0, 1),
			new(1, 1, 1),
			new(0, 1, 1),
			new(0, 0, 1)
		},

		// -Z
		new Vector3[]
		{
			new(0, 0, 0),
			new(0, 1, 0),
			new(1, 1, 0),
			new(1, 0, 0)
		}
	};

	private static readonly Vector2[] FaceUVs =
	{
		new(0, 1),
		new(0, 0),
		new(1, 0),
		new(1, 1)
	};

	public static void Build(
		ChunkData chunk,
		Dictionary<Vector2I, byte[]> neighbors)
	{
		List<Vector3> vertices = new(4096);
		List<Vector3> normals = new(4096);
		List<Vector2> uvs = new(4096);
		List<Color> colors = new(4096);
		List<int> indices = new(6144);

		int vertexIndex = 0;

		for (int y = 0; y < GameConfig.WorldHeight; y++)
		{
			for (int z = 0; z < GameConfig.ChunkSize; z++)
			{
				for (int x = 0; x < GameConfig.ChunkSize; x++)
				{
					BlockType block = chunk.GetBlock(x, y, z);

					if (block == BlockType.Air)
						continue;

					if (!BlockRegistry.IsSolid(block))
						continue;

					Color color = BlockRegistry.GetColor(block);

					for (int face = 0; face < 6; face++)
					{
						Vector3I direction = Directions[face];

						int nx = x + direction.X;
						int ny = y + direction.Y;
						int nz = z + direction.Z;

						BlockType neighbor = GetNeighbor(
							chunk,
							neighbors,
							nx,
							ny,
							nz
						);

						if (BlockRegistry.IsOpaque(neighbor))
							continue;

						Vector3[] corners = FaceCorners[face];

						Vector3 normal = new(
							direction.X,
							direction.Y,
							direction.Z
						);

						for (int i = 0; i < 4; i++)
						{
							vertices.Add(
								new Vector3(x, y, z) + corners[i]
							);

							normals.Add(normal);

							uvs.Add(FaceUVs[i]);

							colors.Add(color);
						}

						indices.Add(vertexIndex);
						indices.Add(vertexIndex + 1);
						indices.Add(vertexIndex + 2);

						indices.Add(vertexIndex);
						indices.Add(vertexIndex + 2);
						indices.Add(vertexIndex + 3);

						vertexIndex += 4;
					}
				}
			}
		}

		chunk.Vertices = vertices.ToArray();
		chunk.Normals = normals.ToArray();
		chunk.UVs = uvs.ToArray();
		chunk.Colors = colors.ToArray();
		chunk.Indices = indices.ToArray();
	}

	private static BlockType GetNeighbor(
		ChunkData chunk,
		Dictionary<Vector2I, byte[]> neighbors,
		int x,
		int y,
		int z)
	{
		if (y < 0 || y >= GameConfig.WorldHeight)
			return BlockType.Air;

		if (x >= 0 &&
			x < GameConfig.ChunkSize &&
			z >= 0 &&
			z < GameConfig.ChunkSize)
		{
			return chunk.GetBlock(x, y, z);
		}

		int offsetX = 0;
		int offsetZ = 0;

		if (x < 0)
			offsetX = -1;
		else if (x >= GameConfig.ChunkSize)
			offsetX = 1;

		if (z < 0)
			offsetZ = -1;
		else if (z >= GameConfig.ChunkSize)
			offsetZ = 1;

		Vector2I neighborPosition = new(
			chunk.ChunkPosition.X + offsetX,
			chunk.ChunkPosition.Y + offsetZ
		);

		if (!neighbors.TryGetValue(
			neighborPosition,
			out byte[] blocks))
		{
			return BlockType.Air;
		}

		int localX = (x + GameConfig.ChunkSize) %
					 GameConfig.ChunkSize;

		int localZ = (z + GameConfig.ChunkSize) %
					 GameConfig.ChunkSize;

		int index = GameConfig.GetBlockIndex(
			localX,
			y,
			localZ
		);

		return (BlockType)blocks[index];
	}
}
