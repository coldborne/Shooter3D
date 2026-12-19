using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public static class AudioBuilder
{
    public const string MusicGroup = "Music";
    public const string WeaponsGroup = "Weapons";
    public const string ImpactsGroup = "Impacts";
    public const string FootstepsGroup = "Footsteps";
    public const string CharactersGroup = "Characters";
    public const string UiGroup = "UI";

    public const string MusicPath = AudioPath + "/Music/Emoji Rush.ogg";
    public const string DefeatPath = AudioPath + "/Music/Defeat.wav";
    public const string ReloadPath = AudioPath + "/Weapons/Reload.wav";
    public const string SurfaceHitPath = AudioPath + "/Weapons/Surface Hit.wav";
    public const string PlayerHurtPath = AudioPath + "/Characters/Player Hurt.wav";
    public const string EnemyDefeatedPath = AudioPath + "/Characters/Enemy Defeated.wav";
    public const string EmotionSwitchPath = AudioPath + "/UI/Emotion Switch.wav";

    private const string AudioPath = "Assets/Resources/Audio";
    private const string MixerPath = AudioPath + "/Main.mixer";
    private const string EmotionsPath = AudioPath + "/Emotions";
    private const string FootstepsPath = AudioPath + "/Footsteps";
    private const string MusicFolder = AudioPath + "/Music";
    private const int FootstepCount = 6;
    private const float MinDistance = 2f;
    private const float MusicQuality = 0.7f;

    public static void PrepareAssets()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { AudioPath }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (AssetImporter.GetAtPath(path) is AudioImporter importer)
            {
                Configure(importer, path.StartsWith(MusicFolder) && path.EndsWith(".ogg"));
            }
        }
    }

    public static AudioClip LoadClip(string path)
    {
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);

        if (clip == null)
        {
            Debug.LogError($"Audio clip not found: {path}");
        }

        return clip;
    }

    public static AudioClip LoadEmotionClip(string emotionName, string kind)
    {
        return LoadClip($"{EmotionsPath}/{emotionName} {kind}.wav");
    }

    public static AudioClip[] LoadFootsteps()
    {
        return Enumerable.Range(1, FootstepCount)
            .Select(index => LoadClip($"{FootstepsPath}/Step {index}.wav"))
            .ToArray();
    }

    public static AudioSource AddSource(GameObject target, string groupName, bool isSpatial, float maxDistance = 30f)
    {
        AudioSource source = target.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.outputAudioMixerGroup = FindGroup(groupName);
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = MinDistance;
        source.maxDistance = maxDistance;
        source.spatialBlend = isSpatial ? 1f : 0f;
        return source;
    }

    private static AudioMixerGroup FindGroup(string groupName)
    {
        AudioMixer mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);

        if (mixer == null)
        {
            Debug.LogError($"Audio mixer not found: {MixerPath}");
            return null;
        }

        AudioMixerGroup group = mixer.FindMatchingGroups(groupName).FirstOrDefault(candidate => candidate.name == groupName);

        if (group == null)
        {
            Debug.LogError($"Mixer group {groupName} not found in {MixerPath}");
        }

        return group;
    }

    private static void Configure(AudioImporter importer, bool isMusic)
    {
        AudioImporterSampleSettings settings = importer.defaultSampleSettings;

        if (isMusic)
        {
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = MusicQuality;
        }
        else
        {
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.ADPCM;
        }

        importer.defaultSampleSettings = settings;
        importer.SaveAndReimport();
    }
}
