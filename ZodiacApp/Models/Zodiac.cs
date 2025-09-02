using System;

namespace ZodiacApp.Models;

public class Zodiac
{
    public string Image { get; set; }
    public string Name { get; set; }

    public Zodiac(string Image, string Name)
    {
        this.Image = Image;
        this.Name = Name;
    }

    public override string ToString()
    {
        return $"{{Image: {Image}, Name: {Name}}}";
    }
}
