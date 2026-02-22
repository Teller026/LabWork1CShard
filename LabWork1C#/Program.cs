using System;

class MyString
{
    private string text;

    public MyString(string t)
    {
        text = t;
    }

    public int Length()
    {
        return text.Length;
    }

    public string Reverse()
    {
        char[] arr = text.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    public string Row()
    {
        return text;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter numbers: ");
        string s = Console.ReadLine();

        MyString obj = new MyString(s);

        Console.WriteLine("Row: " + obj.Row());
        Console.WriteLine("Length: " + obj.Length());
        Console.WriteLine("Reverse: " + obj.Reverse());
    }
}