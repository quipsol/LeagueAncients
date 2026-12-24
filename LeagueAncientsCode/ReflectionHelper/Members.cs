using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using HarmonyLib;

namespace LeagueAncients.ReflectionHelper;

/// <summary>
/// Sets a value on <paramref name="target"/>, typically a property or field selected
/// when the setter was created (see <see cref="Members.CreateSetter{T, TValue}"/>).
/// </summary>
/// <param name="target">
/// The instance to modify, passed by reference so that structs are modified in place
/// instead of a copy.
/// </param>
/// <param name="value">The value to write.</param>
/// <typeparam name="T">The type that owns the member. Likely a struct or a class.</typeparam>
/// <typeparam name="TValue">The type of the value being written.</typeparam>
public delegate void RefSetter<T, in TValue>(ref T target, TValue value);

/// <summary>
/// Use reflection to set non-public members.
/// </summary>
public static class Members
{
    private static readonly ConcurrentDictionary<PropertyInfo, FieldInfo?> BackingFieldCache = [];

    /// Finds the field that backs a property, or null if none can be determined.
    public static FieldInfo? GetBackingField(PropertyInfo property) => BackingFieldCache.GetOrAdd(property, FindBackingField);
    
    private static FieldInfo? FindBackingField(PropertyInfo property)
    {
        var type = property.DeclaringType!;

        // Compiler-generated auto-property / `field` keyword backing field.
        var field = AccessTools.DeclaredField(type, $"<{property.Name}>k__BackingField");
        if (field != null) return field;

        // In a Handwritten trivial getter, (e.g. `get => _fieldName;`)
        var getter = property.GetGetMethod(nonPublic: true);
        if (getter == null) return null;
        try
        {
            var operands = PatchProcessor.ReadMethodBody(getter).Select(i => i.Value).ToList();
            if (operands.Any(o => o is MethodBase)) return null;   // getter calls something

            var fields = operands.OfType<FieldInfo>()
                        .Where(f => f.FieldType == property.PropertyType)
                        .Distinct()
                        .ToList();
            return fields.Count == 1 ? fields[0] : null;
        }
        catch
        {
            return null;
        }
    }

    
    /// Gets the PropertyInfo from a lambda like `t => t.IsSmart`.
    public static PropertyInfo GetProperty<T, TValue>(Expression<Func<T, TValue>> selector)
    {
        var expressionBody = selector.Body;
        if (expressionBody is UnaryExpression { NodeType: ExpressionType.Convert } convert)
            expressionBody = convert.Operand;
        if (expressionBody is MemberExpression { Member: PropertyInfo prop })
            return prop;

        throw new ArgumentException($"'{selector}' is not a property access.", nameof(selector));
    }

    /// <summary>
    /// Sets a property regardless of accessibility: uses the (private/init) setter if one exists,
    /// otherwise writes the backing field. Works for structs (via ref) and classes.
    /// </summary>
    public static void Set<T, TValue>(ref T target, Expression<Func<T, TValue>> selector, TValue value)
    {
        var property = GetProperty(selector);
        object boxed = target!; // structs: mutate the box, then copy back

        var setter = property.GetSetMethod(nonPublic: true);
        if (setter != null)
        {
            setter.Invoke(boxed, [value]);
        }
        else
        {
            var field = GetBackingField(property) ?? throw new MissingFieldException($"No setter or backing field found for {property.DeclaringType}.{property.Name}");
            field.SetValue(boxed, value);
        }

        target = (T)boxed;
    }
    
    /// <summary>
    /// Builds a fast setter. Uses the (private/init) setter if present,
    /// otherwise writes the backing field (readonly included). <br/>
    /// Do not use this on `Static` properties. <br/><br/>
    /// Use this over Set for frequent access.
    /// </summary>
    /// <param name="selector">The public property</param>
    public static RefSetter<T, TValue> CreateSetter<T, TValue>(Expression<Func<T, TValue>> selector)
    {
        var property = GetProperty(selector);
        if (property.PropertyType != typeof(TValue))
            throw new ArgumentException($"Selector type {typeof(TValue)} doesn't match property type {property.PropertyType}.");

        var accessor = property.GetGetMethod(nonPublic: true) ?? property.GetSetMethod(nonPublic: true);
        if (accessor!.IsStatic)
            throw new NotSupportedException("Static properties aren't supported here.");
        
        var setter = property.GetSetMethod(nonPublic: true);

        // if we found a setter, use that for RefSetter
        if (setter != null)
        {
            if (typeof(T).IsValueType)
                return (RefSetter<T, TValue>)Delegate.CreateDelegate(typeof(RefSetter<T, TValue>), setter);
            var open = (Action<T, TValue>)Delegate.CreateDelegate(typeof(Action<T, TValue>), setter);
            return (ref T target, TValue value) => open(target, value);
        }
        // Fallback: get-only property, write the backing field via reflection.
        var field = GetBackingField(property) ?? throw new MissingFieldException(
                    $"No setter or backing field for {property.DeclaringType}.{property.Name}");

        return CreateFieldSetter<T, TValue>(field);
    }
    
    
    /// <summary>
    /// Creates a setter for a field by name (including private and readonly fields).
    /// Searches base classes too.
    /// </summary>
    public static RefSetter<T, TValue> CreateFieldSetter<T, TValue>(string fieldName)
    {
        var field = AccessTools.Field(typeof(T), fieldName) ?? throw new MissingFieldException(typeof(T).FullName, fieldName);
        return CreateFieldSetter<T, TValue>(field);
    }

    /// <summary>Creates a setter that writes the given instance field.</summary>
    public static RefSetter<T, TValue> CreateFieldSetter<T, TValue>(FieldInfo field)
    {
        if (field.IsStatic) throw new NotSupportedException($"Field {field.DeclaringType}.{field.Name} is static.");
        if (field.FieldType != typeof(TValue)) throw new ArgumentException($"Field {field.DeclaringType}.{field.Name} is {field.FieldType}, not {typeof(TValue)}.");

        if (typeof(T).IsValueType)
            return (ref T target, TValue value) => field.SetValueDirect(__makeref(target), value!);
        return (ref T target, TValue value) => field.SetValue(target, value);
    }
}