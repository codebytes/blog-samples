public interface IMeasurement
{
    public static double ToMeters(double centimeters) => centimeters / 100;
    static int Count { get; set; }
    static readonly string Name = "m";
}
public static class Use { public static double X() => IMeasurement.ToMeters(250) + IMeasurement.Count + IMeasurement.Name.Length; }
