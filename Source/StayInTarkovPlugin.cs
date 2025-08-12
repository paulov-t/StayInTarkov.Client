using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using EFT.Communications;
using EFT.UI;
using Newtonsoft.Json.Linq;
using StayInTarkov.Configuration;
using StayInTarkov.Coop;
using StayInTarkov.EssentialPatches;
using StayInTarkov.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace StayInTarkov
{
    /// <summary>
    /// Stay in Tarkov Plugin. 
    /// Written by: Paulov
    /// Used template by BepInEx
    /// </summary>
    [BepInPlugin("com.stayintarkov", "StayInTarkov", "2.0")]
    [BepInProcess("EscapeFromTarkov.exe")]
    // This will not be compatible with Fika
    [BepInIncompatibility("com.fika.core")]
    // This will not be compatible with SPT
    [BepInIncompatibility("com.SPT.core")]
    public class StayInTarkovPlugin : BaseUnityPlugin
    {
        /// <summary>
        /// Stores the Instance of this Plugin
        /// </summary>
        public static StayInTarkovPlugin Instance;

        /// <summary>
        /// A static location to obtain SIT settings from the BepInEx .cfg
        /// </summary>
        public static PluginConfigSettings Settings { get; private set; }

        /// <summary>
        /// If any mod dependencies fail, show an error. This is a flag to say it has occurred.
        /// </summary>
        private bool ShownDependancyError { get; set; }

        /// <summary>
        /// This is the Official EFT Version defined by BSG
        /// </summary>
        public static string EFTVersionMajor { get; internal set; }

        /// <summary>
        /// This is the EFT Version defined by BSG that is found in the Assembly
        /// </summary>
        public static string EFTAssemblyVersion { get; internal set; }

        /// <summary>
        /// This is the EFT Version defined by BSG that is found in the Executable file
        /// </summary>
        public static string EFTEXEFileVersion { get; internal set; }

        public static JObject LanguageDictionary { get; } = new JObject();

        public static bool LanguageDictionaryLoaded { get; private set; }


        public delegate void OnGameLoadedHandler(object sender, EventArgs e);
        public event OnGameLoadedHandler OnGameLoaded;

        async Task Awake()
        {
            Instance = this;
            Settings = new PluginConfigSettings(Logger, Config);
            LogDependancyErrors();

            // Gather the Major/Minor numbers of EFT ASAP
            new VersionLabelPatch(Config).Enable();
            OnGameLoaded += StayInTarkovPlugin_OnGameLoaded;
            StartCoroutine(VersionChecks());

            ReadInLanguageDictionary();

            EnableCoopPatches();

            Logger.LogInfo($"Stay in Tarkov is loaded!");
        }


        private void StayInTarkovPlugin_OnGameLoaded(object sender, EventArgs e)
        {
            // Log the list
            LogLoadedPlugins();
        }

        private void RemovePatch(IEnumerable<Type> types, string typeToRemove)
        {
            var p = types.FirstOrDefault(x => x.Name == typeToRemove);
            if (p != null)
                RemovePatch(p);
        }

        private void RemovePatch(Type typeToRemove)
        {
            ReflectionHelpers.GetMethodForType(typeToRemove, "Disable").Invoke(Activator.CreateInstance(typeToRemove), []);
            Logger.LogInfo($"-> Removed {typeToRemove.FullName}");
        }

        public void LogLoadedPlugins()
        {
#if DEBUG
            Logger.LogDebug(nameof(LogLoadedPlugins));
#endif

            Logger.LogDebug($"Plugin's loaded:");

            foreach (var plugin in Chainloader.PluginInfos)
            {
                Logger.LogDebug($"- {plugin.Key} {plugin.Value.Metadata.Name}");
            }
        }

        private void ReadInLanguageDictionary()
        {
            var currentCultureName = Thread.CurrentThread.CurrentCulture.Name;
            Logger.LogDebug($"Current Culture: {currentCultureName}");

            ConfigEntry<LanguageList.Language> userLanguage = Config.Bind("SIT.Localization", "Language",
                LanguageList.ByCultureName(currentCultureName),
                new ConfigDescription("Language",
                    null));

            Logger.LogDebug($"User Language: {userLanguage.Value}");

            var languageFiles = new List<string>();
            foreach (var mrs in typeof(StayInTarkovPlugin).Assembly.GetManifestResourceNames()
                         .Where(x => x.StartsWith("StayInTarkov.Resources.Language")))
            {
                languageFiles.Add(mrs);
                Logger.LogDebug($"Loaded Language File: {mrs}");
            }

            Logger.LogDebug(userLanguage.Value);

            Stream stream;
            if (Enum.IsDefined(typeof(LanguageList.Language), userLanguage.Value))
            {
                LanguageList.LanguageInfo languageInfo = LanguageList.ByLanguage(userLanguage.Value);
                stream = typeof(StayInTarkovPlugin).Assembly.GetManifestResourceStream(
                    languageFiles.First(x => x.EndsWith(languageInfo.FileName)));
            }
            else
            {
                stream = typeof(StayInTarkovPlugin).Assembly.GetManifestResourceStream(
                    languageFiles.First(x => x.EndsWith(LanguageList.Default.FileName)));
            }

            if (stream == null)
                return;

            StreamReader sr;
            string str;
            JObject resultLocaleDictionary;
            // Load Language Stream in
            using (sr = new StreamReader(stream))
            {
                str = sr.ReadToEnd();

                resultLocaleDictionary = JObject.Parse(str);

                foreach (var kvp in resultLocaleDictionary)
                {
                    LanguageDictionary.Add(kvp.Key, kvp.Value);
                }
            }

            // Load English Language Stream to Fill any missing expected statements in the Dictionary
            using (sr = new StreamReader(
                       typeof(StayInTarkovPlugin).Assembly.GetManifestResourceStream(
                           languageFiles.First(x => x.EndsWith(LanguageList.Default.FileName)))))
            {
                foreach (var kvp in JObject.Parse(sr.ReadToEnd()))
                {
                    if (!LanguageDictionary.ContainsKey(kvp.Key))
                        LanguageDictionary.Add(kvp.Key, kvp.Value);
                }
            }

            Logger.LogDebug("Loaded in the following Language Dictionary");
            Logger.LogDebug(LanguageDictionary.ToJson());

            LanguageDictionaryLoaded = true;
        }

        private IEnumerator VersionChecks()
        {
            while (true)
            {
                yield return new WaitForSeconds(1);

                if (!string.IsNullOrEmpty(EFTVersionMajor))
                {
                    Logger.LogInfo("Version Check: Detected:" + EFTVersionMajor);
                    if (EFTVersionMajor.Split('.').Length > 4)
                    {
                        var majorN1 = EFTVersionMajor.Split('.')[0]; // 0
                        var majorN2 = EFTVersionMajor.Split('.')[1]; // 14
                        var majorN3 = EFTVersionMajor.Split('.')[2]; // 1
                        var majorN4 = EFTVersionMajor.Split('.')[3]; // 2
                        var majorN5 = EFTVersionMajor.Split('.')[4]; // build number

                        if (majorN1 != "0" || majorN2 != "14" || majorN3 != "1" || majorN4 != "2")
                        {
                            Logger.LogError(
                                "Version Check: This version of SIT is not designed to work with this version of EFT.");
                        }
                        else
                        {
                            Logger.LogInfo("Version Check: OK.");
                        }
                    }

                    this.OnGameLoaded?.Invoke(this, null);

                    break;
                }
            }
        }

        private void EnableCoopPatches()
        {
            CoopPatches.Run(Config);
        }

        private void LogDependancyErrors()
        {
            // Skip if we've already shown the message, or there are no errors
            if (ShownDependancyError || Chainloader.DependencyErrors.Count == 0)
            {
                return;
            }

            StringBuilder stringBuilder = new();
            stringBuilder.AppendLine("Errors occurred during plugin loading");
            stringBuilder.AppendLine("-------------------------------------");
            stringBuilder.AppendLine();
            foreach (string error in Chainloader.DependencyErrors)
            {
                stringBuilder.AppendLine(error);
                stringBuilder.AppendLine();
            }

            string errorMessage = stringBuilder.ToString();

            DisplayMessageNotifications.DisplayMessageNotification($"{errorMessage}",
                ENotificationDurationType.Infinite, ENotificationIconType.Alert, UnityEngine.Color.red);

            // Show an error in the BepInEx console/log file
            Logger.LogError(errorMessage);

            // Show an error in the in-game console, we have to write this in reverse order because of the nature of the console output
            foreach (string line in errorMessage.Split('\n').Reverse())
            {
                if (line.Trim().Length > 0)
                {
                    ConsoleScreen.LogError(line);
                }
            }

            ShownDependancyError = true;
        }
    }
}