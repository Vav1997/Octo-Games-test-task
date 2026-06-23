using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Extensions
{
    public static bool IsNullOrEmpty<T>(this IEnumerable<object> list) {
        return list == null || !list.Any();
    }

    public static bool IsNullOrEmpty<T>(this IEnumerable<T> list) {
        return list == null || !list.Any();
    }

    public static bool IsNullOrEmpty<T>(this IList<T> list) {
        return list == null || list.Count == 0;
    }

    public static bool IsNullOrEmpty<T, TK>(this Dictionary<T, TK> dictionary) {
        return dictionary == null || dictionary.Count == 0;
    }

    public static bool IsNullOrEmpty(this string s) {
        return string.IsNullOrEmpty(s);
    }

    public static bool IsNull(this object obj) {
        return obj is null;
    }

    public static bool NotNull(this object obj) {
        return !(obj is null);
    }
}
