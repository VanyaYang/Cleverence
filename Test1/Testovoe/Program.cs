using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections;
public static class Program
{
    public static void Main()
    {
        string str = "aaassbbmmmmw";
        var com = CompresStr(str);
        Console.Write(com);
        Console.WriteLine();
        var decom = DecompresStr(com);
        Console.Write(decom);
    }

    public static string CompresStr(string str)
    {
        if (string.IsNullOrEmpty(str))
        {
            return string.Empty;
        }

        int count = 1;
        string res = "";

        for (int i = 0; i < str.Length; i++)
        {
            if (i == str.Length - 1 || str[i] != str[i + 1])
            {
                res += str[i];

                if (count > 1)
                {
                    res += count;
                }

                count = 1;
            }
            else
            {
                count++;
            }
        }
        return res;
    }

    public static string DecompresStr(string str)
    { 
        if (string.IsNullOrEmpty(str))
        {
            return string.Empty;
        }

        List<char> result = new List<char>();
        int i = 0;

        while (i < str.Length)
        {
            char curChar = str[i];

            int j = i + 1;

            if (j < str.Length && char.IsDigit(str[j]))
            {
                int count = 0;
                while (j < str.Length && char.IsDigit(str[j]))
                {
                    count = count * 10 + (str[j] - '0');
                    j++;
                }
                for (int k = 0; k < count; k++)
                {
                    result.Add(curChar);
                }
                i = j;
            }
            else
            {
                result.Add(curChar);
                i++;
            }
        }
        string res = new string(result.ToArray());

        return res;
    }
}
