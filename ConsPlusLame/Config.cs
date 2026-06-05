using System;
using System.Collections.Generic;
using System.Text;

namespace ConsPlusLame
{
    static class Config
    {
        public static string LamesPath = "\\lame";
        public static string TestsPath = "\\tests";
        public static string Output = "\\output";
        public static string Record = "\\record.txt";
        public static List<string> Param = new List<string>();


        public static void ReadConfig() {
            Console.WriteLine("Started to read config...");

            try {

                using (StreamReader fs = new StreamReader("config.txt")) {
                    LamesPath = fs.ReadLine();
                    TestsPath = fs.ReadLine();
                    Output = (new FileInfo(fs.ReadLine())).FullName;
                    Record = fs.ReadLine();

                    string buff = "";
                    while((buff = fs.ReadLine()) != null)
                    {
                        Param.Add(buff);
                    }
                }
            }
   
            catch(Exception e){
                Console.WriteLine("Some trouble with config. Ensure that \"config.txt\" in the same directory.");
                Console.WriteLine(e.ToString());
                Environment.Exit(0);
            }

            Console.WriteLine("Config read!!!");
        }




    }
}
