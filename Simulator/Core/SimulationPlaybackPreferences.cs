using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Storage;
using System;
using ExceptionHelper = SteelsFab.Data.CommonHelpers.ExceptionHelper;
using SteelsFab.Data.Storage;

namespace SteelsFab.Simulator.Core
{
    internal sealed class SimulationPlaybackPreferences
    {
        static SimulationPlaybackPreferences()
        {
            ConfigurationOverrides.Register(() => new SimulationPlaybackPreferences(),
                new ConfigurationSettingMember(1, nameof(IsMute), typeof(bool),
                    value => ((SimulationPlaybackPreferences)value).IsMute,
                    (value, setting) => ((SimulationPlaybackPreferences)value).IsMute = (bool)(setting
                        ?? throw new System.IO.InvalidDataException("IsMute cannot be null."))));
        }

        private static string Path => UserSettingsPaths.LegacyConfiguration(SettingsProfile.Simulator);

        internal bool IsMute { get; set; }

        internal static SimulationPlaybackPreferences Load(bool applicationMute)
        {
            try
            {
                return ConfigurationOverrides.Load(Path, () => new SimulationPlaybackPreferences { IsMute = applicationMute });
            }
            catch (Exception error) when (Configuration.IsSettingsStorageException(error))
            {
                ExceptionHelper.LogError(error);
                return new SimulationPlaybackPreferences { IsMute = applicationMute };
            }
        }

        internal void Save(bool applicationMute)
        {
            try
            {
                ConfigurationOverrides.Save(Path, this, new SimulationPlaybackPreferences { IsMute = applicationMute });
            }
            catch (Exception error) when (Configuration.IsSettingsStorageException(error))
            {
                ExceptionHelper.LogError(error);
            }
        }
    }
}
