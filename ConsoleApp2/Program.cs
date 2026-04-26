namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] freq = new int[256];
            int res = -1;

            string arr = "leetcode";

            foreach (char c in arr)
            {
                freq[c]++;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                if (freq[arr[i]] == 1)
                {
                    res = i;
                    break;
                }
            }

            Console.WriteLine(res);
        }
    }
}
