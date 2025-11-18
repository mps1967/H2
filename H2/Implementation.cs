using H2.Abstract;
using H2.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H2
{
    internal class Implementation
    {
        public static int YPRICE = 80;
        public static int SPRICE = 120;
        public static int OPRICE = 90;
        public static string MENU =
            "+åldern, +ung, -ung, +vuxen, -vuxen, +pensionär, -pensionär, -gratis, ny, AAA, BBB";
        public static int MAX_PEOPLE = 10;
        public static string TOO_MANY = "sällskapet är för stort!";
        public static string AGE_PROMPT = "kunders ålder:";
        public Implementation(IConsole console)
        {
            Console = console;
        }
        public void Run()
        {
            int err_count = 0;
            while (true)
            {
                Menu menu = new Menu(Description(), MENU);
                string? err = ProcessInput(menu.Run(Console));
                if (err != null)
                {
                    ++err_count;
                    Console.Write(err);
                    Console.Write(Environment.NewLine);
                    if (err_count >= 10)
                    {
                        Console.Write("för många fel!");
                        Console.Exit(0);
                    }
                    continue;
                }
                err_count = 0;
            }
        }
        private string? ProcessAgeYoung()
        {
            Console.Write($"Ungdomspris: {YPRICE}kr.{Environment.NewLine}");
            return RunAdd(ref young_);
        }

        private string? ProcessAgeOld()
        {
            Console.Write($"Pensionärspris: {OPRICE}kr.{Environment.NewLine}");
            return RunAdd(ref old_);
        }
        private string? ProcessAgeAdult()
        {
            Console.Write($"Standardpris: {SPRICE}kr. {Environment.NewLine}");
            return RunAdd(ref standard_);
        }
        private string? ProcessAgeFree()
        {
            Console.Write("Pris: gratis.{Environment.NewLine}");
            return RunAdd(ref free_);
        }
        private string? ProcessAge(int age)
        {
            if (age <= 0) { return null; }
            if (age < 5 || age > 100) return ProcessAgeFree();
            if (age < 20) return ProcessAgeYoung();
            if (age > 64) return ProcessAgeOld();
            return ProcessAgeAdult();
        }
        private string? ProcessInput(int choice)
        {
            switch (choice)
            {
                case 0:
                    Console.Exit(0);
                    return null;
                case 1:
                    int age = NumPrompt.Prompt(Console, AGE_PROMPT, 1, 130);
                    return ProcessAge(age);
                case 2:
                    return RunAdd(ref young_);
                case 3:
                    return RunSubtract(ref young_, "unga");
                case 4:
                    return RunAdd(ref standard_);
                case 5:
                    return RunSubtract(ref standard_, "vuxna");
                case 6:
                    return RunAdd(ref old_);
                case 7:
                    return RunSubtract(ref old_, "pensionärer");
                case 8:
                    return RunSubtract(ref free_, " gratis bilietter");
                case 9:
                    young_ = standard_ = old_ = free_ = 0;
                    return null;
                case 10:
                    return Game1();
                case 11:
                    return Game2();
                default:
                    return "invalid input!";

            }
        }
        private string? RunAdd(ref int what)
        {
            if (TooMany()) return TOO_MANY;
            ++what;
            return null;
        }
        private string? RunSubtract(ref int what, string desc)
        {
            if (what == 0) return $"0 {desc} redan";
            --what;
            return null;
        }
        private bool TooMany() { return People >= MAX_PEOPLE; }

        private int People => young_ + standard_ + old_ + free_;
        private string YDescription()
        {
            int total = young_ * YPRICE;
            return $"{young_} ungdomar x {YPRICE}kr = {total}kr.";
        }
        private string SDescription()
        {
            int total = standard_ * SPRICE;
            return $"{standard_} vuxna x {SPRICE}kr = {total}kr.";
        }
        private string ODescription()
        {
            int total = old_ * OPRICE;
            return $"{old_} pensionärer x {OPRICE} = {total}kr.";
        }
        private string FDescription()
        {
            return $"{free_} gratis biljetter.";
        }
        private string Total()
        {
            int total = young_ * YPRICE + standard_ * SPRICE + old_ * OPRICE;
            return $"Total = {total}kr.";
        }

        private string MenuDescription()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Environment.NewLine);
            sb.Append("+ålder: lägg till biljetten för viss ålder");
            sb.Append("+yng: lägg till en ung person.");
            sb.Append(Environment.NewLine);
            sb.Append("-yng: ta bort en ung person.");
            sb.Append(Environment.NewLine);
            sb.Append("+vuxen: lägg till en vuxen.");
            sb.Append(Environment.NewLine);
            sb.Append("-vuxen: ta bort en vuxen.");
            sb.Append(Environment.NewLine);
            sb.Append("+pensionär: lägg till en pensionär.");
            sb.Append(Environment.NewLine);
            sb.Append("-pensionär: ta bort en pensionär.");
            sb.Append(Environment.NewLine);
            sb.Append("-gratis: ta bort en gratis biliett.");
            sb.Append(Environment.NewLine);
            sb.Append("ny: börja ett nytt sällskap.");
            sb.Append(Environment.NewLine);
            sb.Append("AAA: Upprepa tio gånger .");
            sb.Append(Environment.NewLine);
            sb.Append("BBB. Det tredje ordet.");
            sb.Append(Environment.NewLine);
            return sb.ToString();

        }

        private string GroupDescription()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(YDescription());
            sb.Append(Environment.NewLine);
            sb.Append(SDescription());
            sb.Append(Environment.NewLine);
            sb.Append(ODescription());
            sb.Append(Environment.NewLine);
            sb.Append(FDescription());
            sb.Append(Environment.NewLine);
            sb.Append(Total());
            return sb.ToString();
        }

        private string Description()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Environment.NewLine);
            sb.Append("Det här är huvudmenyn.");
            sb.Append(Environment.NewLine);
            sb.Append("nuvarande beställningen:");
            sb.Append(Environment.NewLine);
            sb.Append(GroupDescription());
            sb.Append(MenuDescription());
            return sb.ToString();
        }

        private string? Game1()
        {
            const string PROMPT10 = "Text att upprepa 10 gånger:";
            string s = StrPrompt.Prompt(Console, PROMPT10);
            if (s.Length == 0) return null;
            List<string> sl = new List<string>();
            for (int i = 1; i <= 10; ++i)
            {
                sl.Add($"{i}.{s}");
            }
            string result = string.Join(", ", sl);
            Console.Write($"{result}{Environment.NewLine}");
            return null;
        }
        private string? Game2()
        {
            const string PROMPT3 = "Mening:";
            const string NOT3 = "minst 3 ord i meningen!";
            string s = StrPrompt.Prompt(Console, PROMPT3);
            if (s.Length == 0) return null;
            char[] whitespace = new char[] { ' ', '\t', '\n', '\r' };
            StringSplitOptions opt =
                StringSplitOptions.TrimEntries |
                StringSplitOptions.RemoveEmptyEntries;
            string[] parts = s.Split(whitespace, opt);
            if (parts.Length < 3) return NOT3;
            Console.Write($"Tredje ordet: {parts[2]}{Environment.NewLine}");
            return null;
        }
        public IConsole Console { get; set; }
        private int young_ = 0;
        private int standard_ = 0;
        private int old_ = 0;
        private int free_ = 0;
    }
}
