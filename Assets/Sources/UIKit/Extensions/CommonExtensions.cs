using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using Object = UnityEngine.Object;

public static class CommonExtensions {

    private static AppEntry _entry;

    private static AppEntry Entry {
        get {
            if(!_entry) _entry = Object.FindObjectOfType<AppEntry>();
            
            return _entry;
        }
    }
    
    public static Coroutine PlayCoroutine(this IEnumerator routine) => Entry.StartCoroutine(routine);
    
    public static void StopCoroutine(this Coroutine routine) => Entry.StopCoroutine(routine);
    
    /// <summary>
    ///     Cached collection [through for..each] iterations
    /// </summary>
    /// <param name="source">IEnumerable source</param>
    /// <param name="onSelect">Each an element of the source collection</param>
    /// <typeparam name="T">the collection type</typeparam>
    public static void Each<T>(this IEnumerable<T> source, Action<T> onSelect)
    {
        foreach (T item in source.ToArray())
            onSelect?.Invoke(item);
    }
    
    public static void EachNonAlloc<T>(this IEnumerable<T> source, Action<T> onSelect)
    {
        foreach (T item in source)
            onSelect?.Invoke(item);
    }

    /// <summary>
    ///     Cached collection [through for] iterations
    /// </summary>
    /// <param name="source">IEnumerable source</param>
    /// <param name="onSelect">Each an element of the source collection</param>
    /// <typeparam name="T">the collection type</typeparam>
    public static void For<T>(this IEnumerable<T> source, Action<int, T> onSelect)
    {
        var array = source.ToArray();

        for (int index = 0; index < array.Length; index++)
        {
            onSelect?.Invoke(index, array[index]);
        }
    }

    public static bool TryGetAttribute<TAttribute>(this Type type, out TAttribute attribute)
        where TAttribute : Attribute
    {
        attribute = type.GetCustomAttributes(false).OfType<TAttribute>().FirstOrDefault();

        return attribute != null;
    }

    public static T[] JoinWith<T>(this T source, params T[] args)
    {
        List<T> list = new List<T> { source };
        list.AddRange(args);
        return list.ToArray();
    }
    
    public static string ToCamelCase(this string source) => source.Substring(0, 1).ToLower() + source.Substring(1);
    public static string GetTypeToCall(this object source) => source.GetType().ToString().ToCamelCase();
    
    public static bool IsNullOrEmpty(this string source) => string.IsNullOrEmpty(source);
    
    public static string Serialize(this object source) => source != null? JsonConvert.SerializeObject(source) : "{}";
    public static T Deserialize<T>(this string source) => JsonConvert.DeserializeObject<T>(source);
    public static T Deserialize<T>(this object source) => source.ToString().Deserialize<T>();
    
    /*public static PrimeTween.TweenerCore<int, int, NoOptions> DOCounter(
        this TMP_Text target, int fromValue, int endValue, float duration, bool addThousandsSeparator = true, CultureInfo culture = null
    ){
        var v = fromValue;
        var cInfo = !addThousandsSeparator ? null : culture ?? CultureInfo.InvariantCulture;
        var t = DOTween.To(() => v, x => {
            v = x;
            target.text = addThousandsSeparator
                ? v.ToString("N0", cInfo)
                : v.ToString();
        }, endValue, duration);
        t.SetTarget(target);
        return t;
    }*/
}