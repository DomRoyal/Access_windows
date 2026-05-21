using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Xml;
using System.Reflection;
using System.Collections;

namespace SX.Data
{
    public class SqlHelper
    {
        /// <summary>
        /// Sql Server中datetime类型的最小时间：1753-01-01 00:00
        /// </summary>
        private static DateTime DateTimeMinValue = new DateTime(1753, 1, 1);

        private static bool InDateTime(DateTime date)
        {
            return date > DateTimeMinValue && date < DateTime.MaxValue;
        }

        public static string FormatConditionValue(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim().Replace("'", "''");
            }
            return value;
        }

        public static object FormatConditionValue(object conditionValue, DbType dbType)
        {
            object value = DBNull.Value;
            if (conditionValue != null)
            {
                value = conditionValue;
                switch (dbType)
                {
                    case DbType.AnsiString:
                    case DbType.AnsiStringFixedLength:
                    case DbType.String:
                    case DbType.StringFixedLength:
                        value = FormatConditionValue(conditionValue.ToString());
                        if (string.IsNullOrWhiteSpace(value.ToString()))
                        {
                            value = DBNull.Value;
                        }
                        break;
                    case DbType.Date:
                    case DbType.DateTime:
                    case DbType.DateTime2:
                    case DbType.DateTimeOffset:
                        DateTime? tdtime = null;
                        if (conditionValue is DateTime)
                        {
                            tdtime = (DateTime)conditionValue;
                        }
                        else if (conditionValue is DateTime?)
                        {
                            tdtime = (DateTime?)conditionValue;
                        }
                        else
                        {
                            string tv = conditionValue.ToString();
                            if (!string.IsNullOrWhiteSpace(tv))
                            {
                                DateTime dtime;
                                if (DateTime.TryParse(tv, out dtime))
                                {
                                    tdtime = dtime;
                                }
                            }
                        }
                        if (tdtime == null)
                        {
                            value = DBNull.Value;
                        }
                        else if (InDateTime(tdtime.Value))
                        {
                            value = tdtime.Value;
                        }
                        else
                        {
                            value = DBNull.Value;
                        }
                        break;
                }
            }
            return value;
        }

        public static DbType TypeToDbType(Type objType)
        {
            Type type = objType;
            if (objType.IsGenericType && objType.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                type = objType.GetGenericArguments()[0];
            }
            if (type.IsEnum)
            {
                type = type.GetEnumUnderlyingType();
            }

            if (type == typeof(string))
            {
                return DbType.AnsiString;
            }

            if (type == typeof(bool))
            {
                return DbType.Boolean;
            }

            if (type == typeof(sbyte))
            {
                return DbType.SByte;
            }
            if (type == typeof(byte))
            {
                return DbType.Byte;
            }

            if (type == typeof(short))
            {
                return DbType.Int16;
            }
            if (type == typeof(ushort))
            {
                return DbType.UInt16;
            }

            if (type == typeof(int))
            {
                return DbType.Int32;
            }
            if (type == typeof(uint))
            {
                return DbType.UInt32;
            }

            if (type == typeof(long))
            {
                return DbType.Int64;
            }
            if (type == typeof(ulong))
            {
                return DbType.UInt64;
            }

            if (type == typeof(float))
            {
                return DbType.Single;
            }
            if (type == typeof(double))
            {
                return DbType.Double;
            }

            if (type == typeof(byte[]))
            {
                return DbType.Binary;
            }
            if (type == typeof(DateTime))
            {
                return DbType.DateTime2;
            }
            if (type == typeof(decimal))
            {
                return DbType.Decimal;
            }
            if (type == typeof(Guid))
            {
                return DbType.Guid;
            }
            return DbType.Object;
        }
    }
}
