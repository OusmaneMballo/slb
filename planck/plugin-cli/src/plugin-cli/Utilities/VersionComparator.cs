
namespace Slb.Planck.Tools.PluginCli.Utilities
{
    public class VersionComparator
    {
        public static int Compare(string version1, string version2)
        {
            string[] versions1 = version1.Split('.');
            string[] versions2 = version2.Split('.');

            for (int i = 0; i < Math.Max(versions1.Length, versions1.Length); i++)
            {
                int version1Component = i < versions1.Length ? int.Parse(versions1[i]) : 0;
                int version2Component = i < versions2.Length ? int.Parse(versions2[i]) : 0;

                if (version1Component > version2Component)
                {
                    return 1;
                }
                else if (version1Component < version2Component)
                {
                    return -1;
                }
            }

            return 0;
        }
    }
}
