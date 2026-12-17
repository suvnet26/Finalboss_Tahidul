using System.Data;
using Finalboss_Tahidul.Data;

namespace Finalboss_Tahidul.Tests;

public class DbAccessedException : Exception { }

public class FakeConnectionFactory : IDbConnectionFactory
{
    public int CreateCount { get; private set; }

    public IDbConnection CreateConnection()
    {
        CreateCount++;
        throw new DbAccessedException();
    }
}
