using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.PortableExecutable;
using System.Text;

namespace _01_ADO.NET.Execute_Raw_Sql
{
    internal class clsExecuteRawSql
    {
        public static void ExecuteRawSqlMethode()
        {
            var configuration = new ConfigurationBuilder().AddJsonFile("AppSeting.json").Build();


            var connection = new SqlConnection(configuration.GetSection("constr").Value);


            var query = "SELECT * FROM Wallets";

            SqlCommand command = new SqlCommand(query, connection);

            command.CommandType = CommandType.Text;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                Wallet wallet;

                while(reader.Read())
                {
                    wallet = new Wallet
                    {
                        Id = reader.GetInt32("Id"),
                        Holder = reader.GetString("Holder"),
                        Balance = reader.GetDecimal("Balance"),

                    };

                    Console.WriteLine(wallet);

                }

                reader.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : " + ex.Message);
            }

            finally
            {
                
                connection.Close();
            }
            

        }

    }
}
