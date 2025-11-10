namespace H2.Abstract
{
    public interface IConsole
    {
        string ReadLine();
        void Write(string s);
        void Exit(int exitCode);
    }
}
