using System;

namespace ModLibrary
{
    /// <summary>
    /// Stores game launch options
    /// </summary>
    public static class CommandLineArguments
    {
        /// <summary>
        /// Launches Mod-Bot without mods
        /// </summary>
        public const string NO_MODS = "-no-mods";

        private static bool s_hasInitialized;

        private static string[] s_launchOptions;

        internal static void Initialize()
        {
            if (s_hasInitialized) return;
            s_hasInitialized = true;

            string[] allArgs = System.Environment.GetCommandLineArgs();
            if (allArgs == null || allArgs.Length <= 1)
            {
                s_launchOptions = Array.Empty<string>();
                return;
            }

            string[] launchOptions = new string[allArgs.Length - 1];
            for (int i = 1; i < allArgs.Length; i++)
            {
                launchOptions[i - 1] = allArgs[i];
            }
            s_launchOptions = launchOptions;
        }

        /// <summary>
        /// Was the game launched with specified option?
        /// </summary>
        /// <param name="option"></param>
        /// <returns></returns>
        public static bool HasOption(string option)
        {
            if (s_launchOptions == null) throw new Exception("CommandLineArguments not initialized!");

            for (int i = 0; i < s_launchOptions.Length; i++)
            {
                if (s_launchOptions[i] == option) return true;
            }
            return false;
        }
    }
}
