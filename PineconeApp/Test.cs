using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
public class MyData(float[] arr)
{
    public void PrintData() => Console.WriteLine(string.Join(" ", arr));
}

public class Person
{
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public string Name { get; set; }
    public int Age { get; set; }

}

public record PersonRec
{
    public PersonRec(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public string Name { get; set; }
    public int Age { get; set; }

}