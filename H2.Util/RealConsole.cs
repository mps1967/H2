using H2.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H2.Util
{
    public class RealConsole : IConsole
    {
        public RealConsole(bool recording = false)
        {
            recording_ = recording;
        }
        public void Write(string s)
        {
            Console.Write(s);
            Record("WRITE", s);
        }
        public string ReadLine()
        {
            var s = Console.ReadLine() ?? string.Empty;
            Record("READ", s);
            return s;
        }
        public void Exit(int exitCode)
        {
            Record("END", "0");
            Environment.Exit(exitCode);
        }

        private string escape_string(string s)
        {
            var b = new StringBuilder();
            b.Append('@');
            b.Append('"');
            foreach (var c in s)
            {
                if (c == '"')
                {
                    b.Append('"');  // duplicate quotes
                }
                b.Append(c);
            }
            b.Append('"');
            return b.ToString();
        }

        private void Record(string op, string s)
        {
            if (!recording_) return;
            var b = new StringBuilder();
            b.Append("mc.Add(new MockConsole.Line(MockConsole.Operation.");
            b.Append(op);
            b.Append(",");
            b.Append(escape_string(s));
            b.Append("));");
            Console.Error.WriteLine(b.ToString());

        }

        private bool recording_;
    }
}
