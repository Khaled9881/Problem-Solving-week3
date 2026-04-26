namespace Longest_Palindrome_Length
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] freq = new int[256];

            //string arr = "abccccdd";
            string arr = Console.ReadLine();

            foreach (char c in arr)
                freq[c]++;

            bool iseven = false;
            int res = 0;
            for (int i = 0; i < freq.Length; i++)
            {
                if (freq[i] != 0 && freq[i] % 2 == 0)
                {
                    res += freq[i];
                }
                else if (freq[i] != 0 && freq[i] % 2 != 0)
                {
                    freq[i] = freq[i] - 1;
                    res += freq[i];
                    iseven = true;
                }
            }

            if (iseven)
                res++;

            Console.WriteLine(res);
        }
    }
}
