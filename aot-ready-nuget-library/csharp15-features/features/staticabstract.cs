public interface IParser<T> where T : IParser<T>
{
    static abstract T Parse(string s);
}
