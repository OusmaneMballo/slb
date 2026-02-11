using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Utils
{
    public class PlanckVersion
    {

        public PlanckVersion(int major, int minor, int patch, string build = null, bool isSemVer = false)
        {
            Major = major;
            Minor = minor;
            Patch = patch;
            Build = build;
            IsSemVer = isSemVer;
        }

        /// <summary>
        /// Major version X (X.y.z)
        /// </summary>
        public int Major { get; }

        /// <summary>
        /// Minor version Y (x.Y.z)
        /// </summary>
        public int Minor { get; }

        /// <summary>
        /// Patch version Z (x.y.Z)
        /// </summary>
        public int Patch { get; }

        public string Build { get; }

        public bool IsSemVer { get; }


        public override string ToString()
        {
            var version = $"{Major}.{Minor}.{Patch}";

            if (!string.IsNullOrEmpty(Build))
                version += ((IsSemVer ? "-" : ".") + Build);

            return version;
        }

        public bool IsPrerelease => !string.IsNullOrEmpty(Build) && (IsSemVer || !int.TryParse(Build, out _));

        private static readonly Regex PlanckVersionRegex = new Regex(@"^(?<major>0|[1-9]\d*)\.(?<minor>0|[1-9]\d*)\.(?<patch>0|[1-9]\d*)((?<buildDelimenter>[\.\-])(?<build>.{1,}))?$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);

        public static bool TryParse(string value, [NotNullWhen(true)] out PlanckVersion version)
        {
            version = null;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var match = PlanckVersionRegex.Match(value);
            if (match.Success)
            {
                var major = int.Parse(match.Groups["major"].Value);
                var minor = int.Parse(match.Groups["minor"].Value);
                var patch = int.Parse(match.Groups["patch"].Value);
                var build = match.Groups["build"].Value;
                var isSemver = string.IsNullOrEmpty(build) || match.Groups["buildDelimenter"].Value == "-";
                version = new PlanckVersion(major, minor, patch, build, isSemver);
            }
            return match.Success;
        }
    }
}
