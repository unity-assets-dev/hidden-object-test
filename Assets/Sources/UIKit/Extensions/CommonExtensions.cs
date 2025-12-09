using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public static class CommonExtensions {
    private static readonly Random _random = new();
    
    public static bool IsEmpty<T>(this IEnumerable<T> source) => source.Any() == false;

    public static IEnumerable<T[]> Split<T>(this IEnumerable<T> source, int count) {
        var maxLength = source.Count() / count;
        
        var result = new List<T[]>(count);

        for (var i = 0; i < count; i++) {
            result.Add(source.Skip(i * maxLength).Take(maxLength).ToArray());
        }

        return result;
    }
    
    /// <summary>
    ///     Cached collection [through for..each] iterations
    /// </summary>
    /// <param name="source">IEnumerable source</param>
    /// <param name="onSelect">Each an element of the source collection</param>
    /// <typeparam name="T">the collection type</typeparam>
    public static IEnumerable<T> Each<T>(this IEnumerable<T> source, Action<T> onSelect) {
        var buffer = source.ToArray();
        
        foreach (T item in buffer)
            onSelect?.Invoke(item);

        return buffer;
    }
    
    public static IEnumerable<T> EachNonAlloc<T>(this IEnumerable<T> source, Action<T> onSelect) {
        foreach (var item in source)
            onSelect?.Invoke(item);

        return source;
    }

    /// <summary>
    ///     Cached collection [through for] iterations
    /// </summary>
    /// <param name="source">IEnumerable source</param>
    /// <param name="onSelect">Each an element of the source collection</param>
    /// <typeparam name="T">the collection type</typeparam>
    public static void For<T>(this IEnumerable<T> source, Action<int, T> onSelect) {
        var array = source.ToArray();

        for (int index = 0; index < array.Length; index++) {
            onSelect?.Invoke(index, array[index]);
        }
    }

    public static T[] AddToArray<T>(this T[] source, T item) {
        var buffer = source.ToList();
        buffer.Add(item);
        return buffer.ToArray();
    }
    
    public static T[] AddToArray<T>(this T[] source, T[] range) {
        var buffer = source.ToList();
        buffer.AddRange(range);
        return buffer.ToArray();
    }

    public static int IndexBy<T>(this IEnumerable<T> source, Func<T, bool> predict) {
        var list = source.ToArray();

        for (int i = 0; i < list.Length; i++) {
            if (predict.Invoke(list[i])) {
                return i;
            }
        }

        return 0;
    }

    public static Vector2 AsScreen(this Transform transform) {
        return Camera.main.ScreenToWorldPoint(transform.position);
    }
    
    public static T FindOf<T>(this IEnumerable<T> source, Func<T, bool> predicate, T defaults = default) where T: class {
        var result = source.FirstOrDefault(predicate);

        return result == null ? defaults : result;
    }

    public static T CastTo<T>(this object source) {
        return (T)source;
    }
    
    public static bool TryGetAttribute<TAttribute>(this Type type, out TAttribute attribute)
        where TAttribute : Attribute {
        attribute = type.GetCustomAttributes(false).OfType<TAttribute>().FirstOrDefault();

        return attribute != null;
    }

    public static T GetDictionary<T>(this Dictionary<string, T> source, string key, T defaults = default(T)) {
        return source.GetValueOrDefault(key, defaults);
    }
    

    public static string Truncate(this string source, int max) {
        var truncated = source.Length >= max;

        return truncated? source.Substring(0, max) + " ...": source;
    }
    
    public static T[] JoinWith<T>(this T source, params T[] args) {
        List<T> list = new List<T> { source };
        list.AddRange(args);
        return list.ToArray();
    }

    public static float GetRectangleWidth(this RectTransform source, float offset) {
        var corners = new Vector3[4];

        source.GetWorldCorners(corners);
        
        return Mathf.Lerp(corners[0].x, corners[3].x - 24, offset);
    }

    public static float GetRectangleWidth(this Transform source, float offset) {
        if (source is RectTransform rect) return rect.GetRectangleWidth(offset);

        return offset;
    }
    
    public static string ToStringLine(this IEnumerable<string> source, string separate = ", ") {
        var count = source.Count();
        var builder = new StringBuilder(count);

        source.For((i, item) => {
            var separator = i + 2 <= count? separate: "";
            builder.Append(item + separator);
        });

        return builder.ToString();
    }

    public static string WrapColors(this string source, Color color) => $"<color={color.ToByteColor()}>{source}</color>";

    public static string ToByteColor(this Color color) => $"#{(byte)(color.r * 255):X2}{(byte)(color.g * 255):X2}{(byte)(color.b * 255):X2}";
    
    public static Color ToColor(this string hex) {
        hex = hex.Replace ("0x", "");//in case the string is formatted 0xFFFFFF
        hex = hex.Replace ("#", "");//in case the string is formatted #FFFFFF
        var a = (byte)255;//assume fully visible unless specified in hex
        var r = byte.Parse(hex.Substring(0,2), System.Globalization.NumberStyles.HexNumber);
        var g = byte.Parse(hex.Substring(2,2), System.Globalization.NumberStyles.HexNumber);
        var b = byte.Parse(hex.Substring(4,2), System.Globalization.NumberStyles.HexNumber);
        
        if(hex.Length == 8){
            a = byte.Parse(hex.Substring(6,2), System.Globalization.NumberStyles.HexNumber);
        }
        return new Color32(r, g, b, a);
    }
    public static string ToCamelCase(this string source) => source.Substring(0, 1).ToLower() + source.Substring(1);
    public static string GetTypeToCall(this object source) => source.GetType().ToString().ToCamelCase();

    public static long ToUnixMilliseconds(this DateTime dateTime) {
        var span = new DateTimeOffset(dateTime);

        return span.ToUnixTimeMilliseconds();
    }

    public static DateTime ToDateTime(this long source) => DateTimeOffset.FromUnixTimeMilliseconds(source).DateTime;

    public static bool IsToday(this long unix) {
        var date = unix.ToDateTime();
        return date.Date == DateTime.Today;
    }

    public static bool InRange(this long unix, int minutes) {
        var date = unix.ToDateTime();
        return date.AddMinutes(minutes) >= DateTime.Now;
    }

    public static bool IsNullOrEmpty(this string source) => string.IsNullOrEmpty(source);
    public static bool IsHttpUrl(this string source) => !string.IsNullOrEmpty(source) && source.Replace("<u>", "").StartsWith("http");

    public static T ValidateComponent<T>(this T source, MonoBehaviour host) where T: Component {
        if (source == null)
            return host.GetComponent<T>();

        return source;
    }
    
    public static T ValidateComponentInChildren<T>(this T source, MonoBehaviour host) where T: Component {
        if (source == null)
            return host.GetComponentInChildren<T>();

        return source;
    }
    
    
    
    public static string Serialize(this object source) => source != null? JsonConvert.SerializeObject(source) : "{}";
    public static T Deserialize<T>(this string source) => JsonConvert.DeserializeObject<T>(source);
    public static T Deserialize<T>(this object source) => source.ToString().Deserialize<T>();
    
    public static IEnumerable<T> Shuffle<T> (this IEnumerable<T> array) {
        var buffer = array.ToArray();
        
        var n = buffer.Length;
        while (n > 1) 
        {
            var k = _random.Next(n--);
            (buffer[n], buffer[k]) = (buffer[k], buffer[n]);
        }

        return buffer;
    }
    
    public static DateTime Next(this DateTime from, DayOfWeek dayOfWeek)
    {
        var start = (int)from.DayOfWeek;
        var target = (int)dayOfWeek;
        if (target <= start)
            target += 7;
        return from.AddDays(target - start);
    }

    

    public static void Fade(this Image source, float alpha) {
        var color = source.color;
        color.a = alpha;
        source.color = color;
    }

}