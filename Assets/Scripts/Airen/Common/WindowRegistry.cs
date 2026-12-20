using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Airen.Common
{
    [NoAutoStaticsCleanup]
    public static class WindowRegistry
    {
        private static readonly Dictionary<WindowName, WindowConfigAttribute> Config;
        static WindowRegistry() // 静态构造器，确保在任何静态字段调用前执行 | 自动调用 | 只会调用一次
        {
            Config = new Dictionary<WindowName, WindowConfigAttribute>();
            foreach (WindowName name in Enum.GetValues(typeof(WindowName)))
            {
                var field = typeof(WindowName).GetField(name.ToString());
                var attr = field?.GetCustomAttribute<WindowConfigAttribute>();

                if (attr != null)
                {
                    Config[name] = attr;
                }
            }
        }

        public static WindowConfigAttribute Get(WindowName name)
        {
            return Config.GetValueOrDefault(name);
        }
    }
}