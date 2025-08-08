using System;

namespace NetGifs.Domain.Repositories;

public interface IRepository
{
    Task SaveChangesAsync();
}
