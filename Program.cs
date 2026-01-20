using System;
using System.Collections.Generic;

class Program {
    static void Main(string[] args) {
        // Test cases
        Console.WriteLine(CheckIfAnagramSecond("listen", "silent")); // true
        Console.WriteLine(CheckIfAnagramSecond("hello", "world"));   // false
    }

    static bool CheckIfAnagram(String str1, String str2)
    {
        if(str1.Length != str2.Length)
            return false;
        // convert strings to char dictionaries if there are duplicated add numbers
        var str1Dict = new Dictionary<char, int>();
        var str2Dict = new Dictionary<char, int>();
        foreach(var c in str1)
        {
            if(str1Dict.ContainsKey(c))
                str1Dict[c]++;
            else
                str1Dict[c] = 1;
        }
        foreach(var c in str2)
        {
            if(str2Dict.ContainsKey(c))
                str2Dict[c]++;
            else
                str2Dict[c] = 1;
        }
        // 
        foreach(var key in str1Dict.Keys)
        {
            if(!str2Dict.ContainsKey(key) || str1Dict[key] != str2Dict[key])
                return false;
        }
        return true;
    }

    static bool CheckIfAnagramSecond(String str1, String str2)
    {
        if(str1.Length != str2.Length)
            return false;
        // convert strings to char dictionaries if there are duplicated add numbers
        var str1Dict = new Dictionary<char, int>();
        foreach(var c in str1)
        {
            if(str1Dict.ContainsKey(c))
                str1Dict[c]++;
            else
                str1Dict[c] = 1;
        }
        foreach(var c in str2)
        {
            if(str1Dict.ContainsKey(c))
                str1Dict[c]--;
            else
                return false;
        }
        return true;
    }
}