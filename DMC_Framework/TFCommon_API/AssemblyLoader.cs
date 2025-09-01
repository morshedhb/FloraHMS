using Microsoft.Extensions.DependencyModel;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Linq.Expressions;

namespace TFCommon_API
{
	public class AssemblyLoader : AssemblyLoadContext
	{
        //protected override Assembly Load(AssemblyName assemblyName)
        //{
        //    var deps = DependencyContext.Default;
        //    var res = deps.CompileLibraries.Where(d => d.Name.Contains(assemblyName.Name)).ToList();
        //    var assembly = Assembly.Load(new AssemblyName(res.First().Name));
        //    return assembly;
        //}


        protected override Assembly Load(AssemblyName assemblyName)
        {
            var deps = AssemblyLoadContext.Default;
            var res = deps.Assemblies.Where(d => d.FullName.Contains(assemblyName.Name)).ToList();
            if (res.Any())
            {
                return Assembly.Load(new AssemblyName(res.First().FullName));
            }

            return null;
        }


    }
}
