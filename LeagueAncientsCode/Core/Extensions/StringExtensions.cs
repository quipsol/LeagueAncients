using Godot;
using LeagueAncients.Logging;

namespace LeagueAncients.Core.Extensions;

//Mostly utilities to get asset paths.
public static class StringExtensions
{
    public static string ImagePath(this string path)
    {
        return Path.Join(MainFile.RES_PATH, "images", path);
    }

    public static string CardImagePath(this string path)
    {
        path = Path.Join(MainFile.RES_PATH, "images", "card_portraits", path);
        if (ResourceLoader.Exists(path)) return path;

        ModLog.Info("Could not find card image path: " + path);
        return Path.Join(MainFile.RES_PATH, "images", "card_portraits", "card.png");
    }

    public static string BigCardImagePath(this string path)
    {
        path = Path.Join(MainFile.RES_PATH, "images", "card_portraits", "big", path);
        if (ResourceLoader.Exists(path)) return path;

        ModLog.Info("Could not find big card image path: " + path);
        return Path.Join(MainFile.RES_PATH, "images", "card_portraits", "big", "card.png");
    }

    public static string PowerImagePath(this string path)
    {
        path = Path.Join(MainFile.RES_PATH, "images", "powers", path);
        if (ResourceLoader.Exists(path)) return path;

        ModLog.Info("Could not find power image path: " + path);
        return Path.Join(MainFile.RES_PATH, "images", "powers", "power.png");
    }

    public static string BigPowerImagePath(this string path)
    {
        path = Path.Join(MainFile.RES_PATH, "images", "powers", "big", path);
        if (ResourceLoader.Exists(path)) return path;

        ModLog.Info("Could not find big power image path: " + path);
        return Path.Join(MainFile.RES_PATH, "images", "powers", "big", "power.png");
    }

    public static string RelicImagePath(this string path)
    {
        path = Path.Join(MainFile.RES_PATH, "images", "relics", path);
        if (ResourceLoader.Exists(path)) return path;

        ModLog.Info("Could not find relic image path: " + path, LogTopic.Visual | LogTopic.Model);
        return Path.Join(MainFile.RES_PATH, "images", "relics", "relic.png");
    }

    public static string BigRelicImagePath(this string path)
    {
        path = Path.Join(MainFile.RES_PATH, "images", "relics", "big", path);
        if (ResourceLoader.Exists(path)) return path;

        ModLog.Info("Could not find big relic image path: " + path);
        return Path.Join(MainFile.RES_PATH, "images", "relics", "big", "relic.png");
    }

    public static string CharacterUiPath(this string path)
    {
        return Path.Join(MainFile.RES_PATH, "images", "charui", path);
    }
}