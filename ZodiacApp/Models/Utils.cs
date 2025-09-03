using System;

namespace ZodiacApp.Models;

public class Utils
{
    private static readonly int TOO_SMALL = 1900;
    private static readonly int CURRENT_YEAR = DateTime.Now.Year + 1;

    private static Zodiac[] zodiacs = [
        new Zodiac("./images/monkey.png", "Monkey"),
        new Zodiac("./images/rooster.png", "Rooster"),
        new Zodiac("./images/dog.png" ,"Dog"),
        new Zodiac("./images/pig.png" ,"Pig"),
        new Zodiac("./images/rat.png" ,"Rat"),
        new Zodiac("./images/ox.png" ,"Ox"),
        new Zodiac("./images/tigger.png" ,"Tigger"),
        new Zodiac("./images/rabbit.png" ,"Rabbit"),
        new Zodiac("./images/dragon.png" ,"Dragon"),
        new Zodiac("./images/snake.png" ,"Snake"),
        new Zodiac("./images/horse.png" ,"Horse"),
        new Zodiac("./images/goat.png" ,"Goat")
    ];

    public static Zodiac GetZodiac(int number)
    {
        if (number > CURRENT_YEAR || number < TOO_SMALL)
        {
            throw new Exception($"The year is not valid. Must be between {TOO_SMALL} and {DateTime.Now.Year}"); 
        }

        int remainder = number % 12;

        return zodiacs[remainder];
    }
}
