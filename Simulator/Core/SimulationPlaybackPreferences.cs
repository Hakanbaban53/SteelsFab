using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Storage;
using System;
using ExceptionHelper = SteelsCAM.Data.CommonHelpers.ExceptionHelper;
using ProtoBuf;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Simulator.Core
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
