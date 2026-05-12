using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using FluentResults;
using GameCollector.StoreHandlers.Steam.Models;
using JetBrains.Annotations;
using NexusMods.Paths;
using ValveKeyValue;

namespace GameCollector.StoreHandlers.Steam.Services;

/// <summary>
/// Writer for <see cref="LocalUserConfig"/>.
/// </summary>
/// <seealso cref="LocalUserConfigParser"/>
[PublicAPI]
public static class LocalUserConfigWriter
{
    /// <summary>
    /// Saves the local user config to file.
    /// </summary>
    public static Result Write(LocalUserConfig config, AbsolutePath outputPath)
    {
        var values = KVObject.ListCollection();

        var appDataObjects = config.LocalAppData.Select(x =>
        {
            var (appId, data) = x;

            var innerValues = KVObject.ListCollection();
            innerValues.AddValue("LastPlayed", data.LastPlayed.ToUnixTimeSeconds(), default);
            innerValues.AddValue("Playtime", (int)data.Playtime.TotalMinutes, default);
            innerValues.AddValue("LaunchOptions", data.LaunchOptions, string.Empty);

            return new KeyValuePair<string, KVObject>(appId.Value.ToString(CultureInfo.InvariantCulture), innerValues);
        });

        var apps = KVObject.ListCollection(appDataObjects);
        var steam = KVObject.ListCollection();
        steam.Add("apps", apps);

        var valve = KVObject.ListCollection();
        valve.Add("Steam", steam);

        var software = KVObject.ListCollection();
        software.Add("Valve", valve);
        values.Add("Software", software);

        var systemObjects = KVObject.ListCollection();
        systemObjects.AddValue("InGameOverlayScreenshotSaveUncompressedPath", config.InGameOverlayScreenshotSaveUncompressedPath?.ToString() ?? string.Empty, string.Empty);

        var webStorage = KVObject.ListCollection();
        webStorage.Add("system", systemObjects);
        values.Add("WebStorage", webStorage);

        try
        {
            var serializer = KVSerializer.Create(KVSerializationFormat.KeyValues1Text);
            using var stream = outputPath.Open(FileMode.Create, FileAccess.ReadWrite, FileShare.None);
            serializer.Serialize(stream, values, "UserLocalConfigStore", KVSerializerOptions.DefaultOptions);
        }
        catch (Exception e)
        {
            return Result.Fail(
                new ExceptionalError("Exception while writing the local user config to file!", e)
                    .WithMetadata("Path", outputPath)
            );
        }

        return Result.Ok();
    }
}
