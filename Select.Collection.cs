using EcoSQL.Request;
using System.Data.Common;
using System.Threading.Tasks;

namespace EcoSQL.Connect.Item
{
    /// <summary>Provides more static and extension methods for querying items collections from a database.</summary>
    public static class SelectItemCollection
    {
        /// <summary>Selects a collection of items from the database.</summary>
        /// <typeparam name="TItem">Type of items in the collection.</typeparam>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="queryInfo">Query information which includes connection details.</param>
        /// <param name="resultCollectionInfoUnit">Query execution information unit.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the collection was obtained successfully.</returns>
        public static bool SelectCollection<TItem>(
            this DbProviderFactory dbProviderFactory,
            DbQueryInfo queryInfo,
            ResultCollectionUnit<TItem> resultCollectionInfoUnit,
            string? queryAdditionalInfo = null)
        {
            if (!queryInfo.IsValid(resultCollectionInfoUnit))
                return false;

            return dbProviderFactory.SelectCollection(
                queryInfo.ConnectionInfo!.ConnectionString,
                queryInfo,
                resultCollectionInfoUnit,
                queryAdditionalInfo);
        }

        /// <summary>Asynchronously selects a collection of items from the database.</summary>
        /// <typeparam name="TItem">Type of items in the collection.</typeparam>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="queryInfo">Query information which includes connection details.</param>
        /// <param name="resultCollectionInfoUnit">Query execution information unit.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the collection was obtained successfully.</returns>
        public static async Task<bool> SelectCollectionAsync<TItem>(
            this DbProviderFactory dbProviderFactory,
            DbQueryInfo queryInfo,
            ResultCollectionUnit<TItem> resultCollectionInfoUnit,
            string? queryAdditionalInfo = null)
        {
            if (!queryInfo.IsValid(resultCollectionInfoUnit))
                return false;

            return await dbProviderFactory.SelectCollectionAsync(
                queryInfo.ConnectionInfo!.ConnectionString,
                queryInfo,
                resultCollectionInfoUnit,
                queryAdditionalInfo);
        }
    }
}