using _01_ADO.NET.Execute_Raw_Sql;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace _01_ADO.NET.Execute_Non_Query
{
    internal class clsExecuteNonQuery
    {
        public static void ExecuteNonQueryMethode()
        {
            var configuration = new ConfigurationBuilder().AddJsonFile("AppSeting.json").Build();


            var connection = new SqlConnection(configuration.GetSection("constr").Value);


            Console.Write("Please Enter The Holder :  ");
            var holder = Console.ReadLine();

            Console.Write("Please Enter The Balance :  ");
            var balance = Convert.ToDecimal(Console.ReadLine());

            var walletToInsert = new Wallet
            {
                Holder = holder,
                Balance = balance
            };


            var query = @"INSERT INTO Wallets (holder, balance)
                
            VALUES (@holder, @balance)";



            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@holder", walletToInsert.Holder);
            command.Parameters.AddWithValue("@balance", walletToInsert.Balance);



            try
            {
                connection.Open();

                int rowAffected = command.ExecuteNonQuery();

                if (rowAffected > 0)
                    Console.WriteLine("Record insert successfly.");
                else
                    Console.WriteLine("Record insertion faild.");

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
