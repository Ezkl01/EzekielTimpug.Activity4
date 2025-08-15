using System;

public static class helper
{
    public static string Checker(double Num)
    {

        if (Num > 0)
        {
            return $"{Num} is Positive number";
        }
        else if (   Num < 0)
        {
            return $"{Num} is Negative number";
        }
        else
        {
            return $"{Num} is Zero";
        }


    }
}



