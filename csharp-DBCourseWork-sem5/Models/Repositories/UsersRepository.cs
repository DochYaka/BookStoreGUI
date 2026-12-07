using BookStore.Auth;
using BookStore.Auth.Models.Interfaces;
using BookStore.Auth.Sevices;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace csharp_DBCourseWork_sem5.Models.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public UsersRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<User?> GetUserByLoginAsync(string login)
        {
            try
            {
                await using var _db = await _factory.CreateDbContextAsync();

                return await _db.Users
                    .Where(u => u.Login == login)
                    .Select(u => new User 
                    { 
                        Id = u.Id, 
                        Login = u.Login, 
                        PasswordHash = u.PasswordHash,
                        Salt = u.Salt,
                        Role = u.Role
                    })
                    .FirstOrDefaultAsync();
            }
            catch (NpgsqlException ex) when (ex is not PostgresException)
            {
                throw new DatabaseUnavailableException("База данных недоступна.", ex);
            }
            catch (TimeoutException ex)
            {
                throw new DatabaseUnavailableException("Таймаут подключения к БД.", ex);
            }
        }

        public async Task SaveUserAsync(User user)
        {
            try
            {
                await using var db = await _factory.CreateDbContextAsync();

                var entity = await db.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
                if (entity == null)
                {
                    entity = new Entities.User { Id = user.Id };
                    db.Users.Add(entity);
                }

                entity.Login = user.Login;
                entity.PasswordHash = user.PasswordHash;
                entity.Salt = user.Salt;

                await db.SaveChangesAsync();
            }
            catch (NpgsqlException ex) when (ex is not PostgresException)
            {
                throw new DatabaseUnavailableException("База данных недоступна.", ex);
            }
            catch (TimeoutException ex)
            {
                throw new DatabaseUnavailableException("Таймаут подключения к БД.", ex);
            }
        }
    }
}