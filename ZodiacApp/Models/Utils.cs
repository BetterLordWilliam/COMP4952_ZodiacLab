using System;

namespace ZodiacApp.Models;

public class Utils
{
    private static Zodiac[] zodiacs = [
        new Zodiac("", "Monkey"),
        new Zodiac("", "Rooster"),
        new Zodiac("" ,"Dog"),
        new Zodiac("" ,"Pig"),
        new Zodiac("" ,"Rat"),
        new Zodiac("" ,"Ox"),
        new Zodiac("" ,"Tigger"),
        new Zodiac("" ,"Rabbit"),
        new Zodiac("" ,"Dragon"),
        new Zodiac("" ,"Snake"),
        new Zodiac("" ,"Horse"),
        new Zodiac("" ,"Goat")
    ];

    public static Zodiac GetZodiac(int number)
    {
        int remainder = number % 12;
        return zodiacs[remainder];
    }
}
