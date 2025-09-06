using Govnoscope.Model.Settings.Entities;

namespace Govnoscope.Model.Settings.Providers;

public interface ITelegramSettingsProvider
{
    string BotToken { get; }
}

public sealed class TelegramSettingsProvider(SettingsModel settings) : ITelegramSettingsProvider
{
    public string BotToken => settings.Telegram.BotToken;
}