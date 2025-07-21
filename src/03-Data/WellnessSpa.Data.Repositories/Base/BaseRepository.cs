using Dapper;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Reflection;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Data.Repositories.Base
{
    public abstract class BaseRepository<T> where T : BaseEntity
    {
        protected readonly string _connectionString;
        protected readonly string _tableName;

        protected BaseRepository(string connectionString, string tableName)
        {
            _connectionString = connectionString;
            _tableName = tableName;
        }

        protected async Task<IDbConnection> GetConnectionAsync()
        {
            var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            return connection;
        }

        public virtual async Task<T> CreateAsync(T entity)
        {
            using var connection = await GetConnectionAsync();
            
            var properties = GetProperties();
            var columns = string.Join(", ", properties.Where(p => p != GetIdPropertyName()).Select(p => $"[{p}]"));
            var values = string.Join(", ", properties.Where(p => p != GetIdPropertyName()).Select(p => $"@{p}"));
            
            // SQLite doesn't support OUTPUT INSERTED, so we need to do INSERT then SELECT
            var insertSql = $@"
                INSERT INTO [{_tableName}] ({columns}) 
                VALUES ({values})";
            
            var selectSql = $@"
                SELECT * FROM [{_tableName}] 
                WHERE [{GetIdPropertyName()}] = last_insert_rowid()";

            // Create a parameter object with proper type conversion for enums
            var parameters = CreateParameterObject(entity);
            
            // Execute the INSERT
            await connection.ExecuteAsync(insertSql, parameters);
            
            // Then SELECT the inserted record
            var result = await connection.QuerySingleAsync<T>(selectSql);
            return result;
        }

        public virtual async Task<T?> GetByIdAsync(int id, int tenantId)
        {
            using var connection = await GetConnectionAsync();
            
            var sql = $@"
                SELECT * FROM [{_tableName}] 
                WHERE [{GetIdPropertyName()}] = @Id AND [TenantId] = @TenantId AND [Status] > 0";

            return await connection.QuerySingleOrDefaultAsync<T>(sql, new { Id = id, TenantId = tenantId });
        }

        public virtual async Task<bool> UpdateAsync(T entity)
        {
            using var connection = await GetConnectionAsync();
            
            var properties = GetProperties().Where(p => p != GetIdPropertyName() && p != "TenantId");
            var setClause = string.Join(", ", properties.Select(p => $"[{p}] = @{p}"));
            
            var sql = $@"
                UPDATE [{_tableName}] 
                SET {setClause}
                WHERE [{GetIdPropertyName()}] = @{GetIdPropertyName()} AND [TenantId] = @TenantId";

            // Create a parameter object with proper type conversion for enums
            var parameters = CreateParameterObject(entity, includeId: true);
            var rowsAffected = await connection.ExecuteAsync(sql, parameters);
            return rowsAffected > 0;
        }

        public virtual async Task<bool> DeleteAsync(int id, int tenantId, string modifiedBy)
        {
            using var connection = await GetConnectionAsync();
            
            var sql = $@"
                UPDATE [{_tableName}] 
                SET [Status] = 0, [ModifiedOn] = @ModifiedOn, [ModifiedBy] = @ModifiedBy
                WHERE [{GetIdPropertyName()}] = @Id AND [TenantId] = @TenantId";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                Id = id, 
                TenantId = tenantId, 
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy 
            });
            return rowsAffected > 0;
        }

        public virtual async Task<IEnumerable<T>> GetPagedAsync(int tenantId, int page, int size)
        {
            using var connection = await GetConnectionAsync();
            
            var offset = (page - 1) * size;
            var sql = $@"
                SELECT * FROM [{_tableName}] 
                WHERE [TenantId] = @TenantId AND [Status] > 0
                ORDER BY [{GetIdPropertyName()}]
                OFFSET @Offset ROWS
                FETCH NEXT @Size ROWS ONLY";

            return await connection.QueryAsync<T>(sql, new { TenantId = tenantId, Offset = offset, Size = size });
        }

        public virtual async Task<bool> SoftDeleteAsync(int id, int tenantId, string modifiedBy)
        {
            using var connection = await GetConnectionAsync();
            
            var sql = $@"
                UPDATE [{_tableName}] 
                SET [Status] = 0, [ModifiedOn] = @ModifiedOn, [ModifiedBy] = @ModifiedBy
                WHERE [{GetIdPropertyName()}] = @Id AND [TenantId] = @TenantId";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                Id = id, 
                TenantId = tenantId, 
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy 
            });
            return rowsAffected > 0;
        }

        public virtual async Task<IEnumerable<T>> FindAsync(Func<T, bool> predicate, int tenantId)
        {
            using var connection = await GetConnectionAsync();
            
            var sql = $@"
                SELECT * FROM [{_tableName}] 
                WHERE [TenantId] = @TenantId AND [Status] > 0";

            var allEntities = await connection.QueryAsync<T>(sql, new { TenantId = tenantId });
            return allEntities.Where(predicate);
        }

        public virtual async Task<bool> ExistsAsync(int id, int tenantId)
        {
            using var connection = await GetConnectionAsync();
            
            var sql = $@"
                SELECT COUNT(1) FROM [{_tableName}] 
                WHERE [{GetIdPropertyName()}] = @Id AND [TenantId] = @TenantId AND [Status] > 0";

            var count = await connection.QuerySingleAsync<int>(sql, new { Id = id, TenantId = tenantId });
            return count > 0;
        }

        public virtual async Task<int> CountAsync(int tenantId)
        {
            using var connection = await GetConnectionAsync();
            
            var sql = $@"
                SELECT COUNT(*) FROM [{_tableName}] 
                WHERE [TenantId] = @TenantId AND [Status] > 0";

            return await connection.QuerySingleAsync<int>(sql, new { TenantId = tenantId });
        }

        protected virtual string[] GetProperties()
        {
            return typeof(T).GetProperties()
                .Where(p => IsSimpleType(p.PropertyType))
                .Where(p => p.Name != "Tenant" && p.Name != "Profile" && p.Name != "User") // Exclude navigation properties
                .Select(p => p.Name)
                .ToArray();
        }

        private static bool IsSimpleType(Type type)
        {
            return type.IsPrimitive
                || type.IsEnum
                || type == typeof(string)
                || type == typeof(decimal)
                || type == typeof(DateTime)
                || type == typeof(DateTimeOffset)
                || type == typeof(TimeSpan)
                || type == typeof(Guid)
                || IsNullableSimpleType(type);
        }

        private static bool IsNullableSimpleType(Type type)
        {
            return type.IsGenericType
                && type.GetGenericTypeDefinition() == typeof(Nullable<>)
                && IsSimpleType(type.GetGenericArguments()[0]);
        }

        protected abstract string GetIdPropertyName();

        private object CreateParameterObject(T entity, bool includeId = false)
        {
            var properties = includeId ? GetProperties() : GetProperties().Where(p => p != GetIdPropertyName());
            var parameterObject = new Dictionary<string, object?>();

            foreach (var propertyName in properties)
            {
                var propertyInfo = typeof(T).GetProperty(propertyName);
                if (propertyInfo != null)
                {
                    var value = propertyInfo.GetValue(entity);
                    
                    // Convert enum values to their integer representation
                    if (value != null && propertyInfo.PropertyType.IsEnum)
                    {
                        parameterObject[propertyName] = Convert.ToInt32(value);
                    }
                    else
                    {
                        parameterObject[propertyName] = value;
                    }
                }
            }

            return parameterObject;
        }
    }
}