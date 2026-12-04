
using Godot;

namespace MinecraftClone;

public partial class Chunk : Node3D
{
	public Vector2I ChunkPosition { get; private set; }

	public ChunkData Data { get; private set; }

	private MeshInstance3D _meshInstance;

	private StaticBody3D _staticBody;

	private CollisionShape3D _collisionShape;

	private StandardMaterial3D _material;

	public override void _Ready()
	{
		EnsureNodes();
	}

	public void Initialize(
		ChunkData data,
		StandardMaterial3D material)
	{
		Data = data;
		ChunkPosition = data.ChunkPosition;

		_material = material;

		Position = new Vector3(
			ChunkPosition.X * GameConfig.ChunkSize,
			0,
			ChunkPosition.Y * GameConfig.ChunkSize
		);

		EnsureNodes();

		ApplyMesh();
	}

	private void EnsureNodes()
	{
		if (_meshInstance == null)
		{
			_meshInstance = new MeshInstance3D
			{
				Name = "ChunkMesh"
			};

			AddChild(_meshInstance);
		}

		if (_staticBody == null)
		{
			_staticBody = new StaticBody3D
			{
				Name = "ChunkPhysics"
			};

			AddChild(_staticBody);
		}

		if (_collisionShape == null)
		{
			_collisionShape = new CollisionShape3D
			{
				Name = "ChunkCollision"
			};

			_staticBody.AddChild(_collisionShape);
		}
	}

	public void UpdateData(ChunkData data)
	{
		Data = data;

		ApplyMesh();
	}

	private void ApplyMesh()
	{
		if (Data == null)
			return;

		ArrayMesh mesh = new();

		if (Data.Vertices.Length > 0)
		{
			Godot.Collections.Array arrays = new();

			arrays.Resize((int)Mesh.ArrayType.Max);

			arrays[(int)Mesh.ArrayType.Vertex] =
				Data.Vertices;

			arrays[(int)Mesh.ArrayType.Normal] =
				Data.Normals;

			arrays[(int)Mesh.ArrayType.TexUV] =
				Data.UVs;

			arrays[(int)Mesh.ArrayType.Color] =
				Data.Colors;

			arrays[(int)Mesh.ArrayType.Index] =
				Data.Indices;

			mesh.AddSurfaceFromArrays(
				Mesh.PrimitiveType.Triangles,
				arrays
			);

			mesh.SurfaceSetMaterial(0, _material);
		}

		_meshInstance.Mesh = mesh;

		UpdateCollision(mesh);
	}

	private void UpdateCollision(ArrayMesh mesh)
	{
		if (mesh.GetSurfaceCount() == 0)
		{
			_collisionShape.Shape = null;
			return;
		}

		Vector3[] faces = mesh.GetFaces();

		if (faces.Length == 0)
		{
			_collisionShape.Shape = null;
			return;
		}

		ConcavePolygonShape3D collision = new()
		{
			BackfaceCollision = false,
			Data = faces
		};

		_collisionShape.Shape = collision;
	}
}
