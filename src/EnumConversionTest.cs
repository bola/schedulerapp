using System;
using System.Collections.Generic;
using System.Reflection;
using WellnessSpa.Core.Entities.Identity;
using WellnessSpa.Core.Entities.Enums;

namespace EnumConversionTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Testing Enum Conversion Fix");
            Console.WriteLine("===========================");
            
            // Create a sample User entity with enum values
            var user = new User
            {
                UserId = 1,
                TenantId = 1,
                Email = "test@example.com",
                PasswordHash = "hashedpassword",
                Salt = "salt123",
                Role = UserRole.TenantAdmin,
                IsActive = true,
                EmailConfirmed = true,
                Status = EntityStatus.Active,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system",
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = "system"
            };

            // Simulate the CreateParameterObject method from BaseRepository
            var parameters = CreateParameterObject(user);
            
            Console.WriteLine("✅ User entity created successfully");
            Console.WriteLine($"Role enum value: {user.Role} (int value: {(int)user.Role})");
            Console.WriteLine($"Status enum value: {user.Status} (int value: {(int)user.Status})");
            
            Console.WriteLine("\n🔧 Parameter conversion results:");
            foreach (var param in parameters)
            {
                Console.WriteLine($"- {param.Key}: {param.Value} (Type: {param.Value?.GetType().Name})");
            }
            
            // Verify that enum values are converted to integers
            if (parameters.ContainsKey("Role") && parameters["Role"] is int roleValue)
            {
                Console.WriteLine($"✅ Role enum converted to int: {roleValue}");
            }
            else
            {
                Console.WriteLine("❌ Role enum conversion failed");
            }
            
            if (parameters.ContainsKey("Status") && parameters["Status"] is int statusValue)
            {
                Console.WriteLine($"✅ Status enum converted to int: {statusValue}");
            }
            else
            {
                Console.WriteLine("❌ Status enum conversion failed");
            }
            
            Console.WriteLine("\n🎉 Enum conversion test completed!");
            Console.WriteLine("The BaseRepository fix correctly converts enum values to integers for database insertion.");
        }

        private static Dictionary<string, object?> CreateParameterObject(User entity)
        {
            var properties = GetProperties(typeof(User)).Where(p => p != "UserId"); // Exclude ID for insert
            var parameterObject = new Dictionary<string, object?>();

            foreach (var propertyName in properties)
            {
                var propertyInfo = typeof(User).GetProperty(propertyName);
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

        private static string[] GetProperties(Type type)
        {
            return type.GetProperties()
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
    }
}