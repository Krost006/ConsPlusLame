using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace ConsPlusLame
{
    static class RunTest
    {
        //Returns time of execution in ms
        public static long RunLame(FileInfo lame, string param, FileInfo file, string name)
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = lame.FullName,           // полный путь к lame.exe
                    Arguments = param + " " + file.FullName + " " + Config.Output + "\\" + name,              // аргументы в кавычках
                    UseShellExecute = false,       // обязательно false
                    CreateNoWindow = true,
                    RedirectStandardOutput = false,
                    RedirectStandardError = false
                }
            };
         
            var sw = Stopwatch.StartNew();
            Console.WriteLine(lame.FullName + " " + param + " " + file.FullName + " " + Config.Output + "\\" + name);
            //Console.WriteLine("With arguments: " + processStartInfo.Arguments);

            sw.Start();

            process.Start();
            process.WaitForExit();

            sw.Stop();

            Console.WriteLine("Processing complated.");

            return sw.ElapsedMilliseconds;
        }

        public static void RunTests()
        {
            ConsPlusLame.Config.ReadConfig();

            var record = new ConsPlusLame.Record();

            List<FileInfo> tests = ConsPlusLame.FilesGet.GetTests();
            List<FileInfo> lames = ConsPlusLame.FilesGet.GetLames();

            int param_n = 0;

            var log = new StringBuilder();

            Console.WriteLine("Readed " + tests.Count.ToString() + " tests");
            record.Log("Readed " + tests.Count.ToString() + " tests");

            Console.WriteLine("Readed " + tests.Count.ToString() + " lames");
            record.Log("Readed " + tests.Count.ToString() + " lames");

            Console.WriteLine("Testing strarting...");


            foreach (string p in ConsPlusLame.Config.Param)
            {
                Console.WriteLine("\nParam " + param_n.ToString() + ":\n" + p);
                record.Log("Param " + param_n.ToString() + ":\n" + p);

                param_n++;

                int test_n = 0;

                foreach (FileInfo f in tests) {
                    Console.WriteLine("Test number " + test_n.ToString() + ":\n" + f.Name);
                    record.Log("Test number " + test_n.ToString() + ":\n" + f.Name);

                    Test t = new Test(p, f.FullName);

                    test_n++;
                    int lame_n = 0;
                    foreach (FileInfo l in lames) { 
                        lame_n++;

                        Console.WriteLine("Lame number " + lame_n.ToString() + ":\n" + l.DirectoryName);
                        record.Log("Lame number " + lame_n.ToString() + ":\n" + l.DirectoryName);

                        Console.WriteLine("===========================================================");

                        string outputName = "out" + lame_n.ToString() + test_n.ToString() + param_n.ToString() + ".mp3";

                        long time = RunLame(l, p, f, outputName);
                        t.LameNames.Add(l.FullName);
                        t.OutputNames.Add(ConsPlusLame.Config.Output + "/" + outputName);
                        t.Time.Add(time);

                    }

                    record.Tests.Add(t);
                }
            }

            Console.WriteLine("Testing ended!!!!");
            record.Log("Testing ended!!!!");

            Console.WriteLine("Writing report...");
            record.MakeRecord();
            Console.WriteLine("Report wrote!!!");
        }
    }
}
