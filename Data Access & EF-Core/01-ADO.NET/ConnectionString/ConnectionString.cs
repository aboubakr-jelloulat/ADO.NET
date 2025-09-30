using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace _01_ADO.NET.ConnectionString
{
    internal class clsConnectionString
    {

        public static void ConnectionStringMethode()
        {
            var configuration = new ConfigurationBuilder().AddJsonFile("AppSeting.json").Build();

            Console.WriteLine("\nPrint Connection String : \n\n");

            Console.WriteLine(configuration.GetSection("constr").Value);

        }

    }
}
