using System.Globalization;
using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.Interfaces;
using Microsoft.Data.Sqlite;

namespace McpLayerServer.Infraestructure.Repositories
{
    public class ProductRepository :
        ISaveRepository<ProductDTO>,
        IGetRepository<ProductDTO>
    {
        private const string CreateTableCommandText =
            """
            CREATE TABLE IF NOT EXISTS Products (
                Id TEXT NOT NULL PRIMARY KEY,
                Name TEXT NOT NULL,
                Price TEXT NOT NULL
            );
            """;

        private readonly string _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(AppContext.BaseDirectory, "data.db")
        }.ToString();

        public async Task Save(ProductDTO item)
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            await using var createTableCommand = connection.CreateCommand();
            createTableCommand.CommandText = CreateTableCommandText;
            await createTableCommand.ExecuteNonQueryAsync();

            await using var insertCommand = connection.CreateCommand();
            insertCommand.CommandText =
                """
                INSERT INTO Products (Id, Name, Price)
                VALUES ($id, $name, $price);
                """;
            insertCommand.Parameters.AddWithValue("$id", item.Id.ToString("D"));
            insertCommand.Parameters.AddWithValue("$name", item.Name);
            insertCommand.Parameters.AddWithValue(
                "$price",
                item.Price.ToString(CultureInfo.InvariantCulture));

            await insertCommand.ExecuteNonQueryAsync();
        }

        public List<ProductDTO> Get()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var createTableCommand = connection.CreateCommand();
            createTableCommand.CommandText = CreateTableCommandText;
            createTableCommand.ExecuteNonQuery();

            using var selectCommand = connection.CreateCommand();
            selectCommand.CommandText =
                """
                SELECT Id, Name, Price
                FROM Products;
                """;

            using var reader = selectCommand.ExecuteReader();
            var products = new List<ProductDTO>();

            while (reader.Read())
            {
                products.Add(new ProductDTO
                {
                    Id = Guid.Parse(reader.GetString(0)),
                    Name = reader.GetString(1),
                    Price = decimal.Parse(
                        reader.GetString(2),
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture)
                });
            }

            return products;
        }
    }
}
