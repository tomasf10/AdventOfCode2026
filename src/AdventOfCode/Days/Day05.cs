using AdventOfCode.Core;

namespace AdventOfCode.Days;

public class Day05 : ISolution
{
    public int Day => 5;

    /// <summary>
    /// Part 1: TODO
    /// </summary>
    public object Part1(string input)
    {
        var buttons = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var dict = new Dictionary<int, string>();
        var validOperations = 0;
        foreach(var button1 in buttons)
        {
            if (!(button1.Contains("*") || button1.Contains("/") || button1.Contains("oct") || button1.Contains("bksp"))) {
                foreach(var button2 in buttons)
                {
                    foreach(var button3 in buttons)
                    {
                        try
                        {
                            var buttonsOption = new string[] {button1, button2, button3 };
                            var result = 0;
                            foreach(var b in buttonsOption)
                            {
                                switch (b)
                                {
                                    case string s when s.Contains("*"):
                                        Multiply(b, ref result);
                                        break;
                                    case string s when s.Contains("/"):
                                        Divide(b, ref result);
                                        break;
                                    case string s when s.Contains("->"):
                                        Replace(b, ref result);
                                        break;
                                    case string s when s.Contains("oct"):
                                        ToOctal(ref result);
                                        break;
                                    case string s when s.Contains("bksp"):
                                        RemoveRightmostDigit(ref result);
                                        break;
                                    default:
                                        Append(b, ref result);
                                        break;
                                }
                            }

                            if (result != 0 && !dict.ContainsKey(result))
                            {
                                dict.Add(result, $"{result}: {button1} {button2} {button3}");
                                validOperations++;
                            }
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine($"🚨 ERROR - {button1} {button2} {button3} : {e}");
                        }
                    }
                }
            }
        }
        

        Console.WriteLine($"keys count: {dict.Keys.Count}");

        var orderedDict = dict.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);

        foreach (var kvp in orderedDict)
        {
            Console.WriteLine(kvp.Value);
        }

        return dict.Select(kvp => kvp.Key).Sum();
    }

    /// <summary>
    /// Part 2: TODO
    /// </summary>
    public object Part2(string input)
    {
        var buttons = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var dict = new Dictionary<int, string>();
        var validOperations = 0;
        foreach(var button1 in buttons)
        {
            if (!(button1.Contains("*") || button1.Contains("/") || button1.Contains("oct") || button1.Contains("bksp"))) {
                foreach(var button2 in buttons)
                {
                    foreach(var button3 in buttons)
                    {
                        try
                        {
                            var buttonsOption = new string[] {button1, button2, button3 };
                            var result = 0;
                            foreach(var b in buttonsOption)
                            {
                                switch (b)
                                {
                                    case string s when s.Contains("*"):
                                        Multiply(b, ref result);
                                        break;
                                    case string s when s.Contains("/"):
                                        Divide(b, ref result);
                                        break;
                                    case string s when s.Contains("->"):
                                        Replace(b, ref result);
                                        break;
                                    case string s when s.Contains("oct"):
                                        ToOctal(ref result);
                                        break;
                                    case string s when s.Contains("bksp"):
                                        RemoveRightmostDigit(ref result);
                                        break;
                                    default:
                                        Append(b, ref result);
                                        break;
                                }
                            }

                            if (result != 0 && !dict.ContainsKey(result))
                            {
                                dict.Add(result, $"{result}: {button1} {button2} {button3}");
                                validOperations++;
                            }
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine($"🚨 ERROR - {button1} {button2} {button3} : {e}");
                        }
                    }
                }
            }
        }
        

        Console.WriteLine($"keys count: {dict.Keys.Count}");

        return dict.Select(kvp => kvp.Key).Sum();
    }

    private void Append(string button, ref int result)
    {
        string numb = button.Replace("[", "").Replace("]", "");
        if (result == 0)
        {
            result = int.Parse(numb);
        } else
        {
            string newNumb = $"{result}{numb}";
            result = int.Parse(newNumb);
        }        
    }

    private void Multiply(string button, ref int result)
    {
        int startIndex = button.IndexOf('*');
        int endIndex = button.IndexOf(']', startIndex + 1);
        int numb = int.Parse(button[(startIndex + 1)..endIndex]);

        result *= numb;
    }

    private void Divide(string button, ref int result)
    {
        try 
        {
            
            int startIndex = button.IndexOf('/');
            int endIndex = button.IndexOf(']', startIndex + 1);
            int numb = int.Parse(button[(startIndex + 1)..endIndex]);
            
            result = result / numb;
        }
        catch (Exception e)
        {
            Console.WriteLine($"👁️ error div (button: {button} | result: {result})");
        }
    }

    private void Replace(string button, ref int result)
    {
        int startIndex = button.IndexOf('[');
        int endIndex = button.IndexOf('-', startIndex + 1);

        var firstNumb = button[(startIndex + 1)..endIndex];


        startIndex = button.IndexOf('>');
        endIndex = button.IndexOf(']', startIndex + 1);

        var secondNumb = button[(startIndex + 1)..endIndex];

        var newNumb = result.ToString().Replace(firstNumb, secondNumb);

        result = int.Parse(newNumb);
    }

    private void ToOctal(ref int result)
    {
        var octal = Convert.ToString(result, 8);

        result = int.Parse(octal);
    }

    private void RemoveRightmostDigit(ref int result)
    {
        try {
            if (result != 0)
        {
            string newNumb = result.ToString()[..^1];

            result = int.Parse(string.IsNullOrEmpty(newNumb) ? "0" : newNumb);
        }
        }
        catch (Exception e)
        {
            Console.WriteLine($"👁️ error RemoveRightmostDigit (result: {result}): {e}");
        }
    }
}
