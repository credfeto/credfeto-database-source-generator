using System.Collections.Generic;
using System.Linq;

namespace Credfeto.Database.Source.Generation.Extensions;

public static class EnumerableExtensions
{
    public static IEnumerable<TItemType> RemoveNulls<TItemType>(this IEnumerable<TItemType?> source)
        where TItemType : class
    {
        return source.OfType<TItemType>();
    }

    public static IEnumerable<TItemType> RemoveNulls<TItemType>(this IEnumerable<TItemType?> source)
        where TItemType : struct
    {
        foreach (TItemType? item in source)
        {
            if (item.HasValue)
            {
                yield return item.Value;
            }
        }
    }
}
