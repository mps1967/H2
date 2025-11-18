using H2.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H2.Util
{
    public record Menu(string Description, string Choices)
    {
        public int Run(IConsole console)
        {
            StringSplitOptions opt = StringSplitOptions.RemoveEmptyEntries
                | StringSplitOptions.TrimEntries;
            string[] parts = Choices.Split(",", opt);
            StringBuilder sb = new StringBuilder();
            sb.Append("0.exit ");
            int num = 0;
            foreach (string part in parts)
            {
                ++num;
                sb.Append($"{num}.{part} ");
            }
            for (int i = 0; i < 10; ++i)
            {
                console.Write(Description);
                console.Write(Environment.NewLine);
                console.Write(sb.ToString());
                console.Write(Environment.NewLine);
                Console.Write(":");
                string choice = console.ReadLine();
                if (choice == null) return 0;
                choice = choice.Trim();
                if (choice.Length == 0) return 0;
                int ret;
                if (int.TryParse(choice, out ret))
                {
                    if (ret >= 0 && ret <= num) return ret;
                }
                console.Write("invalid input!");
                console.Write(Environment.NewLine);
            }
            return 0;  // exit after too many errors.
        }
    }
}
