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
            "+ung, -ung, +vuxen, -vuxen, +pensionär, -pensionär, ny";
        public static int MAX_PEOPLE = 10;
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

        private string? ProcessInput(int choice)
        {
            switch (choice)
            {
                case 0:
                    Console.Exit(0);
                    return null;
                case 1:
                    return RunAdd(ref young_);
                case 2:
                    return RunSubtract(ref young_, "unga");
                case 3:
                    return RunAdd(ref standard_);
                case 4:
                    return RunSubtract(ref standard_, "vuxna");
                case 5:
                    return RunAdd(ref old_);
                case 6:
                    return RunSubtract(ref old_, "pensionärer");
                case 7:
                    young_ = standard_ = old_ = 0;
                    return null;
                default:
                    return "invalid input!";

            }
        }
        private string? RunAdd(ref int what)
        {
            if (TooMany()) return "sällskapet är för stort!";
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

        private int People => young_ + standard_ + old_;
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
        private string Total()
        {
            int total = young_ * YPRICE + standard_ * SPRICE + old_ * OPRICE;
            return $"Total = {total}kr.";
        }

        private string MenuDescription()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Environment.NewLine);
            sb.Append("+yng: lägg till en yng person.");
            sb.Append(Environment.NewLine);
            sb.Append("-yng: ta bort en yng person.");
            sb.Append(Environment.NewLine);
            sb.Append("+vuxen: lägg till en vuxen.");
            sb.Append(Environment.NewLine);
            sb.Append("-vuxen: ta bort en vuxen.");
            sb.Append(Environment.NewLine);
            sb.Append("+pensionär: lägg till en pensionär.");
            sb.Append(Environment.NewLine);
            sb.Append("-pensionär: ta bort en pensionär.");
            sb.Append("ny: börja ett nytt sällskap.");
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
            sb.Append(Total());
            return sb.ToString();
        }

        private string Description()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Det här är huvudmenyn.");
            sb.Append(Environment.NewLine);
            sb.Append("nuvarande beställningen:");
            sb.Append(Environment.NewLine);
            sb.Append(GroupDescription());
            sb.Append(MenuDescription());
            return sb.ToString();
        }
        public IConsole Console { get; set; }
        private int young_ = 0;
        private int standard_ = 0;
        private int old_ = 0;
    }
}
