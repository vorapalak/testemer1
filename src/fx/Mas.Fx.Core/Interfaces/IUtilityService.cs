using System;

namespace Mas.Fx.Core.Interfaces
{
    public interface IUtilityService
    {
        Version NormalizeVersion(string version);
        Version NormalizeVersion(Version version);
    }
}
