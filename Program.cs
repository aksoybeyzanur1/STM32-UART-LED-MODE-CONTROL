using System;
using System.IO.Ports;
class Program
{
    static void Main()
    {
        SerialPort p=new SerialPort("COM11",115200);
        p.Open();
        Console.WriteLine("0:OFF|1:ON|2:SLOW|3:FAST|q:EXIT");
            while(true)
        {
            char c = Console.ReadKey(true).KeyChar;
            if (c == 'q') break;
            if("0123".IndexOf(c)>=0)
            {
                p.Write(c.ToString());
                Console.WriteLine("Sent:" + c);

            }
        }
        p.Close();
    }
}