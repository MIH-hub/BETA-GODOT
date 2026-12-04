
using Godot;

namespace MinecraftClone;

public partial class PlayerModel : Node3D
{
	private MeshInstance3D _head;
	private MeshInstance3D _body;
	private MeshInstance3D _leftArm;
	private MeshInstance3D _rightArm;
	private MeshInstance3D _leftLeg;
	private MeshInstance3D _rightLeg;

	private StandardMaterial3D _bodyMaterial;
	private StandardMaterial3D _pantsMaterial;

	private float _animationTime;

	public override void _Ready()
	{
		CreateMaterials();
		CreateBody();
	}

	private void CreateMaterials()
	{
		_bodyMaterial = new StandardMaterial3D
		{
			AlbedoColor = new Color("#3478B9"),
			Roughness = 1.0f
		};

		_pantsMaterial = new StandardMaterial3D
		{
			AlbedoColor = new Color("#343A59"),
			Roughness = 1.0f
		};
	}

	private MeshInstance3D CreateCube(
		string name,
		Vector3 position,
		Vector3 size,
		Material material)
	{
		MeshInstance3D mesh = new()
		{
			Name = name,
			Position = position,
			Scale = size
		};

		BoxMesh box = new()
		{
			Size = Vector3.One
		};

		mesh.Mesh = box;
		mesh.MaterialOverride = material;

		AddChild(mesh);

		return mesh;
	}

	private void CreateBody()
	{
		StandardMaterial3D skinMaterial = new()
		{
			AlbedoColor = new Color("#D9A47E")
		};

		_head = CreateCube(
			"Head",
			new Vector3(0, 1.5f, 0),
			new Vector3(0.8f, 0.8f, 0.8f),
			skinMaterial
		);

		_body = CreateCube(
			"Body",
			new Vector3(0, 0.85f, 0),
			new Vector3(0.65f, 0.8f, 0.35f),
			_bodyMaterial
		);

		_leftArm = CreateCube(
			"LeftArm",
			new Vector3(-0.48f, 0.85f, 0),
			new Vector3(0.25f, 0.75f, 0.3f),
			_bodyMaterial
		);

		_rightArm = CreateCube(
			"RightArm",
			new Vector3(0.48f, 0.85f, 0),
			new Vector3(0.25f, 0.75f, 0.3f),
			_bodyMaterial
		);

		_leftLeg = CreateCube(
			"LeftLeg",
			new Vector3(-0.18f, 0.3f, 0),
			new Vector3(0.3f, 0.6f, 0.3f),
			_pantsMaterial
		);

		_rightLeg = CreateCube(
			"RightLeg",
			new Vector3(0.18f, 0.3f, 0),
			new Vector3(0.3f, 0.6f, 0.3f),
			_pantsMaterial
		);
	}

	public void SetCharacter(int characterId)
	{
		Texture2D face =
			FaceTextureFactory.LoadPlayerFace(characterId);

		StandardMaterial3D faceMaterial = new()
		{
			AlbedoTexture = face,
			TextureFilter =
				BaseMaterial3D.TextureFilterEnum.Nearest,
			Roughness = 1.0f
		};

		if (_head != null)
		{
			_head.Mesh = CreateTexturedHead(faceMaterial);
			_head.Scale = Vector3.One;
		}

		switch (characterId)
		{
			case 0:
				_bodyMaterial.AlbedoColor =
					new Color("#2873B9");

				_pantsMaterial.AlbedoColor =
					new Color("#303B56");
				break;

			case 1:
				_bodyMaterial.AlbedoColor =
					new Color("#A43D36");

				_pantsMaterial.AlbedoColor =
					new Color("#252525");
				break;

			default:
				_bodyMaterial.AlbedoColor =
					new Color("#D4A64C");

				_pantsMaterial.AlbedoColor =
					new Color("#704B32");
				break;
		}
	}

	private ArrayMesh CreateTexturedHead(
		Material material)
	{
		Vector3[] vertices =
		{
			// Передняя грань - Z+
			new(-0.5f, -0.5f, 0.5f),
			new(0.5f, -0.5f, 0.5f),
			new(0.5f, 0.5f, 0.5f),
			new(-0.5f, 0.5f, 0.5f),

			// Задняя грань - Z-
			new(0.5f, -0.5f, -0.5f),
			new(-0.5f, -0.5f, -0.5f),
			new(-0.5f, 0.5f, -0.5f),
			new(0.5f, 0.5f, -0.5f),

			// Левая грань - X-
			new(-0.5f, -0.5f, -0.5f),
			new(-0.5f, -0.5f, 0.5f),
			new(-0.5f, 0.5f, 0.5f),
			new(-0.5f, 0.5f, -0.5f),

			// Правая грань - X+
			new(0.5f, -0.5f, 0.5f),
			new(0.5f, -0.5f, -0.5f),
			new(0.5f, 0.5f, -0.5f),
			new(0.5f, 0.5f, 0.5f),

			// Верхняя грань - Y+
			new(-0.5f, 0.5f, 0.5f),
			new(0.5f, 0.5f, 0.5f),
			new(0.5f, 0.5f, -0.5f),
			new(-0.5f, 0.5f, -0.5f),

			// Нижняя грань - Y-
			new(-0.5f, -0.5f, -0.5f),
			new(0.5f, -0.5f, -0.5f),
			new(0.5f, -0.5f, 0.5f),
			new(-0.5f, -0.5f, 0.5f)
		};

		Vector3[] normals =
{
	Vector3.Back,    // Z+
	Vector3.Forward, // Z-
	Vector3.Left,
	Vector3.Right,
	Vector3.Up,
	Vector3.Down
};

		Vector2[] faceUV =
		{
			new(0, 1),
			new(1, 1),
			new(1, 0),
			new(0, 0)
		};

		Vector2[] uvs = new Vector2[24];

		Vector3[] expandedNormals = new Vector3[24];

		int[] indices = new int[36];

		for (int face = 0; face < 6; face++)
		{
			for (int vertex = 0; vertex < 4; vertex++)
			{
				int index = face * 4 + vertex;

				expandedNormals[index] = normals[face];

				uvs[index] = faceUV[vertex];
			}

			int baseIndex = face * 4;
			int indexBase = face * 6;

			indices[indexBase] = baseIndex;
			indices[indexBase + 1] = baseIndex + 1;
			indices[indexBase + 2] = baseIndex + 2;

			indices[indexBase + 3] = baseIndex;
			indices[indexBase + 4] = baseIndex + 2;
			indices[indexBase + 5] = baseIndex + 3;
		}

		Godot.Collections.Array arrays = new();
		arrays.Resize((int)Mesh.ArrayType.Max);

		arrays[(int)Mesh.ArrayType.Vertex] = vertices;
		arrays[(int)Mesh.ArrayType.Normal] = expandedNormals;
		arrays[(int)Mesh.ArrayType.TexUV] = uvs;
		arrays[(int)Mesh.ArrayType.Index] = indices;

		ArrayMesh result = new();

		result.AddSurfaceFromArrays(
			Mesh.PrimitiveType.Triangles,
			arrays
		);

		result.SurfaceSetMaterial(0, material);

		return result;
	}

	public void SetVisible(bool visible)
	{
		Visible = visible;
	}

	public void AnimateWalk(float speed)
	{
		if (_leftLeg == null)
			return;

		_animationTime += speed * 0.12f;

		float swing = Mathf.Sin(_animationTime) * 0.65f;

		_leftLeg.Rotation = new Vector3(swing, 0, 0);
_rightLeg.Rotation = new Vector3(-swing, 0, 0);

_leftArm.Rotation = new Vector3(-swing, 0, 0);
_rightArm.Rotation = new Vector3(swing, 0, 0);

	}

	public void StopAnimation()
	{
		if (_leftLeg == null)
			return;

		_leftLeg.Rotation = Vector3.Zero;
		_rightLeg.Rotation = Vector3.Zero;

		_leftArm.Rotation = Vector3.Zero;
		_rightArm.Rotation = Vector3.Zero;
	}
}
