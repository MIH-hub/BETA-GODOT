
using Godot;
using System.Collections.Generic;

namespace MinecraftClone;

public partial class AudioManager : Node
{
	public static AudioManager Instance { get; private set; }

	private readonly Dictionary<string, AudioStream> _cache = new();

	private AudioStreamPlayer _playerAudio;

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

	private AudioStream LoadSafe(string path)
	{
		if (_cache.TryGetValue(path, out AudioStream cached))
			return cached;

		if (!ResourceLoader.Exists(path))
		{
			GD.Print($"[AudioManager] Missing audio: {path}");
			return null;
		}

		AudioStream stream =
			ResourceLoader.Load<AudioStream>(path);

		if (stream == null)
		{
			GD.PrintErr(
				$"[AudioManager] Failed to load audio: {path}"
			);

			return null;
		}

		_cache[path] = stream;

		return stream;
	}

	public void PlayPlayerSound(string path)
	{
		AudioStream stream = LoadSafe(path);

		if (stream == null)
		{
			GD.Print($"[AudioManager] Playing sound: {path}");
			return;
		}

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

	public void PlayMobSound(
		AudioStreamPlayer3D player,
		string mobType,
		string action)
	{
		if (player == null)
			return;

		int characterId =
			(int)GameManager.Instance.SelectedCharacter;

		string basePath =
			$"res://audio/mobs/{characterId}/{mobType}_{action}";

		AudioStream stream =
			LoadSafe(basePath + ".ogg");

		if (stream == null)
		{
			stream = LoadSafe(basePath + ".wav");
		}

		if (stream == null)
		{
			GD.Print(
				$"[AudioManager] Playing sound: {basePath}"
			);

			return;
		}

		player.Stream = stream;
		player.Play();
	}

	public void ClearCache()
	{
		_cache.Clear();
	}

	public override void _ExitTree()
	{
		if (Instance == this)
			Instance = null;
	}
}
