using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Solution
{

    /*
     * Complete the getMoneySpent function below.
     */
    static int getMoneySpent(int[] keyboards, int[] drives, int b)
    {
        int biggestspend = -1;
        /*
         * Write your code here.
         */
        for (int keyboard = 0; keyboard < keyboards.Length; keyboard++)
        {
            for (int drive = 0; drive < drives.Length; drive++)
            {
                if (keyboards[keyboard] + drives[drive] > biggestspend && keyboards[keyboard] + drives[drive] <= b)
                {
                    biggestspend = keyboards[keyboard] + drives[drive];
                }

            }
        }
        if (biggestspend == -1)
            return -1;
        return biggestspend;


    }

    static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "output.txt"), true);

        string[] bnm = Console.ReadLine().Split(' ');

        int b = Convert.ToInt32(bnm[0]);

        int n = Convert.ToInt32(bnm[1]);

        int m = Convert.ToInt32(bnm[2]);

        int[] keyboards = Array.ConvertAll(Console.ReadLine().Split(' '), keyboardsTemp => Convert.ToInt32(keyboardsTemp))
        ;

        int[] drives = Array.ConvertAll(Console.ReadLine().Split(' '), drivesTemp => Convert.ToInt32(drivesTemp))
        ;
        /*
         * The maximum amount of money she can spend on a keyboard and USB drive, or -1 if she can't purchase both items
         */

        int moneySpent = getMoneySpent(keyboards, drives, b);

        textWriter.WriteLine(moneySpent);

        textWriter.Flush();
        textWriter.Close();
    }
}
