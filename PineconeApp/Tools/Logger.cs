using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Text;


internal class Logger
{
    public static void PrintErr(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}

