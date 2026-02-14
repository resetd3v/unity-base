#region MyRegion

using System;
using System.Linq;
using plugin.features.modules;

#endregion

namespace plugin.handlers;

public abstract class Events
{
    public delegate void OnUpdate();
    public static event OnUpdate onUpdate;
    

    public static void Post<T>()
    {
        ((Delegate) typeof(Events)
            .GetFields().ToList()
            .Find(field => field.FieldType == typeof(T)).GetValue(null))
            .DynamicInvoke();
    }
}
