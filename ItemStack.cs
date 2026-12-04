
namespace MinecraftClone.InventorySystem;

public sealed class ItemStack
{
	public ItemType Item { get; set; }
	public int Count { get; set; }

	public const int MaxStack = 64;

	public bool IsEmpty => Item == ItemType.None || Count <= 0;

	public ItemStack(ItemType item = ItemType.None, int count = 0)
	{
		Item = item;
		Count = count;

		if (count <= 0)
		{
			Item = ItemType.None;
			Count = 0;
		}
	}

	public ItemStack Clone()
	{
		return new ItemStack(Item, Count);
	}

	public void Clear()
	{
		Item = ItemType.None;
		Count = 0;
	}
}
