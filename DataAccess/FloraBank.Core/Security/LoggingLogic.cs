using FloraBank.Dynamic.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace FloraBank.Security.Core
{
    public class LoggingLogic
    {
        public static Dictionary<string, object> GatherInformation(object target)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            return GatherInformation(target, ref dictionary);
        }

        public static Dictionary<string, object> GatherInformation(object target, ref Dictionary<string, object> dictionary)
        {
            if (target != null)
            {
                foreach (PropertyInfo info in target.GetType().GetProperties())
                {
                    if (info.CanRead && ((info.GetIndexParameters().Count<ParameterInfo>() == 0) && ((info.PropertyType.Attributes & TypeAttributes.Serializable) == TypeAttributes.Serializable)))
                    {
                        try
                        {
                            object obj2 = DynamicMethodCall.CreateGetMethod(info)(target);
                            dictionary.Add(info.Name, obj2);
                        }
                        catch
                        {
                        }
                    }
                }
            }
            return dictionary;
        }

        public static void LogError(object ParameterList)
        {
            //if (ParameterList != null)
            //{
            //    try
            //    {
            //        List<object> list = (List<object>) ParameterList;
            //        HttpContext context = null;
            //        if (list.Count > 0)
            //        {
            //            context = (HttpContext) list[0];
            //        }
            //        string str = string.Empty;
            //        if (list.Count > 1)
            //        {
            //            str = (string) list[1];
            //        }
            //        Exception exception = null;
            //        if (list.Count > 2)
            //        {
            //            exception = (Exception) list[2];
            //        }
            //        string str2 = string.Empty;
            //        if (list.Count > 3)
            //        {
            //            str2 = (string) list[3];
            //        }
            //        LogEntry entry = new LogEntry();
            //        if ((context == null) || (context.Request == null))
            //        {
            //            entry.set_Message(" Request is not initialized ");
            //        }
            //        else
            //        {
            //            try
            //            {
            //                entry.set_Message(" Request " + context.Request.RawUrl);
            //            }
            //            catch (Exception)
            //            {
            //            }
            //        }
            //        if (string.IsNullOrEmpty(str2))
            //        {
            //            str2 = "General";
            //        }
            //        entry.get_Categories().Add(str2);
            //        if (!string.IsNullOrEmpty(str))
            //        {
            //            entry.set_Message(entry.get_Message() + str);
            //        }
            //        if (exception != null)
            //        {
            //            entry.set_Message(entry.get_Message() + " Exception ");
            //            entry.get_ExtendedProperties().Add(" Message ", exception.Message);
            //            entry.get_ExtendedProperties().Add(" Source ", exception.Source);
            //            entry.get_ExtendedProperties().Add(" Stack Trace ", exception.StackTrace);
            //            entry.get_ExtendedProperties().Add(" Type ", exception.GetType().ToString());
            //            if (exception.InnerException != null)
            //            {
            //                entry.get_ExtendedProperties().Add(" Inner Message ", exception.InnerException.Message);
            //                entry.get_ExtendedProperties().Add(" Inner Source ", exception.InnerException.Source);
            //                entry.get_ExtendedProperties().Add(" Inner Stack Trace ", exception.InnerException.StackTrace);
            //                entry.get_ExtendedProperties().Add(" Inner Type ", exception.InnerException.GetType().ToString());
            //            }
            //            Debug.WriteLine("Error: " + exception.GetType().ToString() + ": " + exception.Message);
            //            Debug.Indent();
            //            if (exception.InnerException != null)
            //            {
            //                int length;
            //                Debug.WriteLine("Error: " + exception.InnerException.GetType().ToString() + ": " + exception.InnerException.Message);
            //                for (int i = exception.InnerException.StackTrace.IndexOf(" in "); i > 0; i = exception.InnerException.StackTrace.IndexOf(" in ", length))
            //                {
            //                    int startIndex = exception.InnerException.StackTrace.IndexOf(":line ", i);
            //                    length = exception.InnerException.StackTrace.IndexOf("  at ", startIndex);
            //                    if (length < 1)
            //                    {
            //                        length = exception.InnerException.StackTrace.Length;
            //                    }
            //                    i += 4;
            //                    Debug.WriteLine($"File: {exception.InnerException.StackTrace.Substring(i, startIndex - i)} Line: {exception.InnerException.StackTrace.Substring(startIndex + 6, (length - startIndex) - 6)}");
            //                }
            //            }
            //            if (exception.GetType() == typeof(HttpCompileException))
            //            {
            //                HttpCompileException exception1 = (HttpCompileException) exception;
            //            }
            //            int index = exception.StackTrace.IndexOf(" in ");
            //            while (true)
            //            {
            //                if (index <= 0)
            //                {
            //                    Debug.Unindent();
            //                    Debug.WriteLine(exception.StackTrace);
            //                    break;
            //                }
            //                int startIndex = exception.StackTrace.IndexOf(":line ", index);
            //                int length = exception.StackTrace.IndexOf("  at ", startIndex);
            //                if (length < 1)
            //                {
            //                    length = exception.StackTrace.Length;
            //                }
            //                index += 4;
            //                Debug.WriteLine($"File: {exception.StackTrace.Substring(index, startIndex - index)} Line: {exception.StackTrace.Substring(startIndex + 6, (length - startIndex) - 6)}");
            //                index = exception.StackTrace.IndexOf(" in ", length);
            //            }
            //        }
            //        if (list.Count > 4)
            //        {
            //            entry.set_Severity((TraceEventType) list[4]);
            //        }
            //        else
            //        {
            //            entry.set_Severity(TraceEventType.Error);
            //        }
            //        if (list.Count > 5)
            //        {
            //            entry.set_EventId((int) list[5]);
            //        }
            //        else
            //        {
            //            entry.set_EventId(1);
            //        }
            //        if (list.Count > 6)
            //        {
            //            entry.set_Priority((int) list[6]);
            //        }
            //        else
            //        {
            //            entry.set_Priority(1);
            //        }
            //        Logger.Write(entry);
            //        if (context != null)
            //        {
            //            context.Server.ClearError();
            //        }
            //    }
            //    catch (Exception)
            //    {
            //    }
            //}
        }

        public static void ProcessError(Exception Error, string Category)
        {
            ProcessError(string.Empty, Error, Category, TraceEventType.Error);
        }

        public static void ProcessError(string Error, string Category)
        {
            ProcessError(Error, Category, TraceEventType.Error);
        }

        public static void ProcessError(string Track, Exception Error, string Category)
        {
            ProcessError(Track, Error, Category, TraceEventType.Error);
        }

        public static void ProcessError(string Error, string Category, TraceEventType EventType)
        {
            //HttpContextAccessor.HttpContext
            List<object> parameter = new List<object> {
                //HttpContext.Current,
                Error,
                null,
                Category,
                EventType
            };
            new Thread(new ParameterizedThreadStart(LoggingLogic.LogError)).Start(parameter);
        }

        public static void ProcessError(string Track, Exception Error, string Category, TraceEventType EventType)
        {
            List<object> parameter = new List<object> {
                //HttpContext.Current,
                Track,
                Error,
                Category,
                EventType
            };
            new Thread(new ParameterizedThreadStart(LoggingLogic.LogError)).Start(parameter);
        }
    }
}

