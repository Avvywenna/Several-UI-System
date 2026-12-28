using System;
using UnityEngine;

namespace Koito.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class AutoBindAttribute : Attribute
    {
        public string Key { get; }
        public AutoBindAttribute(string key = null)
        {
            Key = key;
        }
    }
}