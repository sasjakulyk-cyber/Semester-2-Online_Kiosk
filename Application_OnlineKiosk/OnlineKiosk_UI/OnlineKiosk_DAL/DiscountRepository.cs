using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OnlineKiosk_Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineKiosk_DAL
{
    internal class DiscountRepository
    {
        private readonly ILogger<DiscountRepository> _logger;
        private readonly string _connectionString;
        public DiscountRepository(IConfiguration configuration, ILogger<DiscountRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(nameof(configuration), "Connection string is missing in configuration.");
            _logger = logger;
        }
        public IDiscountCalc? GetProductDiscountByProductId(int productId)
        {
            var discounts = GetProductListDiscounts(new List<int> { productId });
            return discounts.TryGetValue(productId, out var discount) ? discount : null;
        }

        public Dictionary<int, IDiscountCalc> GetProductListDiscounts(List<int> productIds)
        {
            var discounts = new Dictionary<int, IDiscountCalc>();
            if (productIds.Count == 0)
            {
                return discounts;
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                // One parameter per id: @p0, @p1, ...
                var parameterNames = productIds.Select((_, i) => $"@p{i}").ToList();

                // Only discounts that are active today. Newest discount first, so when a
                // product has more than one active discount the newest one is kept.
                var query = "SELECT dp.Productid AS ProductId, d.discountType AS DiscountType, dp.percentage AS Percentage " +
                            "FROM [dbo].[Discount_Product] dp " +
                            "INNER JOIN [dbo].[Discount] d ON d.id = dp.Discountid " +
                            $"WHERE dp.Productid IN ({string.Join(", ", parameterNames)}) " +
                            "AND CAST(GETDATE() AS DATE) BETWEEN d.startDate AND d.endDate " +
                            "ORDER BY d.id DESC";

                using var command = new SqlCommand(query, connection);
                for (int i = 0; i < productIds.Count; i++)
                {
                    command.Parameters.AddWithValue(parameterNames[i], productIds[i]);
                }

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var productId = reader.GetInt32("ProductId");
                    var discountType = reader.GetInt32("DiscountType");
                    var percentage = reader.IsDBNull("Percentage") ? 0 : reader.GetInt32("Percentage");

                    // TryAdd keeps the first (newest) discount per product
                    discounts.TryAdd(productId, DiscountFactory.CreateDiscountCalc(discountType, percentage, productId));
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("An error occurred while retrieving discounts from the database.", ex);
            }
            return discounts;
        }
    }
}
