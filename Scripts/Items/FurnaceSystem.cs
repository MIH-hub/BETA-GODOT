using System;
using System.Collections.Generic;

namespace MinecraftClone.InventorySystem;

/// <summary>
/// Симуляция одной печи. Чистый C# класс (POCO) без наследования от Node:
/// экземпляры не создают узлов в дереве сцены, обновление выполняется
/// централизованно через <see cref="WorldSystem.StationManager"/>.
/// </summary>
public sealed class FurnaceSystem
{
    #region Константы

    public const float SmeltDuration = 8f;

    #endregion

    #region Поля

    private static readonly Dictionary<ItemType, ItemType> Recipes = new()
    {
        [ItemType.IronOre] = ItemType.IronIngot,
        [ItemType.RawPork] = ItemType.CookedPork,
        [ItemType.RawBeef] = ItemType.CookedBeef,
        [ItemType.RawMutton] = ItemType.CookedMutton
    };

    private bool _dirty;
    private bool _wasSmelting;

    #endregion

    #region Свойства

    public ItemStack Input { get; } = new();
    public ItemStack Fuel { get; } = new();
    public ItemStack Output { get; } = new();

    public float Progress { get; private set; }
    public float FuelRemaining { get; private set; }

    /// <summary>
    /// Вызывается только при реальном изменении состояния печи
    /// (в отличие от прежней версии, где событие генерировалось каждый кадр).
    /// </summary>
    public event Action? Changed;

    #endregion

    #region Пользовательские методы

    /// <summary>
    /// Шаг симуляции. Вызывается один раз за кадр из StationManager.
    /// </summary>
    public void Tick(float dt)
    {
        if (FuelRemaining > 0)
            FuelRemaining = Math.Max(0f, FuelRemaining - dt);

        bool canSmelt = CanSmelt();

        if (canSmelt && FuelRemaining <= 0f)
            ConsumeFuel();

        if (canSmelt && FuelRemaining > 0f)
        {
            Progress += dt;

            if (Progress >= SmeltDuration)
            {
                Progress = 0f;
                CompleteSmelting();
            }

            _wasSmelting = true;
            MarkDirty(); // прогресс меняется непрерывно — UI нужен обновление
        }
        else
        {
            if (Progress > 0f)
            {
                Progress = Math.Max(0f, Progress - dt * 0.5f);
                MarkDirty();
            }

            // Одно финальное уведомление в момент остановки плавки.
            if (_wasSmelting)
            {
                _wasSmelting = false;
                MarkDirty();
            }
        }

        FlushChanges();
    }

    public bool PutInput(ItemType item, int amount = 1)
    {
        return PutIntoSlot(Input, item, amount);
    }

    public bool PutFuel(ItemType item, int amount = 1)
    {
        if (item is not (
            ItemType.Coal or
            ItemType.Wood or
            ItemType.Planks or
            ItemType.Stick))
        {
            return false;
        }

        return PutIntoSlot(Fuel, item, amount);
    }

    public bool TakeOutput(Inventory inventory)
    {
        if (Output.IsEmpty)
            return false;

        int amount = Output.Count;

        // Не забираем предметы, если они не помещаются в инвентарь.
        if (!inventory.CanAdd(Output.Item, amount))
            return false;

        inventory.AddItem(Output.Item, amount);
        Output.Clear();

        MarkDirty();
        FlushChanges();
        return true;
    }

    private bool CanSmelt()
    {
        if (Input.IsEmpty)
            return false;

        if (!Recipes.TryGetValue(Input.Item, out ItemType result))
            return false;

        return Output.IsEmpty ||
               (Output.Item == result && Output.Count < ItemStack.MaxStack);
    }

    private void ConsumeFuel()
    {
        if (Fuel.IsEmpty)
            return;

        float burnTime = Fuel.Item switch
        {
            ItemType.Coal => 80f,
            ItemType.Wood => 15f,
            ItemType.Planks => 15f,
            ItemType.Stick => 5f,
            _ => 0f
        };

        if (burnTime <= 0f)
            return;

        Fuel.Count--;

        if (Fuel.Count <= 0)
            Fuel.Clear();

        FuelRemaining = burnTime;
        MarkDirty();
    }

    private void CompleteSmelting()
    {
        if (!CanSmelt())
            return;

        ItemType result = Recipes[Input.Item];

        Input.Count--;

        if (Input.Count <= 0)
            Input.Clear();

        if (Output.IsEmpty)
            Output.Item = result;

        Output.Count++;

        MarkDirty();
    }

    private bool PutIntoSlot(ItemStack slot, ItemType item, int amount)
    {
        if (amount <= 0 || item == ItemType.None)
            return false;

        if (!slot.IsEmpty && slot.Item != item)
            return false;

        if (slot.Count + amount > ItemStack.MaxStack)
            return false;

        if (slot.IsEmpty)
            slot.Item = item;

        slot.Count += amount;

        MarkDirty();
        FlushChanges();
        return true;
    }

    private void MarkDirty()
    {
        _dirty = true;
    }

    private void FlushChanges()
    {
        if (!_dirty)
            return;

        _dirty = false;
        Changed?.Invoke();
    }

    #endregion
}
