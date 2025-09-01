using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using BR.Common.DataService;
using TFEntity;

namespace TFDataService
{
    public class DynamicMethodExecute
    {
        public DataTable executeDataTable(string className, string methodName, Dictionary<string, object> param)
        {
            DataTable dt = new DataTable();


            //var types1 = AppDomain.CurrentDomain
            //    .GetAssemblies()
            //    .SelectMany(a => a.GetTypes());

            var types = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(a => !string.IsNullOrEmpty(a.Namespace) &&
                            a.Namespace.StartsWith("TFDataService"));


            foreach (Type t in types.AsEnumerable())
            {
                //fullName = t.FullName;
                //classNameOnly = t.Name;

                if (t.Name == className)
                {
                    Type instanceType = Type.GetType(t.FullName);

                    object instance = Activator.CreateInstance(instanceType);

                    MethodInfo method = instanceType.GetMethod(methodName);
                    dt = (DataTable)method.Invoke(instance, new object[] { param });
                    break;
                }
            }




            //Type[] typelist = GetTypesInNamespace(Assembly.GetExecutingAssembly(), "TFDataService.DatabaseService.Procedures");
            //for (int i = 0; i < typelist.Length; i++)
            //{
            //    Console.WriteLine(typelist[i].Name);
            //}


            return dt;
        }
        public DataTable executeDataTable_WithTrn(string className, string methodName, Dictionary<string, object> param, DbAgent dbTrn)
        {
            DataTable dt = new DataTable();


            //var types1 = AppDomain.CurrentDomain
            //    .GetAssemblies()
            //    .SelectMany(a => a.GetTypes());

            var types = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(a => !string.IsNullOrEmpty(a.Namespace) &&
                            a.Namespace.StartsWith("TFDataService"));


            foreach (Type t in types.AsEnumerable())
            {
                //fullName = t.FullName;
                //classNameOnly = t.Name;

                if (t.Name == className)
                {
                    Type instanceType = Type.GetType(t.FullName);

                    object instance = Activator.CreateInstance(instanceType);

                    MethodInfo method = instanceType.GetMethod(methodName);
                    dt = (DataTable)method.Invoke(instance, new object[] { param, dbTrn });
                    break;
                }
            }




            //Type[] typelist = GetTypesInNamespace(Assembly.GetExecutingAssembly(), "TFDataService.DatabaseService.Procedures");
            //for (int i = 0; i < typelist.Length; i++)
            //{
            //    Console.WriteLine(typelist[i].Name);
            //}


            return dt;
        }

        public List<ReturnValue> executeReturnValue(string className, string methodName, Dictionary<string, object> param)
        {
            List<ReturnValue> rvList = new List<ReturnValue>();


            //var types1 = AppDomain.CurrentDomain
            //    .GetAssemblies()
            //    .SelectMany(a => a.GetTypes());

            var types = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(a => !string.IsNullOrEmpty(a.Namespace) &&
                            a.Namespace.StartsWith("TFDataService"));


            foreach (Type t in types.AsEnumerable())
            {
                //fullName = t.FullName;
                //classNameOnly = t.Name;

                if (t.Name == className)
                {
                    Type instanceType = Type.GetType(t.FullName);

                    object instance = Activator.CreateInstance(instanceType);

                    MethodInfo method = instanceType.GetMethod(methodName);
                    rvList = (List<ReturnValue>)method.Invoke(instance, new object[] { param });
                    break;
                }
            }




            //Type[] typelist = GetTypesInNamespace(Assembly.GetExecutingAssembly(), "TFDataService.DatabaseService.Procedures");
            //for (int i = 0; i < typelist.Length; i++)
            //{
            //    Console.WriteLine(typelist[i].Name);
            //}


            return rvList;
        }



        private Type[] GetTypesInNamespace(Assembly assembly, string nameSpace)
        {
            return
                assembly.GetTypes()
                    .Where(t => String.Equals(t.Namespace, nameSpace, StringComparison.Ordinal))
                    .ToArray();
        }




    }
}
