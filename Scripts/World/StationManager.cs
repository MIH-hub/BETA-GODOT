using Godot;
using MinecraftClone.InventorySystem;

namespace MinecraftClone.WorldSystem;

/// <summary>
/// Централизованный менеджер симуляции станций (печей).
/// Хранит все активные печи мира в словаре и обновляет их одним
/// проходом в _Process, не создавая узлов Godot на каждую печь.
/// </summary>
public partial class StationManager : Node
{
    #region Поля

    private readonly System.Collections.Generic.Dictionary<Vector3I, FurnaceSystem> _furnaces = new();

    #endregion

    #region Методы жизненного цикла

    public override void _Process(double delta)
    {
        if (_furnaces.Count == 0)
            return;

        float dt = (float)delta;

        foreach (FurnaceSystem furnace in _furnaces.Values)
        {
            furnace.Tick(dt);
        }
    }

    #endregion

    #region Пользовательские методы

    /// <summary>
    /// Возвращает существующую печь для позиции блока или создаёт новую.
    /// </summary>
    public FurnaceSystem GetFurnace(Vector3I position)
    {
        if (!_furnaces.TryGetValue(position, out FurnaceSystem? furnace))
        {
            furnace = new FurnaceSystem();
            _furnaces[position] = furnace;
        }

        return furnace;
    }

    /// <summary>
    /// Удаляет печь из симуляции (например, когда блок печи сломан).
    /// Возвращает true, если печь существовала.
    /// </summary>
    public bool RemoveFurnace(Vector3I position)
    {
        return _furnaces.Remove(position);
    }

    /// <summary>
    /// Есть ли активная печь по указанной позиции.
    /// </summary>
    public bool HasFurnace(Vector3I position)
    {
        return _furnaces.ContainsKey(position);
    }

    #endregion
}
