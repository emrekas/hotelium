using System;
using System.IO;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Hotelium.Infrastructure.Persistence
{
    public sealed class JsonBalanceConfigLoader : IGameConfigLoader
    {
        private readonly string _defaultConfigFilePath;

        public JsonBalanceConfigLoader(IStoragePaths storagePaths)
        {
            if (storagePaths == null)
            {
                throw new ArgumentNullException(nameof(storagePaths));
            }

            _defaultConfigFilePath = storagePaths.ConfigFilePath;
        }

        public JsonBalanceConfigLoader(string defaultConfigFilePath)
        {
            if (string.IsNullOrWhiteSpace(defaultConfigFilePath))
            {
                throw new ArgumentException("Default config file path must not be empty.", nameof(defaultConfigFilePath));
            }

            _defaultConfigFilePath = defaultConfigFilePath;
        }

        public ConfigLoadResult Load(string? overrideFilePath = null)
        {
            string sourcePath = string.IsNullOrWhiteSpace(overrideFilePath)
                ? _defaultConfigFilePath
                : overrideFilePath!;

            if (!File.Exists(sourcePath))
            {
                return ConfigLoadResult.Fail(sourcePath, $"Balance config file not found: '{sourcePath}'.");
            }

            try
            {
                string json = File.ReadAllText(sourcePath, HoteliumJsonSettings.Utf8NoBom);
                JObject root = HoteliumJsonSettings.ParseJObject(json);

                BalanceConfig config = BalanceConfig.CreateDefault();
                JsonSerializer serializer = JsonSerializer.Create(HoteliumJsonSettings.CreateSerializerSettings());
                using (JsonReader reader = root.CreateReader())
                {
                    serializer.Populate(reader, config);
                }

                DomainResult validation = config.Validate();
                if (!validation.IsSuccess)
                {
                    return ConfigLoadResult.Fail(
                        sourcePath,
                        $"Balance config validation failed ({validation.ErrorCode}): {validation.ErrorMessage}");
                }

                // Load sibling calendar.json offline snapshot if present; otherwise keep embedded defaults.
                string? dir = Path.GetDirectoryName(sourcePath);
                if (!string.IsNullOrEmpty(dir))
                {
                    string calendarPath = Path.Combine(dir, "calendar.json");
                    if (File.Exists(calendarPath))
                    {
                        try
                        {
                            string calJson = File.ReadAllText(calendarPath, HoteliumJsonSettings.Utf8NoBom);
                            JObject calRoot = HoteliumJsonSettings.ParseJObject(calJson);
                            CalendarConfig calendar = CalendarConfig.CreateDefault();
                            using (JsonReader calReader = calRoot.CreateReader())
                            {
                                serializer.Populate(calReader, calendar);
                            }

                            config.Calendar = calendar;
                        }
                        catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException)
                        {
                            config.Calendar = CalendarConfig.CreateDefault();
                        }
                    }
                }

                return ConfigLoadResult.Ok(config, sourcePath);
            }
            catch (JsonException ex)
            {
                return ConfigLoadResult.Fail(sourcePath, $"Invalid JSON in balance config: {ex.Message}");
            }
            catch (IOException ex)
            {
                return ConfigLoadResult.Fail(sourcePath, $"Failed to read balance config: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                return ConfigLoadResult.Fail(sourcePath, $"Access denied reading balance config: {ex.Message}");
            }
        }
    }
}
