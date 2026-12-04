using Godot;

namespace MinecraftClone.InventorySystem;

/// <summary>
/// Выпавший в мире предмет: вращается и «дышит», подбирается
/// игроком через Area3D при соприкосновении.
/// </summary>
public partial class DroppedItem : Area3D
{
    #region Поля

    private ItemStack _stack = new();
    private MeshInstance3D _mesh = null!;
    private StandardMaterial3D _material = null!;
    private float _bobTime;
    private bool _collected;

    #endregion

    #region Методы жизненного цикла

    public override void _Ready()
    {
		        // Дроп не участвует в физике как препятствие, только детектирует тела.
		        CollisionLayer = 0;
		        CollisionMask = 0;
		        Monitoring = true;
		        Monitorable = true;

		        _material = new StandardMaterial3D
		        {
			            AlbedoColor = ItemRegistry.GetColor(_stack.Item),
			            Roughness = 1.0f
			        };

		        _mesh = new MeshInstance3D
		        {
			            Name = "DropMesh",
			            Mesh = new BoxMesh { Size = new Vector3(0.25f, 0.25f, 0.25f) },
			            MaterialOverride = _material
			        };

		        AddChild(_mesh);

		        AddChild(new CollisionShape3D
		        {
			            Name = "PickupShape",
			            Shape = new SphereShape3D { Radius = 0.45f }
			        });

		        BodyEntered += OnBodyEntered;
		    }

	    public override void _Process(double delta)
	    {
		        if (_mesh == null || !IsInstanceValid(_mesh))
		            return;

		        _bobTime += (float)delta;

		        _mesh.RotationDegrees = new Vector3(0f, _bobTime * 90.0, 0f);
		        _mesh.Position = new Vector3(
		            0f,
		            0.15f + Mathf.Sin(_bobTime * 3.0f) * 0.06f,
		            0f);
		    }

	    public override void _ExitTree()
	    {
		        BodyEntered -= OnBodyEntered;
		    }

	    #endregion

	    #region Пользовательские методы

	    /// <summary>
	    /// Должен вызываться до AddChild (до _Ready), чтобы материал
	    /// получил правильный цвет предмета.
	    /// </summary>
	    public void Initialize(ItemType item, int count)
	    {
		        _stack = new ItemStack(item, count);
		    }

	    private void OnBodyEntered(Node3D body)
	    {
		        if (_collected)
		            return;

		        if (body is not Player.PlayerController player)
		            return;

		        Inventory? inventory = player.Inventory;

		        if (inventory == null || !IsInstanceValid(inventory))
		            return;

		        // Если инвентарь полон — предмет остаётся лежать в мире.
		        if (!inventory.AddItem(_stack.Item, _stack.Count))
		            return;

		        _collected = true;
		        QueueFree();
		    }

	    #endregion
}
