using System;
using System.Data;
using Npgsql;

namespace Infrastructure.Context;

public class DateContext
{
   private const string ConnectionString=@"Host=localhost;
                                    Port=5432;
                                    Username=postgres;
                                    Database=EXAM_6_Workspace_db;
                                    Password=12345";
    public IDbConnection GetDbConnection()
    {
        var connection=new NpgsqlConnection(ConnectionString);
        connection.Open();

        return connection;
    }
}
