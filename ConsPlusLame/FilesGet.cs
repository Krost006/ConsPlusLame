using System;
using System.Collections.Generic;
using System.Text;
using static ConsPlusLame.Config;

namespace ConsPlusLame
{
    static class FilesGet
    {
        public static List<FileInfo> GetLames()
        {
            Console.WriteLine("Getting lames versions..");
            //Console.WriteLine(ConsPlusLame.Config.LamesPath);

            var mas = new List<FileInfo>();

            string[] dirs = Directory.GetDirectories(ConsPlusLame.Config.LamesPath);

            foreach (string dir in dirs)
            {
                //Console.WriteLine(dir + "\\lame.exe");

                mas.Add(new FileInfo(dir+"\\lame.exe"));

                //Console.WriteLine((new FileInfo(dir + "\\lame.exe").FullName));    
            }

            Console.WriteLine("Lames got!!!");

            return mas;
        }

        public static List<FileInfo> GetTests() {
            Console.WriteLine("Getting test files..");

            var mas = new List<FileInfo>();

            string[] tests = Directory.GetFiles(ConsPlusLame.Config.TestsPath);

            foreach (string test in tests)
            {
                Console.WriteLine(test);

                mas.Add(new FileInfo(test));
            }

            Console.WriteLine("Tests read!!!");

            return mas;
        }
    }
}
