namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string test = Console.ReadLine();
            Stack<char> res = new Stack<char>();

            for (int i = 0; i < test.Length; i++)
            {
                if (test[i] == ' ' && res.Count > 0)
                {
                    while (res.Count > 0)
                        Console.Write(res.Pop());

                    Console.Write(" ");
                }
                else
                    res.Push(test[i]);
            }

            if (res.Count > 0)
            {
                while (res.Count > 0)
                {
                    if (res.Peek() != ' ')
                        Console.Write(res.Pop());
                    else
                        res.Pop();

                }

            }
        }
    }

}
