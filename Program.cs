namespace basisprogrammering_FunctionWithMultipleParams
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Eksempler på funktionskald
            CalculateWithBool(true, 5, 3, "Dee");
            CalculateWithBool(false, 10, 7, "Gene");
            CalculateWithBool(true, 20, 30, "Mustaine");
        }

        /// <summary>
        /// Functions that either adds two numbers or subtracts them.
        /// </summary>
        /// <param name="add">If true adds a and b, if false subtracts b from a</param>
        /// <param name="a">First number</param>
        /// <param name="b">Second number</param>
        /// <param name="name">Name of the user using the function</param>
        static void CalculateWithBool(bool add, int a, int b, string name)
        {
            int result;
            if (add)
            {
                result = a + b;
            }
            else
            {
                result = a - b;
            }

            Console.WriteLine($"{name}, resultatet af udregningen var: {result}");
        }
    }
}
