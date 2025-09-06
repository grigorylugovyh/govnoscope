// See https://aka.ms/new-console-template for more information

using Govnoscope.Model.Settings.Entities;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

var settings = configuration.Get<SettingsModel>();

