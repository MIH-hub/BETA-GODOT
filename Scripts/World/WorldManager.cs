
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinecraftClone;

public partial class WorldManager : Node3D
{
	private readonly Dictionary<Vector2I, Chunk> _chunks = new();

	private readonly Dictionary<Vector2I, ChunkData> _chunkData = new();

	private readonly Dictionary<Vector2I, Task<ChunkData>>
		_generationJobs = new();

	private readonly Dictionary<Vector2I, Task<ChunkData>>
		_meshJobs = new();

	private readonly HashSet<Vector2I> _dirtyMeshes = new();

	private readonly HashSet<Vector2I> _desiredChunks = new();

	private TerrainGenerator _terrainGenerator;

	private StandardMaterial3D _chunkMaterial;

	private Vector3 _focusPosition = Vector3.Zero;

	private int _seed = 123456;

	private bool _initialized;

	public int LoadedChunkCount => _chunks.Count;

	public int GeneratingChunkCount => _generationJobs.Count;

	public int BuildingMeshCount => _meshJobs.Count;

	public override void _Ready()
	{
		_terrainGenerator = new TerrainGenerator(_seed);

		_chunkMaterial = new StandardMaterial3D
		{
			VertexColorUseAsAlbedo = true,
			Roughness = 1.0f,
			Metallic = 0.0f,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled
		};

		_initialized = true;

		RefreshDesiredChunks();
	}

	public void SetSeed(int seed)
	{
		if (_initialized)
			return;

		_seed = seed;
	}

	public void SetFocusPosition(Vector3 position)
	{
		_focusPosition = position;
	}

	public override void _Process(double delta)
	{
		if (!_initialized)
			return;

		ProcessGenerationJobs();

		ProcessMeshJobs();

		UnloadDistantChunks();

		ScheduleGenerationJobs();
	}

	private void RefreshDesiredChunks()
	{
		_desiredChunks.Clear();

		Vector2I center =
			GameConfig.WorldToChunk(_focusPosition);

		int radius = GameConfig.RenderDistance;

		for (int x = -radius; x <= radius; x++)
		{
			for (int z = -radius; z <= radius; z++)
			{
				Vector2I position = new(
					center.X + x,
					center.Y + z
				);

				_desiredChunks.Add(position);
			}
		}
	}

	private void ScheduleGenerationJobs()
	{
		RefreshDesiredChunks();

		if (_generationJobs.Count >=
			GameConfig.MaxConcurrentChunkJobs)
			return;

		Vector2I center =
			GameConfig.WorldToChunk(_focusPosition);

		List<Vector2I> missing = _desiredChunks
			.Where(position =>
				!_chunkData.ContainsKey(position) &&
				!_generationJobs.ContainsKey(position))
			.OrderBy(position =>
				position.DistanceSquaredTo(center))
			.ToList();

		foreach (Vector2I position in missing)
		{
			if (_generationJobs.Count >=
				GameConfig.MaxConcurrentChunkJobs)
				break;

			StartChunkGeneration(position);
		}
	}

	private void StartChunkGeneration(Vector2I position)
	{
		// FastNoiseLite используется только в главном потоке.
		TerrainInputs inputs =
			_terrainGenerator.PrepareInputs(position);

		Task<ChunkData> job = Task.Run(() =>
		{
			return TerrainGenerator.GenerateChunk(
				position,
				inputs
			);
		});

		_generationJobs[position] = job;
	}

	private void ProcessGenerationJobs()
	{
		List<Vector2I> completed = new();

		foreach (var pair in _generationJobs)
		{
			if (!pair.Value.IsCompleted)
				continue;

			completed.Add(pair.Key);

			if (pair.Value.IsFaulted)
			{
				GD.PrintErr(
					$"Chunk generation failed: {pair.Key}. " +
					$"{pair.Value.Exception}"
				);

				continue;
			}

			if (pair.Value.IsCanceled)
				continue;

			if (!_desiredChunks.Contains(pair.Key))
				continue;

			ChunkData data = pair.Value.Result;

			_chunkData[pair.Key] = data;

			ScheduleMesh(pair.Key);

			// Появление нового чанка может закрыть грани
			// четырёх соседних чанков.
			ScheduleNeighborMeshes(pair.Key);
		}

		foreach (Vector2I position in completed)
		{
			_generationJobs.Remove(position);
		}
	}

	private void ScheduleNeighborMeshes(Vector2I position)
	{
		Vector2I[] directions =
		{
			new(1, 0),
			new(-1, 0),
			new(0, 1),
			new(0, -1)
		};

		foreach (Vector2I direction in directions)
		{
			Vector2I neighbor = position + direction;

			if (_chunkData.ContainsKey(neighbor))
			{
				ScheduleMesh(neighbor);
			}
		}
	}

	private void ScheduleMesh(Vector2I position)
	{
		if (!_chunkData.TryGetValue(
			position,
			out ChunkData data))
			return;

		if (_meshJobs.ContainsKey(position))
		{
			_dirtyMeshes.Add(position);
			return;
		}

		Dictionary<Vector2I, byte[]> neighborSnapshots = new();

		Vector2I[] directions =
		{
			new(1, 0),
			new(-1, 0),
			new(0, 1),
			new(0, -1)
		};

		foreach (Vector2I direction in directions)
		{
			Vector2I neighborPosition =
				position + direction;

			if (_chunkData.TryGetValue(
				neighborPosition,
				out ChunkData neighborData))
			{
				neighborSnapshots[neighborPosition] =
					neighborData.Blocks;
			}
		}

		Task<ChunkData> job = Task.Run(() =>
		{
			ChunkMeshBuilder.Build(
				data,
				neighborSnapshots
			);

			return data;
		});

		_meshJobs[position] = job;
	}

	private void ProcessMeshJobs()
	{
		List<Vector2I> completed = new();

		foreach (var pair in _meshJobs)
		{
			if (!pair.Value.IsCompleted)
				continue;

			completed.Add(pair.Key);

			if (pair.Value.IsFaulted)
			{
				GD.PrintErr(
					$"Mesh generation failed: {pair.Key}. " +
					$"{pair.Value.Exception}"
				);

				continue;
			}

			if (pair.Value.IsCanceled)
				continue;

			if (!_desiredChunks.Contains(pair.Key))
				continue;

			ChunkData data = pair.Value.Result;

			if (_chunks.TryGetValue(
				pair.Key,
				out Chunk existingChunk))
			{
				existingChunk.UpdateData(data);
			}
			else
			{
				Chunk newChunk = new();

				newChunk.Name =
					$"Chunk_{pair.Key.X}_{pair.Key.Y}";

				AddChild(newChunk);

				newChunk.Initialize(
					data,
					_chunkMaterial
				);

				_chunks[pair.Key] = newChunk;
			}
		}

		foreach (Vector2I position in completed)
		{
			_meshJobs.Remove(position);

			if (_dirtyMeshes.Remove(position) &&
				_desiredChunks.Contains(position))
			{
				ScheduleMesh(position);
			}
		}
	}

	private void UnloadDistantChunks()
	{
		Vector2I center =
			GameConfig.WorldToChunk(_focusPosition);

		List<Vector2I> toRemove = new();

		foreach (Vector2I position in _chunks.Keys)
		{
			if (!_desiredChunks.Contains(position))
				toRemove.Add(position);
		}

		foreach (Vector2I position in toRemove)
		{
			if (_chunks.TryGetValue(
				position,
				out Chunk chunk))
			{
				chunk.QueueFree();
			}

			_chunks.Remove(position);
			_chunkData.Remove(position);
			_dirtyMeshes.Remove(position);

			ScheduleNeighborMeshes(position);
		}
	}

	public BlockType GetBlock(
		int worldX,
		int worldY,
		int worldZ)
	{
		if (worldY < 0 ||
			worldY >= GameConfig.WorldHeight)
			return BlockType.Air;

		int chunkX = Mathf.FloorToInt(
			worldX / (float)GameConfig.ChunkSize
		);

		int chunkZ = Mathf.FloorToInt(
			worldZ / (float)GameConfig.ChunkSize
		);

		Vector2I chunkPosition = new(chunkX, chunkZ);

		if (!_chunkData.TryGetValue(
			chunkPosition,
			out ChunkData chunk))
			return BlockType.Air;

		int localX =
			((worldX % GameConfig.ChunkSize) +
			 GameConfig.ChunkSize) %
			GameConfig.ChunkSize;

		int localZ =
			((worldZ % GameConfig.ChunkSize) +
			 GameConfig.ChunkSize) %
			GameConfig.ChunkSize;

		return chunk.GetBlock(
			localX,
			worldY,
			localZ
		);
	}

	public bool SetBlock(
		int worldX,
		int worldY,
		int worldZ,
		BlockType type)
	{
		if (worldY < 0 ||
			worldY >= GameConfig.WorldHeight)
			return false;

		int chunkX = Mathf.FloorToInt(
			worldX / (float)GameConfig.ChunkSize
		);

		int chunkZ = Mathf.FloorToInt(
			worldZ / (float)GameConfig.ChunkSize
		);

		Vector2I position = new(chunkX, chunkZ);

		if (!_chunkData.TryGetValue(
			position,
			out ChunkData chunk))
			return false;

		int localX =
			((worldX % GameConfig.ChunkSize) +
			 GameConfig.ChunkSize) %
			GameConfig.ChunkSize;

		int localZ =
			((worldZ % GameConfig.ChunkSize) +
			 GameConfig.ChunkSize) %
			GameConfig.ChunkSize;

		BlockType oldBlock = chunk.GetBlock(
			localX,
			worldY,
			localZ
		);

		if (oldBlock == BlockType.Bedrock)
			return false;

		chunk.SetBlock(
			localX,
			worldY,
			localZ,
			type
		);

		ScheduleMesh(position);

		if (localX == 0)
			ScheduleMesh(position + new Vector2I(-1, 0));

		if (localX == GameConfig.ChunkSize - 1)
			ScheduleMesh(position + new Vector2I(1, 0));

		if (localZ == 0)
			ScheduleMesh(position + new Vector2I(0, -1));

		if (localZ == GameConfig.ChunkSize - 1)
			ScheduleMesh(position + new Vector2I(0, 1));

		return true;
	}

	public bool IsChunkLoaded(Vector2I position)
	{
		return _chunkData.ContainsKey(position);
	}

	public override void _ExitTree()
	{
		_chunks.Clear();
		_chunkData.Clear();
		_generationJobs.Clear();
		_meshJobs.Clear();
		_dirtyMeshes.Clear();
		_desiredChunks.Clear();
	}
}
