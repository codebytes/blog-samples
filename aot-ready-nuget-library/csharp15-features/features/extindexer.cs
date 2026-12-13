using System.Collections.Generic;
using System.Linq;
public static class SequenceIndexer
{
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index);
    }
}
public static class Use { public static int X(IEnumerable<int> n) => n[2]; }
