using System;
using System.Net;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            // ข้อ 1
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            numberconvert.NumberConversion nc = new numberconvert.NumberConversion();
            Console.WriteLine(nc.NumberToWords(11));

            // ข้อ 3
            UCService.UnitConversionImplService service = new UCService.UnitConversionImplService();
            double result = service.c2f(30.0);
            Console.WriteLine(result);

            Console.ReadKey();
        }
    }
}