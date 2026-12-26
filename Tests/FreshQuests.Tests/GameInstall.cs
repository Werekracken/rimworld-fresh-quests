using System;
using System.IO;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>Where RimWorld is installed, if it is.</summary>
    internal static class GameInstall
    {
        private const string DefaultDir = @"C:\Program Files (x86)\Steam\steamapps\common\RimWorld";

        public static string Dir { get; } = Environment.GetEnvironmentVariable("RIMWORLD_DIR") is { Length: > 0 } dir ? dir : DefaultDir;

        public static string GameAssembly => Path.Combine(Dir, "Assembly-CSharp.dll");
    }

    /// <summary>A test that needs RimWorld installed, and is skipped where it isn't.</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class RimWorldFactAttribute : FactAttribute
    {
        public RimWorldFactAttribute()
        {
            if (!File.Exists(GameInstall.GameAssembly))
            {
                Skip = "RimWorld isn't installed here. Set RIMWORLD_DIR to run the integration tests.";
            }
        }
    }
}
