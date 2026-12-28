using System;
using System.Collections.Generic;
using System.Reflection;
using Koito.Common.Attributes;
using Koito.Common.Enum;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Koito.Manager
{
    [NoAutoStaticsCleanup]
    public static class WindowRegistry
    {
        private static readonly Dictionary<EnumWindowName, WindowConfigAttribute> Config;
        static WindowRegistry() // 静态构造器，确保在任何静态字段调用前执行 | 自动调用 | 只会调用一次
        {
            Config = new Dictionary<EnumWindowName, WindowConfigAttribute>();
            foreach (EnumWindowName name in Enum.GetValues(typeof(EnumWindowName)))
            {
                var field = typeof(EnumWindowName).GetField(name.ToString());
                var attr = field?.GetCustomAttribute<WindowConfigAttribute>();

                if (attr != null)
                {
                    Config[name] = attr;
                }
            }
        }

        public static WindowConfigAttribute Get(EnumWindowName name)
        {
            return Config.GetValueOrDefault(name);
        }
    }
}