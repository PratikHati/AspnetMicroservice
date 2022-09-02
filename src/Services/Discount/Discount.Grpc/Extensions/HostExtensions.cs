using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Discount.Grpc.Extensions
{
    public static class HostExtensions
    {
        public static IHost MigrateDatabase<TContext>(this IHost host, int ? retry = 0) //why retry? becauseof Discount.API is dockerize, that time posgress may not be containerized by docker so try multiple times 
        {
            int retryForAvailability = retry.Value;
            using (var scope = host.Services.CreateScope())
            {   
                var services = scope.ServiceProvider;
                var config = services.GetRequiredService<IConfiguration>();
                var logger = services.GetRequiredService<ILogger<TContext>>();

                try
                {
                    logger.LogInformation("Migrating Postgree db");

                    using var connection = new NpgsqlConnection(config.GetValue<string>("DatabaseSettings:ConnectionString"));
                    connection.Open();

                    using var command = new NpgsqlCommand
                    {
                        Connection = connection    //connect to connectionstring
                    };
                    

                    command.CommandText = "DROP TABLE IF EXISTS Coupon";    //drop already existing table
                    command.ExecuteNonQuery();

                    //Recreate table
                    command.CommandText = @"CREATE TABLE Coupon(Id SERIAL PRIMARY KEY, ProductName VARCHAR(24) NOT NULL, Description TEXT, Amount INT)";
                    command.ExecuteNonQuery();


                    command.CommandText = "INSERT INTO Coupon(ProductName, Description, Amount) VALUES('IPhone X', 'IPhone Discount', 150);";
                    command.ExecuteNonQuery();

                    command.CommandText = "INSERT INTO Coupon(ProductName, Description, Amount) VALUES('Samsung 10', 'Samsung Discount', 100);";
                    command.ExecuteNonQuery();

                    logger.LogInformation("Migration completed");

                }
                catch (NpgsqlException e)
                {
                    //donot throw error, rather try upto 50
                    logger.LogError(e, "An error occurred while migrating the postresql database");

                    if (retryForAvailability < 50)
                    {
                        retryForAvailability++;
                        System.Threading.Thread.Sleep(2000);    //wait for some time till postgressdb is not containerized and started
                        MigrateDatabase<TContext>(host, retryForAvailability);
                    }
                }

                
            };
            return host;
        }
    }
}
