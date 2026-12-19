using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class ProjectReorganizer
{
    private const string ReorganizeMenuPath = "Tools/Emoji Shooter/Reorganize Resources";
    private const string SetUpMenuPath = "Tools/Emoji Shooter/Set Up Project";

    private const string ResourcesPath = "Assets/Resources";
    private const string ArtPath = ResourcesPath + "/Art";
    private const string PrefabsPath = ResourcesPath + "/Prefabs";
    private const string LegacyPrefabsPath = PrefabsPath + "/Legacy";
    private const string ProjectilePrefabsPath = PrefabsPath + "/Projectiles";
    private const string PrefabExtension = ".prefab";
    private const string LegacySuffix = " Old";
    private const string AnyAssetFilter = "t:Object";
    private const string MetaExtension = ".meta";
    private const char FolderSeparator = '/';
    private const char HiddenFilePrefix = '.';

    private static readonly FolderMove[] FolderMoves =
    {
        new FolderMove(ArtPath + "/Materials/EmojiShooter", ResourcesPath + "/Materials/Emoji Shooter"),
        new FolderMove(ArtPath, ResourcesPath),
    };

    private static readonly FileMove[] FileMoves =
    {
        new FileMove(PrefabsPath + "/Player Projectile.prefab", ProjectilePrefabsPath + "/Player Projectile.prefab"),
        new FileMove(PrefabsPath + "/Enemy Projectile.prefab", ProjectilePrefabsPath + "/Enemy Projectile.prefab"),
        new FileMove(PrefabsPath + "/Weapon.prefab", LegacyPrefabsPath + "/Weapon" + LegacySuffix + PrefabExtension),
    };

    [MenuItem(SetUpMenuPath, priority = 0)]
    private static void SetUp()
    {
        Reorganize();
        bool isHudReady = HudBuilder.PrepareAssets();
        AudioBuilder.PrepareAssets();
        CharacterPrefabBuilder.Build();

        if (isHudReady)
        {
            HudBuilder.BuildPrefab();
        }
    }

    [MenuItem(ReorganizeMenuPath, priority = 1)]
    public static void Reorganize()
    {
        List<string> report = new List<string>();

        foreach (FolderMove folderMove in FolderMoves)
        {
            MoveFolderContents(folderMove.From, folderMove.To, report);
        }

        foreach (FileMove fileMove in FileMoves)
        {
            TryMove(fileMove.From, fileMove.To, report);
        }

        DeleteEmptyFolders(ArtPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Moved assets: {report.Count}\n{string.Join("\n", report)}");
    }

    private static void MoveFolderContents(string from, string to, List<string> report)
    {
        if (AssetDatabase.IsValidFolder(from) == false)
        {
            return;
        }

        string[] paths = AssetDatabase.FindAssets(AnyAssetFilter, new[] { from })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .Where(path => AssetDatabase.IsValidFolder(path) == false)
            .ToArray();

        foreach (string path in paths)
        {
            string target = to + path.Substring(from.Length);

            if (from == ArtPath && path.EndsWith(PrefabExtension))
            {
                target = $"{LegacyPrefabsPath}/{Path.GetFileNameWithoutExtension(path)}{LegacySuffix}{PrefabExtension}";
            }

            TryMove(path, target, report);
        }
    }

    private static void TryMove(string from, string to, List<string> report)
    {
        if (File.Exists(from) == false || from == to)
        {
            return;
        }

        if (File.Exists(to))
        {
            Debug.LogWarning($"Skipped {from}: {to} already exists");
            return;
        }

        CreateFolders(Path.GetDirectoryName(to).Replace('\\', FolderSeparator));
        string error = AssetDatabase.MoveAsset(from, to);

        if (string.IsNullOrEmpty(error))
        {
            report.Add($"{from} -> {to}");
        }
        else
        {
            Debug.LogWarning(error);
        }
    }

    private static void CreateFolders(string path)
    {
        string[] parts = path.Split(FolderSeparator);
        string current = parts[0];

        for (int partIndex = 1; partIndex < parts.Length; partIndex++)
        {
            string next = current + FolderSeparator + parts[partIndex];

            if (AssetDatabase.IsValidFolder(next) == false)
            {
                AssetDatabase.CreateFolder(current, parts[partIndex]);
            }

            current = next;
        }
    }

    private static void DeleteEmptyFolders(string path)
    {
        if (AssetDatabase.IsValidFolder(path) == false)
        {
            return;
        }

        foreach (string subFolder in AssetDatabase.GetSubFolders(path))
        {
            DeleteEmptyFolders(subFolder);
        }

        bool hasFiles = Directory.GetFiles(path)
            .Select(Path.GetFileName)
            .Any(name => name.EndsWith(MetaExtension) == false && name[0] != HiddenFilePrefix);

        if (hasFiles == false && AssetDatabase.GetSubFolders(path).Length == 0)
        {
            AssetDatabase.DeleteAsset(path);
        }
    }

    private readonly struct FolderMove
    {
        public readonly string From;
        public readonly string To;

        public FolderMove(string from, string to)
        {
            From = from;
            To = to;
        }
    }

    private readonly struct FileMove
    {
        public readonly string From;
        public readonly string To;

        public FileMove(string from, string to)
        {
            From = from;
            To = to;
        }
    }
}
