using H2.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H2.Util
{
    public static class NumPrompt
    {
        public static int Prompt(IConsole console, string prompt, int min, int max)
        {
            for (int i = 0; i < 10; ++i)
            {
                console.Write("<enter> eller 0:-->gå tillbaka");
                console.Write(Environment.NewLine);
                console.Write(prompt);
                string? str = console.ReadLine();
                if (str == null) return 0;
                str = str.Trim();
                if (str.Length == 0) return 0;
                int ret;
                if (int.TryParse(str, out ret))
                {
                    if (ret == 0) return 0;
                    if (ret >= min && ret <= max) return ret;
                }
                console.Write("Invalid input!");
                console.Write(Environment.NewLine);
            }
            return 0;  // exit after too many errors.
        }
    }
}
