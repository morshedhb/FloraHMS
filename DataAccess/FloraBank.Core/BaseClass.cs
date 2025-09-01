using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace FloraBank.Core
{
    public class BaseClass
    {
        public static bool DebugEnabled
        {
            get
            {
                bool flag;
                try
                {
                    var configurationBuilder = new ConfigurationBuilder();
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
                    //var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
                    configurationBuilder.AddJsonFile(path, false);
                    var root = configurationBuilder.Build();

                    bool.TryParse(root.GetSection("DebugEnabled").Value, out flag);
                }
                catch (Exception)
                {
                    return false;
                }
                return flag;
            }
        }
    }
}

