using Godot;
using System.Collections.Generic;

namespace MinecraftClone;

/// <summary>
/// Автозагрузочный менеджер звука: кэш стримов, проигрывание звуков
/// игрока (2D) и мобов (3D). Все обращения к другим системам защищены
/// от NullReferenceException.
/// </summary>
public partial class AudioManager : Node
{
	#region Свойства

	public static AudioManager? Instance { get; private set; }

	#endregion

	#region Поля

	private readonly Dictionary<string, AudioStream?> _cache = new();

	private AudioStreamPlayer _playerAudio = null!;

	#endregion

	#region Методы жизненного цикла

	public override void _EnterTree()
	{
		if (Instance != null && Instance != this)
		{
			QueueFree();
			return;
		}

		Instance = this;
	}

	public override void _Ready()
	{
		_playerAudio = new AudioStreamPlayer
		{
			Name = "PlayerAudio",
			VolumeDb = -3.0f
		};

		AddChild(_playerAudio);
	}

	public override void _ExitTree()
	{
		if (Instance == this)
			Instance = null;
	}

	#endregion

	#region Пользовательские методы

	/// <summary>
	/// Безопасная загрузка аудио-ресурса с кэшированием.
	/// Кэшируются и отсутствующие файлы (null), чтобы не долбить
	/// файловую систему каждый раз при проигрывании.
	/// </summary>
	private AudioStream? LoadSafe(string path)
	{
		if (_cache.TryGetValue(path, out AudioStream? cached))
			return cached;

		if (!ResourceLoader.Exists(path))
		{
			_cache[path] = null;
			return null;
		}

		AudioStream? stream = ResourceLoader.Load<AudioStream>(path);

		if (stream == null)
			GD.PrintErr($"[AudioManager] Failed to load audio: {path}");

		_cache[path] = stream;

		return stream;
	}

	public void PlayPlayerSound(string path)
	{
		AudioStream? stream = LoadSafe(path);

		if (stream == null)
			return;

		if (_playerAudio == null || !IsInstanceValid(_playerAudio))
			return;

		_playerAudio.Stream = stream;
		_playerAudio.Play();
	}

	public void PlayPlayerHit()
	{
		PlayPlayerSound("res://audio/player/hit.ogg");
	}

	public void PlayBlockBreak()
	{
		PlayPlayerSound("res://audio/blocks/break.ogg");
	}

	public void PlayBlockPlace()
	{
		PlayPlayerSound("res://audio/blocks/place.ogg");
	}

	/// <summary>
	/// Проигрывание 3D-звука моба. Проверены null-ссылки на плеер,
	/// экземпляр GameManager и выбранного персонажа — раньше здесь
	/// происходил NullReferenceException до инициализации игры.
	/// </summary>
	public void PlayMobSound(AudioStreamPlayer3D? player, string mobType, string action)
	{
		if (player == null || !GodotObject.IsInstanceValid(player))
			return;

		// Безопасное получение ID персонажа: GameManager мог ещё не создаться.
		int characterId = 0;

		GameManager? gm = GameManager.Instance;

		if (gm != null)
			characterId = (int)gm.SelectedCharacter;

		string basePath = $"res://audio/mobs/{characterId}/{mobType}_{action}";

		AudioStream? stream = LoadSafe(basePath + ".ogg")
			?? LoadSafe(basePath + ".wav");

		if (stream == null)
			return;

		player.Stream = stream;
		player.Play();
	}

	public void ClearCache()
	{
		_cache.Clear();
	}

	#endregion
}
