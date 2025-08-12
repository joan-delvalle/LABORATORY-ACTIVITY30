using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY30
{
    internal class Program
    {
        class Money
        {
            public decimal Amount { get; private set; }
            public string CurrencyCode { get; private set; }

            public Money(string input)
            {
                Parse(input);
            }

            private void Parse(string input)
            {
                if (string.IsNullOrWhiteSpace(input))
                    throw new ArgumentException("Empty input is not allowed.");

                string cleaned = input.Trim();

                if (cleaned.StartsWith("$"))
                {
                    CurrencyCode = "USD";
                    cleaned = cleaned.Substring(1);
                }
                else if (cleaned.StartsWith("PHP", StringComparison.OrdinalIgnoreCase))
                {
                    CurrencyCode = "PHP";
                    cleaned = cleaned.Substring(3);
                }
                else if (cleaned.StartsWith("₱"))
                {
                    CurrencyCode = "PHP";
                    cleaned = cleaned.Substring(1);
                }
                else
                {
                    throw new ArgumentException("Unknown or missing currency symbol/code.");
                }

                cleaned = cleaned.Trim();

                bool hasDot = cleaned.Contains(".");
                bool hasComma = cleaned.Contains(",");

                if (hasDot && hasComma)
                {
                    cleaned = cleaned.Replace(",", "");
                }
                else if (hasComma && !hasDot)
                {
                    cleaned = cleaned.Replace(",", ".");
                }
                else
                {
                    cleaned = cleaned.Replace(",", "");
                }

                if (!decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
                {
                    throw new ArgumentException("Invalid numeric format.");
                }

                Amount = value;
            }

            public override string ToString()
            {
                return $"{CurrencyCode} {Amount:F2}";
            }
        }

            static void Main()
            {
                Console.WriteLine("Enter currency amounts (type 'done' to finish):");
                List<Money> amounts = new List<Money>();

                while (true)
                {
                    string input = Console.ReadLine();
                    if (input.Trim().ToLower() == "done")
                        break;

                    try
                    {
                        var money = new Money(input);
                        amounts.Add(money);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }

                var sorted = amounts.OrderBy(m => m.Amount).ToList();

                Console.WriteLine("\nSorted amounts:");
                foreach (var m in sorted)
                {
                    Console.WriteLine(m);
                }

            }
        
    }
}
