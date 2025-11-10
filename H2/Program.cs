using H2.Abstract;
using H2.Util;
namespace H2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Args args_obj = new Args(args);
            IConsole console = new RealConsole(args_obj.Arg("--recording") != null);
            var imp = new Implementation(console);
            imp.Run();
        }
    }
}
