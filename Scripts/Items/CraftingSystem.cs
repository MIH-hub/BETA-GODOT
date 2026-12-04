
using System.Collections.Generic;

namespace MinecraftClone.InventorySystem;

public sealed class CraftingRecipe
{
	public ItemType[,] Pattern { get; }
	public ItemType Result { get; }
	public int ResultCount { get; }

	public int Width => Pattern.GetLength(1);
	public int Height => Pattern.GetLength(0);

	public CraftingRecipe(
		ItemType[,] pattern,
		ItemType result,
		int resultCount = 1)
	{
		Pattern = pattern;
		Result = result;
		ResultCount = resultCount;
	}
}

public static class CraftingSystem
{
	private static readonly List<CraftingRecipe> Recipes = new()
	{
		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.Wood }
			},
			ItemType.Planks,
			4
		),

		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.Planks },
				{ ItemType.Planks }
			},
			ItemType.Stick,
			4
		),

		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.Planks, ItemType.Planks },
				{ ItemType.Planks, ItemType.Planks }
			},
			ItemType.CraftingTable
		),

		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.Stone, ItemType.Stone, ItemType.Stone },
				{ ItemType.Stone, ItemType.None, ItemType.Stone },
				{ ItemType.Stone, ItemType.Stone, ItemType.Stone }
			},
			ItemType.Furnace
		),

		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.Planks, ItemType.Planks, ItemType.Planks },
				{ ItemType.None, ItemType.Stick, ItemType.None },
				{ ItemType.None, ItemType.Stick, ItemType.None }
			},
			ItemType.WoodenPickaxe
		),

		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.Stone, ItemType.Stone, ItemType.Stone },
				{ ItemType.None, ItemType.Stick, ItemType.None },
				{ ItemType.None, ItemType.Stick, ItemType.None }
			},
			ItemType.StonePickaxe
		),

		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.IronIngot, ItemType.IronIngot, ItemType.IronIngot },
				{ ItemType.None, ItemType.Stick, ItemType.None },
				{ ItemType.None, ItemType.Stick, ItemType.None }
			},
			ItemType.IronPickaxe
		),

		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.Planks },
				{ ItemType.Planks },
				{ ItemType.Stick }
			},
			ItemType.WoodenSword
		),

		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.Stone },
				{ ItemType.Stone },
				{ ItemType.Stick }
			},
			ItemType.StoneSword
		),

		new CraftingRecipe(
			new ItemType[,]
			{
				{ ItemType.IronIngot },
				{ ItemType.IronIngot },
				{ ItemType.Stick }
			},
			ItemType.IronSword
		)
	};

	public static CraftingRecipe? FindRecipe(
		ItemStack[] grid,
		int width,
		int height)
	{
		if (grid.Length != width * height)
			return null;

		foreach (CraftingRecipe recipe in Recipes)
		{
			if (recipe.Width > width || recipe.Height > height)
				continue;

			for (int offsetY = 0; offsetY <= height - recipe.Height; offsetY++)
			{
				for (int offsetX = 0; offsetX <= width - recipe.Width; offsetX++)
				{
					if (Matches(
						recipe,
						grid,
						width,
						height,
						offsetX,
						offsetY))
					{
						return recipe;
					}
				}
			}
		}

		return null;
	}

	private static bool Matches(
		CraftingRecipe recipe,
		ItemStack[] grid,
		int gridWidth,
		int gridHeight,
		int offsetX,
		int offsetY)
	{
		for (int y = 0; y < gridHeight; y++)
		{
			for (int x = 0; x < gridWidth; x++)
			{
				int localX = x - offsetX;
				int localY = y - offsetY;

				ItemType expected = ItemType.None;

				if (localX >= 0 &&
					localY >= 0 &&
					localX < recipe.Width &&
					localY < recipe.Height)
				{
					expected = recipe.Pattern[localY, localX];
				}

				ItemType actual = grid[y * gridWidth + x].Item;

				if (actual != expected)
					return false;
			}
		}

		return true;
	}

	public static bool TryCraft(
		Inventory inventory,
		ItemStack[] grid,
		int width,
		int height)
	{
		CraftingRecipe? recipe = FindRecipe(grid, width, height);

		if (recipe == null)
			return false;

		// Сначала проверяем возможность добавить результат.
		// AddItem выполняется после расходования ингредиентов.
		for (int i = 0; i < grid.Length; i++)
		{
			if (!grid[i].IsEmpty)
			{
				inventory.AddItem(recipe.Result, recipe.ResultCount);
				ConsumeOneFromGrid(grid);
				return true;
			}
		}

		return false;
	}

	private static void ConsumeOneFromGrid(ItemStack[] grid)
	{
		foreach (ItemStack stack in grid)
		{
			if (stack.IsEmpty)
				continue;

			stack.Count--;

			if (stack.Count <= 0)
				stack.Clear();
		}
	}
}
