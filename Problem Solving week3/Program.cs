namespace Problem_Solving_week3
{
    internal class Program
    {


        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            string[] words = new string[n];

            for (int i = 0; i < n; i++)
            {
                words[i] = Console.ReadLine();
            }

            int result = CountAnagramGroups(words);
            Console.WriteLine(result);
        }

        public static class Solution
        {
            public static int CountAnagramGroups(string[] words)
            {

                int[] wordAisce = new int[words.Length];
                for (int i = 0; i < words.Length; i++)
                {
                    for (int j = 0; j < words[i].Length; j++)
                    {
                        wordAisce[i] += (int)words[i][j];
                    }
                }

                HashSet<int> uniq = new HashSet<int>(wordAisce);

                return uniq.Count;


            }
        }
    }


}
