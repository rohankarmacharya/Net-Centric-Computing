using System;
namespace Indexer
{
    class Program  //main class
    {
        class IndexerClass   //nested class
        {
             string[] names = new string[10];

            public string this[int i]
            {
                get
                {
                    return names[i];
                }
                set
                {
                    names[i] = value;
                }
            }
        }
        static void Main(string[] args)
        {
            IndexerClass Team = new IndexerClass();
            Team[0] = "Jiya";
            Team[1] = "Hona";
            Console.WriteLine(Team[1]);
        }
    }
}