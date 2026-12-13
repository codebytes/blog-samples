public sealed class Cat { public string Name = ""; }
public sealed class Dog { public string Name = ""; }
public union Pet(Cat, Dog);
public static class Use
{
    public static string Name(Pet pet) => pet switch { Dog d => d.Name, Cat c => c.Name };
}
