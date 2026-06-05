using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace ConsPlusLame
{
    internal class Test
    {
        public List<string> LameNames;//
        public string TestName; //
        public string Param; //
        public List<string> OutputNames;

        public List<long> Time;
        public bool IsDifference = false;

        public Test(string p, string t)
        {
            Param = p;
            TestName = t;
            LameNames = new List<string>();
            Time = new List<long>();
            OutputNames = new List<string>();
        }

        public Test()
        {
            Param = "";
            TestName = "";
            LameNames = new List<string>();
            Time = new List<long>();
            OutputNames = new List<string>();
        }

        public override string ToString()
        {
            var st = new StringBuilder();

            st.AppendLine("Тестовый файл:\n" + TestName);
            st.AppendLine("Параметры сжатия:\n" + Param);

            st.AppendLine("Результаты:");

            for (int i = 0; i<LameNames.Count; i++) { 
                st.AppendLine("     Путь к Lame: " + LameNames[i].ToString());
                st.AppendLine("     Путь к выходному файлу: " + OutputNames[i].ToString());
                st.AppendLine("     Время выполнения в мс: " + Time[i].ToString());
                //st.AppendLine("");
            }

            st.AppendLine("Различия " + (IsEqualMD5() ? "Нет" : "Есть"));

            return st.ToString();
        }

        public bool IsEqualMD5()
        {
            string hash = "";

            using (var stream = File.OpenRead(OutputNames[0]))
            {
                hash = BitConverter.ToString(MD5.HashData(stream));
            }


            //Console.WriteLine(hash);
            for (int i = 1; i < OutputNames.Count; i++)
            {
                string tmpHash = "";

                using (var stream = File.OpenRead(OutputNames[i]))
                {
                    tmpHash = BitConverter.ToString(MD5.HashData(stream));
                    //Console.WriteLine(tmpHash);

                    if (tmpHash != hash)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
