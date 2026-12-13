public closed class GateState { }
public sealed class Shut : GateState { }
public sealed class Open : GateState { public float Percent; }
public static class Use
{
    public static string Describe(GateState state) => state switch
    {
        Shut => "closed",
        Open o => o.Percent + "% open",
    };
}
