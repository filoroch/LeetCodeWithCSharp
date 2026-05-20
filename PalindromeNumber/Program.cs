using System.ComponentModel.DataAnnotations;

var result = IsPalindrome(11);
var otherResult = new Solution().IsPalindrome(11);

Console.WriteLine(result);
Console.WriteLine(otherResult);

static bool IsPalindrome(int x)
{
    var _converted = x.ToString();
    List<char> converted = _converted.ToList();

    if (converted.Count() <= 1)
    {
        return true;
    }

    var first = converted[0];
    var last = converted[^1];
    
    while (converted.Count > 1)
    {
        for (int i = 0; i < converted.Count(); i++)
        {
            if (first == last)
            {
                converted.RemoveAt(0);
                
                if (converted.Count > 1)
                {
                    converted.RemoveAt(converted.Count - 1);

                    first = converted[0];
                    last = converted[^1];
                }
            }
            else
            {
                return false;
            }
        }
    }
    return true;
}