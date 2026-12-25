using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Storage;
using System;
using ExceptionHelper = SteelsFab.Data.CommonHelpers.ExceptionHelper;
using ProtoBuf;
using SteelsFab.Data.Storage;

namespace SteelsFab.Simulator.Core
{
    [ProtoContract]
    internal sealed class SimulationPlaybackPreferences
    {
        private static string Path => UserSettingsPaths.LegacyConfiguration(SettingsProfile.Simulator);

        [ProtoMember(1)]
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
