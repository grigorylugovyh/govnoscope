namespace Govnoscope.Model.Settings.Entities;

public sealed class SettingsModel
{
    public DatabaseSettingsModel Database { get; set; }
    public TelegramSettingsModel Telegram { get; set; }
}