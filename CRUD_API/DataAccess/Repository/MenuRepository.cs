using CRUD_API.DataAccess.Entity;
using Dapper;
using System.Runtime.InteropServices;


namespace CRUD_API.DataAccess.Repository
{
    public interface IMenuRepository
    {
        bool CreateMenu(Menu menu);
        bool UpdateMenu(Menu menu);
        bool DeleteMenu(Menu menu);
        IEnumerable<Menu> GetAllMenu();
        Menu GetMenuById(int id);
        bool DeleteMenu(int id);
    }

    public class MenuRepository : IMenuRepository
    {
        private readonly IAppDbContext context;

        public MenuRepository(IAppDbContext context)
        {
            this.context = context;
        }

        public bool CreateMenu(Menu menu)
        {
            using var connection = context.CreateConnection();
            var sql = @"INSERT INTO Menus (Name, Description, Price, Category)
                        VALUES (@Name, @Description, @Price, @Category)";

            var result = connection.Execute(sql, menu);

            return result > 0;
        }

        public bool DeleteMenu(int id)
        {
            using var connection = context.CreateConnection();
            var sql = "DELETE FROM Menus WHERE Id = @id";
            var result = connection.Execute(sql, new { Id = id });
            return result > 0;
        }

        public bool DeleteMenu(Menu menu)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Menu> GetAllMenu()
        {
             using var connection = context.CreateConnection();
             var sql = "SELECT * FROM Menus";
             return connection.Query<Menu>(sql);
        }

        public Menu? GetMenuById(int id)
        {
            using var connection = context.CreateConnection();
            var sql = "SELECT * FROM Menus WHERE Id = @Id";
            return connection.QuerySingleOrDefault<Menu>(sql, new { Id = id });
        }

        public bool UpdateMenu(Menu menu)
        {
            using var connection = context.CreateConnection();
            var sql = @"UPDATE Menus
            SET
                Name = @Name,
                Description = @Description,
                Price = @Price,
                Category = @Category
            WHERE Id = @Id";

            var result = connection.Execute(sql, menu);

            return result > 0;

        }
    }
}
