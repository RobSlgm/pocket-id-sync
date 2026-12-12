using System;
using System.Collections.Generic;

namespace PocketIdSync.Utils;

public sealed class BooleanDefaultEqualityComparer : IEqualityComparer<bool?>
{
    public static readonly BooleanDefaultEqualityComparer Default = new();

    public bool Equals(bool? x, bool? y) => x.GetValueOrDefault() == y.GetValueOrDefault();

    public int GetHashCode(bool? obj) => HashCode.Combine(obj);
}
