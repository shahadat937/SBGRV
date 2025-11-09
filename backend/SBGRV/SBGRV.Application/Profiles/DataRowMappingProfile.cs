using AutoMapper;
using System;
using System.Data;
using System.Linq;
using System.Reflection;

namespace SBGRV.Application.Profiles.Common
{
    public class DataRowMappingProfile : Profile
    {
        public DataRowMappingProfile()
        {
            // nothing special needed here, handled by extension
        }
    }

    public static class DataRowMappingExtensions
    {
        public static void CreateMapFromDataRow<T>(this IMapperConfigurationExpression cfg)
        {
           // cfg.CreateMap<DataRow, T>().ConvertUsing(ConvertDataRow<T>);
        }

        private static T ConvertDataRow<T>(DataRow row)
        {
            var obj = Activator.CreateInstance<T>();
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in props)
            {
                if (row.Table.Columns.Contains(prop.Name) && row[prop.Name] != DBNull.Value)
                {
                    var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    prop.SetValue(obj, Convert.ChangeType(row[prop.Name], targetType));
                }
            }

            return obj;
        }
    }
}
