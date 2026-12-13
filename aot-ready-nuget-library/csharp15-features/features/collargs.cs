using System;
using System.Collections.Generic;
public static class Use
{
    public static HashSet<string> X(string[] values)
    {
        List<string> names = [with(capacity: values.Length * 2), .. values];
        HashSet<string> set = [with(StringComparer.OrdinalIgnoreCase), .. names];
        return set;
    }
}
