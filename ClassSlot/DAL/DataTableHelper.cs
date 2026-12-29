using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;

namespace ClassSlot.DAL
{
    public static class DataTableHelper
    {
        public static DataTable ToDataTable<T>(IEnumerable<T> items)
        {
            if (items == null) throw new ArgumentNullException("items");

            PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var table = new DataTable();
            foreach (PropertyInfo property in properties)
            {
                Type columnType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                table.Columns.Add(property.Name, columnType);
            }

            foreach (T item in items)
            {
                DataRow row = table.NewRow();
                foreach (PropertyInfo property in properties)
                {
                    object value = property.GetValue(item, null);
                    row[property.Name] = value ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }

        public static DataRow ToDataRow<T>(T item)
        {
            return item == null ? null : ToDataTable(new[] { item }).Rows[0];
        }
    }
}
