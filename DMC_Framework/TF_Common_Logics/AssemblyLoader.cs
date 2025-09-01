using Microsoft.Extensions.DependencyModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace TF_Common_Logics
{
	public class AssemblyLoader : AssemblyLoadContext
	{
		// Not exactly sure about this
		protected override Assembly Load(AssemblyName assemblyName)
		{
			var deps = DependencyContext.Default;
			var res = deps.CompileLibraries.Where(d => d.Name.Contains(assemblyName.Name)).ToList();
			var assembly = Assembly.Load(new AssemblyName(res.First().Name));
			return assembly;
		}
	}
}
