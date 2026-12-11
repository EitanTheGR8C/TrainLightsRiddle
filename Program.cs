using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainLightsRiddle
{
    internal class Program
    {

        static void Main(string[] args)
        {
            bool c1 = Check("Empty train", BinNodeUtils.FindLength(null) == 0);

            BinNode<bool> train = BinNodeUtils.BuildList(new bool[] { false });
            BinNodeUtils.ToCircular(train);
            bool c2 = Check("One false node", BinNodeUtils.FindLength(train) == 1);

            train = BinNodeUtils.BuildList(new bool[] { true, true, true, true });
            BinNodeUtils.ToCircular(train);
            bool c3 = Check("Four true nodes", BinNodeUtils.FindLength(train) == 4);

            train = BinNodeUtils.BuildList(new bool[] { false, true });
            BinNodeUtils.ToCircular(train);
            bool c4 = Check("Two mixed nodes", BinNodeUtils.FindLength(train) == 2);

            train = BinNodeUtils.BuildList(new bool[] { false, false, false, false, false });
            BinNodeUtils.ToCircular(train);
            bool c5 = Check("Five false nodes", BinNodeUtils.FindLength(train) == 5);

            Check("All checks", c1 && c2 && c3 && c4 && c5);
        }
        public static bool Check(string name, bool condition)
        {
            Console.WriteLine(name + ": " + condition);
            return condition;
        }

        public static BinNode<bool> CreateRandomTrain(int length)
        {
            Random rnd = new Random();
            bool[] lst = new bool[length];

            for (int i = 0; i < length; i++)
            {
                bool randomBool = rnd.Next(2) == 0;
                lst[i] = randomBool;
            }
            return BinNodeUtils.BuildCircular(lst);

        }


        public static int FindLengthOld(BinNode<bool> list)
        {
            bool Even = false;
            if(list == null) 
                return 0;
            int cnt = 1;

            while(true)
            {
                bool on = true;
                if (Even)
                { on = false; }

                for (int i = 0; i < cnt; i++)
                {
                    if (!Even)
                    { list.SetValue(true); }
                    else
                    { list.SetValue(false); }
                    list = list.GetRight();
                }
                for (int i = 0; i < cnt + 1; i++)
                { list = list.GetLeft(); }
                if (list.GetValue() == on)//stoper
                {
                    return cnt;
                }
                for (int i = 0; i < cnt + 1; ++i)
                {
                    list = list.GetRight();
                }

                if (cnt % 2==0)
                { Even = true; }
                else
                { Even = false; }
                cnt++;
            }
        }


        public static int FindLength(BinNode<bool> list)
        {
            if (list == null)
                return 0;

            list.SetValue(false);

            while (true)
            {
                int cnt = 1;
                list = list.GetRight();

                while (list.GetValue())
                {
                    list = list.GetRight();
                    cnt++;
                }

                list.SetValue(true);

                for (int i = 0; i < cnt; i++)
                {
                    list = list.GetLeft();
                }

                if (list.GetValue())
                    return cnt;
            }
        }
    }
}
