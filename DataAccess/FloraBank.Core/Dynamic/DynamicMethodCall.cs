using System;
using System.Reflection;
using System.Reflection.Emit;

namespace FloraBank.Dynamic.Core
{
    public class DynamicMethodCall
    {
        public static GenericGetter CreateGetMethod(PropertyInfo propertyInfo)
        {
            MethodInfo getMethod = propertyInfo.GetGetMethod();
            if (getMethod == null)
            {
                return null;
            }
            Type[] parameterTypes = new Type[] { typeof(object) };
            DynamicMethod method = new DynamicMethod("_Get" + propertyInfo.Name + "_", typeof(object), parameterTypes, propertyInfo.DeclaringType);
            ILGenerator iLGenerator = method.GetILGenerator();
            iLGenerator.DeclareLocal(typeof(object));
            iLGenerator.Emit(OpCodes.Ldarg_0);
            iLGenerator.Emit(OpCodes.Castclass, propertyInfo.DeclaringType);
            iLGenerator.EmitCall(OpCodes.Callvirt, getMethod, null);
            if (!propertyInfo.PropertyType.IsClass)
            {
                iLGenerator.Emit(OpCodes.Box, propertyInfo.PropertyType);
            }
            iLGenerator.Emit(OpCodes.Ret);
            return (GenericGetter) method.CreateDelegate(typeof(GenericGetter));
        }

        public static GenericSetter CreateSetMethod(PropertyInfo propertyInfo)
        {
            Type type;
            MethodInfo setMethod = propertyInfo.GetSetMethod();
            if (setMethod == null)
            {
                return null;
            }
            Type[] parameterTypes = new Type[] { typeof(object) };
            parameterTypes[1] = type = typeof(object);
            DynamicMethod method = new DynamicMethod("_Set" + propertyInfo.Name + "_", typeof(void), parameterTypes, propertyInfo.DeclaringType);
            ILGenerator iLGenerator = method.GetILGenerator();
            iLGenerator.Emit(OpCodes.Ldarg_0);
            iLGenerator.Emit(OpCodes.Castclass, propertyInfo.DeclaringType);
            iLGenerator.Emit(OpCodes.Ldarg_1);
            iLGenerator.Emit(propertyInfo.PropertyType.IsClass ? OpCodes.Castclass : OpCodes.Unbox_Any, propertyInfo.PropertyType);
            iLGenerator.EmitCall(OpCodes.Callvirt, setMethod, null);
            iLGenerator.Emit(OpCodes.Ret);
            return (GenericSetter) method.CreateDelegate(typeof(GenericSetter));
        }
    }
}

