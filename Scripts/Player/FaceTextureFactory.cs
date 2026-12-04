
using Godot;
using System.Collections.Generic;

namespace MinecraftClone;

public static class FaceTextureFactory
{
	private static readonly Dictionary<string, Texture2D> Cache = new();

	public static Texture2D LoadPlayerFace(int characterId)
	{
		string path =
			$"res://textures/players/face_{characterId}.png";

		return LoadOrCreate(
			path,
			characterId,
			false
		);
	}

	public static Texture2D LoadMobFace(
		int characterId,
		string mobType)
	{
		string path =
			$"res://textures/mobs/{characterId}/{mobType}_face.png";

		return LoadOrCreate(
			path,
			characterId,
			true
		);
	}

	private static Texture2D LoadOrCreate(
		string path,
		int characterId,
		bool isMob)
	{
		if (Cache.TryGetValue(path, out Texture2D cached))
			return cached;

		if (ResourceLoader.Exists(path))
		{
			Texture2D texture =
				ResourceLoader.Load<Texture2D>(path);

			if (texture != null)
			{
				Cache[path] = texture;
				return texture;
			}
		}

		GD.Print(
			$"[FaceTextureFactory] Missing texture: {path}. " +
            "Generating fallback."
		);

		Texture2D fallback = CreateFallback(
			characterId,
			isMob
		);

		Cache[path] = fallback;

		return fallback;
	}

	private static Texture2D CreateFallback(
		int characterId,
		bool isMob)
	{
		const int size = 64;

		Image image = Image.Create(
			size,
			size,
			false,
			Image.Format.Rgba8
		);

		Color skin;
		Color hair;
		Color eye;
		Color mouth;

		switch (characterId)
		{
			case 0:
				skin = new Color("#E7B58E");
				hair = new Color("#51321F");
				eye = new Color("#263D73");
				mouth = new Color("#9C3535");
				break;

			case 1:
				skin = new Color("#E0A77D");
				hair = new Color("#38251A");
				eye = new Color("#171717");
				mouth = new Color("#713B30");
				break;

			default:
				skin = new Color("#F0C5A3");
				hair = new Color("#D8B76C");
				eye = new Color("#493C32");
				mouth = new Color("#A34A48");
				break;
		}

		image.Fill(skin);

		// Волосы.
		for (int y = 0; y < 15; y++)
		{
			for (int x = 0; x < size; x++)
			{
				image.SetPixel(x, y, hair);
			}
		}

		// Брови.
		for (int x = 11; x < 25; x++)
		{
			image.SetPixel(x, 23, hair);
			image.SetPixel(x, 24, hair);

			image.SetPixel(39 + x - 11, 23, hair);
			image.SetPixel(39 + x - 11, 24, hair);
		}

		// Глаза.
		DrawRectangle(
			image,
			13, 27, 8, 8,
			eye
		);

		DrawRectangle(
			image,
			43, 27, 8, 8,
			eye
		);

		// Белые блики глаз.
		image.SetPixel(15, 28, Colors.White);
		image.SetPixel(45, 28, Colors.White);

		// Нос.
		DrawRectangle(
			image,
			29, 34, 6, 8,
			new Color("#C68F71")
		);

		// Рот.
		DrawRectangle(
			image,
			22, 49, 20, 3,
			mouth
		);

		// Дополнительная линия рта.
		DrawRectangle(
			image,
			25, 52, 14, 2,
			mouth.Darkened(0.2f)
		);

		// Уши.
		DrawRectangle(
			image,
			2, 28, 5, 14,
			skin.Darkened(0.08f)
		);

		DrawRectangle(
			image,
			57, 28, 5, 14,
			skin.Darkened(0.08f)
		);

		if (isMob)
		{
			// Небольшое отличие текстур мобов.
			DrawRectangle(
				image,
				0, 0, 64, 5,
				hair
			);
		}

		ImageTexture texture =
			ImageTexture.CreateFromImage(image);

		return texture;
	}

	private static void DrawRectangle(
		Image image,
		int x,
		int y,
		int width,
		int height,
		Color color)
	{
		int maxX = image.GetWidth();
		int maxY = image.GetHeight();

		for (int py = y; py < y + height; py++)
		{
			for (int px = x; px < x + width; px++)
			{
				if (px < 0 || px >= maxX ||
					py < 0 || py >= maxY)
					continue;

				image.SetPixel(px, py, color);
			}
		}
	}

	public static void ClearCache()
	{
		Cache.Clear();
	}
}
