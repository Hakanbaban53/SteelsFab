using System;
using System.Collections.Generic;
using System.IO;
using SteelsCAM.CadCam.Command;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam
{
    public sealed partial class Configuration
    {
        internal static void CommitJobSettings(CommonEnums.eApplicationMode mode, Configuration draft)
        {
            bool pipe = mode == CommonEnums.eApplicationMode.PipeCam;
            if (!(draft.mSheetWidth > 0 && draft.mSheetWidth < double.PositiveInfinity &&
                  draft.mSheetHeight > 0 && draft.mSheetHeight < double.PositiveInfinity) ||
                (pipe && !(draft.PipeDiameter > 0 && draft.PipeDiameter < double.PositiveInfinity)))
            {
                throw new FormatException("The job dimensions must be positive finite numbers.");
            }
            string path = pipe ? PipeConfigurationFileName : CAMConfigurationFileName;
            Func<Configuration> defaults = pipe ? CreatePipeDefaults : CreateCamDefaults;
            Configuration active = GetConfiguration();
            if (!pipe && draft.MeasurementUnit == active.MeasurementUnit)
            {
                draft.RefreshCamJobFromCatalog();
            }
            Configuration profile = InitializeLoadedSettings(ConfigurationOverrides.Load(path, defaults));
            ConfigurationOverrides.TrackDraft(path, pipe ? GetPipeConfiguration() : GetCAMConfiguration(), profile);
            if (profile.MeasurementUnit == active.MeasurementUnit)
            {
                ConfigurationOverrides.ApplySessionValues(path, profile, defaults(), () => CopyOld(active, profile));
            }
            CopyOld(draft, profile);
            ConfigurationOverrides.Save(path, profile, defaults());

            ConfigurationOverrides.ApplySessionValues(ConfigurationFileName, active, CreateApplicationDefaults(),
                () => CopyOld(draft, active));
            active.ActivateMeasurementContext();
            if (pipe)
            {
                objPipeConfiguration = profile;
            }
            else
            {
                objCAMConfiguration = profile;
            }
        }

        internal static void CommitApplicationSettings(Configuration draft)
        {
            Configuration active = GetConfiguration();
            ConfigurationOverrides.TrackDraft(ConfigurationFileName, active, draft);
            ConfigurationOverrides.Save(ConfigurationFileName, draft, CreateApplicationDefaults());
            objConfiguration = draft;
            draft.ActivateMeasurementContext();
        }

        public static bool TryCommitJobSettings(CommonEnums.eApplicationMode mode, Configuration draft)
        {
            return TryCommitSettings(() => CommitJobSettings(mode, draft));
        }

        internal static bool TryCommitSettings(Action save)
        {
            try
            {
                save();
                return true;
            }
            catch (Exception error) when (IsSettingsStorageException(error) || error is ArgumentException)
            {
                ExceptionHelper.LogError(error);
                string message = GetConfiguration().CurrentLanguage == CommonEnums.eLanguare.Turkey
                    ? "Ayarlar kaydedilemedi. Girilen değerleri ve profil dosyasına erişimi kontrol edin."
                    : "Settings could not be saved. Check the entered values and access to the profile file.";
                _ = Common.ShowMessage(message, CommonFunction.GetUIMessage("ERROR"),
                    MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return false;
            }
        }

        internal sealed class PreferenceSession
        {
            private Configuration baseline;
            private readonly string path;
            private readonly Func<Configuration> defaults;
            private readonly Func<Configuration>? getModeProfile;

            public PreferenceSession(CommonEnums.eApplicationMode mode = CommonEnums.eApplicationMode.CAD)
            {
                switch (mode)
                {
                    case CommonEnums.eApplicationMode.CAM:
                        path = CAMConfigurationFileName;
                        defaults = CreateCamDefaults;
                        getModeProfile = GetCAMConfiguration;
                        break;
                    case CommonEnums.eApplicationMode.PipeCam:
                        path = PipeConfigurationFileName;
                        defaults = CreatePipeDefaults;
                        getModeProfile = GetPipeConfiguration;
                        break;
                    case CommonEnums.eApplicationMode.CAD:
                    case CommonEnums.eApplicationMode.PipeCad:
                    default:
                        path = ConfigurationFileName;
                        defaults = CreateApplicationDefaults;
                        break;
                }
                baseline = LoadPreferences();
            }

            private Configuration LoadPreferences()
            {
                Configuration preferences = ConfigurationOverrides.Load(path, defaults);
                preferences.PdfExportSettings ??= PdfExportSettings.GetDefaultPdfExportSettings();
                preferences.ExcelExportSettings ??= PdfExportSettings.GetDefaultPdfExportSettings();
                preferences.SnapPointSettings ??= new SnapPointSettings(true);
                return preferences;
            }

            public T Default<T>(Func<Configuration, T> read)
            {
                Configuration defaults = CreateApplicationDefaults();
                ApplyUnit(defaults, baseline.MeasurementUnit);
                return read(defaults);
            }

            public Func<T, bool> Edit<T>(Func<Configuration, T> read, Action<Configuration, T> write)
            {
                T observed = read(baseline);
                return value =>
                {
                    bool changed = Commit(read, write, observed, value);
                    if (changed)
                    {
                        observed = read(baseline);
                    }
                    return changed;
                };
            }

            private bool Commit<T>(Func<Configuration, T> read, Action<Configuration, T> write, T observed, T value)
            {
                EqualityComparer<T> comparer = EqualityComparer<T>.Default;
                if (comparer.Equals(value, observed))
                {
                    return false;
                }

                Configuration draft = LoadPreferences();
                if (!comparer.Equals(observed, read(draft)) && !comparer.Equals(value, read(draft)))
                {
                    throw new IOException("Another window changed this setting.");
                }

                write(draft, value);
                ConfigurationOverrides.Save(path, draft, defaults());
                if (getModeProfile != null)
                {
                    Configuration mode = getModeProfile();
                    ConfigurationOverrides.ApplySessionValues(path, mode, defaults(), () => write(mode, value), draft);
                }
                Configuration active = GetConfiguration();
                ConfigurationOverrides.ApplySessionValues(ConfigurationFileName, active, CreateApplicationDefaults(),
                    () => write(active, value), getModeProfile == null ? draft : null);
                baseline = draft;
                return true;
            }

            public bool CommitUnit(CommonEnums.eMeasurementUnit unit)
            {
                if (!Commit(settings => settings.MeasurementUnit, ApplyUnit, baseline.MeasurementUnit, unit))
                {
                    return false;
                }
                GetConfiguration().ActivateMeasurementContext();
                // Job dimensions are stored in their own units. Convert those existing profiles on an explicit unit change.
                UnitConversionForAllByCurrentUnit(unit);
                return true;
            }

            private static void ApplyUnit(Configuration settings, CommonEnums.eMeasurementUnit unit)
            {
                settings.SetDraftMeasurementUnit(unit);
            }
        }
    }
}
