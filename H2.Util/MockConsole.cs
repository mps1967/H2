using H2.Abstract;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H2.Util
{
    public class MockConsole : IConsole
    {
        public enum Operation { END, READ, WRITE };
        public record Line(Operation Op, string Text);
        public void Write(string s)
        {
            Debug.Assert(enumerator_ != null);
            Debug.Assert(enumerator_.MoveNext());
            Debug.Assert(enumerator_.Current.Op == Operation.WRITE);
            Debug.Assert(enumerator_.Current.Text == s);
        }

        public string ReadLine()
        {
            Debug.Assert(enumerator_ != null);
            Debug.Assert(enumerator_.MoveNext());
            Debug.Assert(enumerator_.Current.Op == Operation.READ);
            return enumerator_.Current.Text;
        }

        public void Exit(int ignored)
        {
            Debug.Assert(enumerator_ != null);
            Debug.Assert(enumerator_.MoveNext());
            Debug.Assert(enumerator_.Current.Op == Operation.END);
            Debug.Assert(!enumerator_.MoveNext());
            enumerator_ = null;
            expected_.Clear();
        }

        public void AddLine(Line l)
        {
            expected_.Append(l);
            if (l.Op == Operation.END)
            {
                enumerator_ = expected_.GetEnumerator();
            }
        }
        private List<Line> expected_ = new List<Line>();
        private IEnumerator<Line>? enumerator_;
    }
}
