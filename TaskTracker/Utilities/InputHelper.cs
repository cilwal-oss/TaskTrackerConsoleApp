namespace TaskTracker.Utilities
{
    /// <summary>
    /// Reads console input and asks again until it is valid.
    /// </summary>
    public static class InputHelper
    {
        /// <summary>
        /// Reads text that is not empty.
        /// </summary>
        public static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                // Null means the input was closed, so there is nothing left to ask.
                if (input == null)
                {
                    Environment.Exit(0);
                }

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Please type something.");
            }
        }

        /// <summary>
        /// Reads a whole number above zero.
        /// </summary>
        public static int ReadId(string prompt)
        {
            while (true)
            {
                if (int.TryParse(ReadText(prompt), out int id) && id > 0)
                {
                    return id;
                }

                Console.WriteLine("Enter a whole number above 0.");
            }
        }

        /// <summary>
        /// Reads a date typed as yyyy-MM-dd.
        /// </summary>
        public static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                if (DateTime.TryParseExact(ReadText(prompt), "yyyy-MM-dd", null,
                    System.Globalization.DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Use the format yyyy-MM-dd, for example 2027-01-15.");
            }
        }

        /// <summary>
        /// Reads an enum value, typed as its name or number.
        /// </summary>
        public static T ReadEnum<T>(string prompt) where T : struct, Enum
        {
            string choices = string.Join(", ", Enum.GetValues<T>().Select(v => $"{Convert.ToInt32(v)}={v}"));

            while (true)
            {
                // IsDefined rejects numbers such as 9 that TryParse accepts.
                if (Enum.TryParse(ReadText($"{prompt} ({choices}): "), true, out T value) && Enum.IsDefined(value))
                {
                    return value;
                }

                Console.WriteLine("That is not one of the choices.");
            }
        }
    }
}
