using BFF_Winforce.Infrastructure.Data;

namespace BFF_Winforce.Infrastructure.Repositories;

public abstract class BaseRepository
{
    protected readonly IDbConnectionFactory ConnectionFactory;

    protected BaseRepository(IDbConnectionFactory connectionFactory)
    {
        ConnectionFactory = connectionFactory;
    }
}
