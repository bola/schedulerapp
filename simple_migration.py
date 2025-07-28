#!/usr/bin/env python3
import sqlite3
import subprocess
import json

# Connect to SQLite database
sqlite_path = '/mnt/c/sandbox/schedulerapp/src/04-API/WellnessSpa.API.Controllers/wellnessspa.db'
conn = sqlite3.connect(sqlite_path)
cursor = conn.cursor()

# Get tables with data
cursor.execute("SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'")
tables = [row[0] for row in cursor.fetchall()]

print("=== SQLite Tables with Data ===")
tables_with_data = []
for table in tables:
    cursor.execute(f"SELECT COUNT(*) FROM [{table}]")
    count = cursor.fetchone()[0]
    print(f"{table}: {count} rows")
    if count > 0:
        tables_with_data.append((table, count))

print("\n=== Exporting Data ===")
sql_statements = []
sql_statements.append("USE Schedulerapp;")
sql_statements.append("")
sql_statements.append("-- Disable foreign key constraints temporarily")
sql_statements.append("EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';")
sql_statements.append("")

# Sort tables to ensure Tenants comes first (parent table)
sorted_tables = []
for table_name, row_count in tables_with_data:
    if table_name == 'Tenants':
        sorted_tables.insert(0, (table_name, row_count))
    else:
        sorted_tables.append((table_name, row_count))

for table_name, row_count in sorted_tables:
    print(f"Exporting {table_name} ({row_count} rows)...")
    
    # Get column info
    cursor.execute(f"PRAGMA table_info([{table_name}])")
    columns = [col[1] for col in cursor.fetchall()]
    
    # Clear existing data
    sql_statements.append(f"DELETE FROM [{table_name}];")
    
    # Check if table has identity column
    has_identity = any(col in ['TenantId', 'UserId', 'ClientId'] for col in columns)
    if has_identity:
        sql_statements.append(f"SET IDENTITY_INSERT [{table_name}] ON;")
    
    # Get all data
    cursor.execute(f"SELECT * FROM [{table_name}]")
    rows = cursor.fetchall()
    
    for row in rows:
        values = []
        for i, value in enumerate(row):
            if value is None:
                values.append("NULL")
            elif isinstance(value, str):
                # Escape single quotes
                escaped_value = value.replace("'", "''")
                values.append(f"'{escaped_value}'")
            elif isinstance(value, (int, float)):
                values.append(str(value))
            else:
                values.append(f"'{str(value)}'")
        
        column_list = ", ".join(f"[{col}]" for col in columns)
        values_list = ", ".join(values)
        sql_statements.append(f"INSERT INTO [{table_name}] ({column_list}) VALUES ({values_list});")
    
    if has_identity:
        sql_statements.append(f"SET IDENTITY_INSERT [{table_name}] OFF;")
    
    sql_statements.append("")

# Re-enable foreign key constraints
sql_statements.append("-- Re-enable foreign key constraints")
sql_statements.append("EXEC sp_MSforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL';")
sql_statements.append("")

# Write SQL file
with open('/mnt/c/sandbox/schedulerapp/migrate_data.sql', 'w') as f:
    f.write('\n'.join(sql_statements))

print(f"\nGenerated migrate_data.sql with {len(sql_statements)} statements")
print("Tables will be migrated in order: Tenants first, then others")

conn.close()