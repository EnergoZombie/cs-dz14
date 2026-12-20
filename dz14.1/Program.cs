namespace dz14._1
{
    internal class Program
    {

        static int SumOfDigits(int number)
        {
            if (number < 0) { number *= -1; }
            int r = 0;
            while (number > 0)
            {
                r += number % 10;
                number /= 10;
            }
            return r;
        }
        static void Main(string[] args)
        {
            int[] numbers = { 2, 54, 75, 83, 81, 121 };

            var resAsc = from n in numbers
                       orderby SumOfDigits(n) ascending
                       select n;
            Console.WriteLine($"Numbers ordered by ascending: {string.Join(", ", resAsc)}");
            var resDesc = from n in numbers
                         orderby SumOfDigits(n) descending
                         select n;
            Console.WriteLine($"Numbers ordered by descending: {string.Join(", ", resDesc)}");
        }
    }
}
