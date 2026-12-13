public interface IGreeter
{
    string Name { get; }
    string Greet() => "Hello " + Name;
}
