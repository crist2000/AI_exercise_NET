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

    public static void PrintWarn(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintSamePos(string msg)
    {
        //Console.Clear();
        Console.WriteLine("\n");
        var origRow = Console.CursorTop;
        var origCol = Console.CursorLeft;
        Console.SetCursorPosition(origRow, origCol);
        Console.WriteLine(msg);
    }
}

