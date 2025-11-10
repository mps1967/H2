namespace H2.Util
{
    public class Args
    {
        public Args(string[] args)
        {
            All = args;
        }
        public string? Arg(string prefix)
        {
            foreach (var a in All)
            {
                if (a.StartsWith(prefix)) return a;
            }
            return null;
        }
        public string[] All { get; set; }

    }
}
