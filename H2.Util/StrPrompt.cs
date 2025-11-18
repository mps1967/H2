using H2.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H2.Util
{
    public static class StrPrompt
    {
        public static string Prompt(IConsole console, string prompt)
        {
            console.Write("<enter>:-->gå tillbaka");
            console.Write(Environment.NewLine);
            console.Write(prompt);
            string? str = console.ReadLine();
            if (str == null) return string.Empty;
            str = str.Trim();
            return str;
        }
    }
}
