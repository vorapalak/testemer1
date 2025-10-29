using Mas.Fx.Core.Interfaces;
using System;

namespace Mas.Fx.Core.Services
{
    public class UtilityService : IUtilityService
    {
        public Version NormalizeVersion(string version)
        {
            if (!Version.TryParse(version, out var v))
            {
                throw new ArgumentNullException($"Version string {v} is invalid.");
            }

            return NormalizeVersion(v);
        }

        public Version NormalizeVersion(Version version)
        {
            return new Version(version.Major, version.Minor, version.Build == -1 ? 0 : version.Build, version.Revision == -1 ? 0 : version.Revision);
        }
    }
}
