using _01_ADO.NET.ConnectionString;
using _01_ADO.NET.Execute_Non_Query;
using _01_ADO.NET.Execute_Raw_Sql;
using Microsoft.Extensions.Configuration;
using System;

namespace ADO.NET
{

    class program
    {
        public static void Main()
        {
            // clsConnectionString.ConnectionStringMethode();

            // clsExecuteRawSql.ExecuteRawSqlMethode();

            clsExecuteNonQuery.ExecuteNonQueryMethode();


            Console.ReadKey();
        }
    }
}

