using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace INV.Repositorie.Shared.DbConnection;

public static class ConnectionStringHelper
{
    private static IConfiguration? _configuration;

    public static void Configure(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public static string ConnectionString
        => _configuration!.GetConnectionString("INV")!;
}
