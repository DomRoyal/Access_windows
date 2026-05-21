using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Reflection;

namespace SX.Data
{
    public class FieldValueTransformedInfo
    {
        /// <summary>
        /// 是否已经转换
        /// </summary>
        public bool IsTransformed { get; set; }
        /// <summary>
        /// 转换后的值
        /// </summary>
        public object NewValue { get; set; }
        public FieldValueTransformedInfo() { }
        public FieldValueTransformedInfo(bool isTransformed, object newValue)
        {
            this.IsTransformed = isTransformed;
            this.NewValue = newValue;
        }
    }


    public delegate FieldValueTransformedInfo FieldValueTransform(string fieldName, object fieldValue);

    public static class DataMapper
    {
        #region
        static DataMapper()
        {
            TypePropertyInfoDic = new Dictionary<string, PropertyInfo[]>();
            TypeFieldInfoDic = new Dictionary<string, FieldInfo[]>();
        }
        /// <summary>
        /// 将数据字段名称转换为实例属性名称时，如果是多级实体，则实体属性间的分隔字符
        /// </summary>
        private static char[] FieldNameSplitChars = new char[] { '.', '@' };
        private static Dictionary<string, PropertyInfo[]> TypePropertyInfoDic;
        private static Dictionary<string, FieldInfo[]> TypeFieldInfoDic;

        private static PropertyInfo GetPropertyInfo(Type type, string propertyName, bool ignoreCase)
        {
            string fullName = type.FullName;
            PropertyInfo[] pList = null;
            if (TypePropertyInfoDic.ContainsKey(fullName))
            {
                pList = TypePropertyInfoDic[fullName];
            }
            else
            {
                pList = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
                lock (TypePropertyInfoDic)
                {
                    if (!TypePropertyInfoDic.ContainsKey(fullName))
                    {
                        TypePropertyInfoDic.Add(fullName, pList);
                    }
                }
            }
            PropertyInfo pInfo = pList == null ? null : pList.FirstOrDefault(p => p.Name.Equals(propertyName, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal));
            return pInfo;
        }

        private static FieldInfo GetFieldInfo(Type type, string fieldName, bool ignoreCase)
        {
            string fullName = type.FullName;
            FieldInfo[] fList = null;
            if (TypeFieldInfoDic.ContainsKey(fullName))
            {
                fList = TypeFieldInfoDic[fullName];
            }
            else
            {
                fList = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
                lock (TypeFieldInfoDic)
                {
                    if (!TypeFieldInfoDic.ContainsKey(fullName))
                    {
                        TypeFieldInfoDic.Add(fullName, fList);
                    }
                }
            }
            FieldInfo fInfo = fList == null ? null : fList.FirstOrDefault(p => p.Name.Equals(fieldName, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal));
            return fInfo;
        }

        public static object ObjectChangeType(object value, Type targetType)
        {
            try
            {
                //取得显示转换方法来转换
                MethodInfo mInfo = null;
                try
                {
                    mInfo = targetType.GetMethod("op_Implicit"); // 某些值类型会报错，如decimal
                }
                catch { }
                if (mInfo != null)
                {
                    if (mInfo.ReturnType == targetType)
                    {
                        ParameterInfo[] pars = mInfo.GetParameters();
                        if (pars[0].ParameterType == value.GetType())
                        {
                            return mInfo.Invoke(null, new object[] { value });
                        }
                    }
                }
                //取得隐式转换方法来转换 
                try
                {
                    mInfo = targetType.GetMethod("op_Explicit"); // 某些值类型会报错，如decimal
                }
                catch { }
                if (mInfo != null)
                {
                    if (mInfo.ReturnType == targetType)
                    {
                        ParameterInfo[] pars = mInfo.GetParameters();
                        if (pars[0].ParameterType == value.GetType())
                        {
                            return mInfo.Invoke(null, new object[] { value });
                        }
                    }
                }
                // 如果是Nullable<T>可空类型，则先将值转换为真实类型
                if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    // 取得可空类型的真实类型
                    Type t = targetType.GetGenericArguments()[0];
                    // 将值转换为可空类型的真实类型
                    object newValue = ObjectChangeType(value, t);
                    //  将真实类型的值转换为对应的可空类型
                    return ObjectChangeType(newValue, targetType);
                }
                if (targetType.IsEnum)
                {
                    return Enum.Parse(targetType, value.ToString());
                }
                return Convert.ChangeType(value, targetType);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private static void SetPropertyOrFieldValue(object entity, string[] propertyOrFieldPath, object propertyValue, bool ignoreCase)
        {
            object tentity = entity;
            for (int i = 0; i < propertyOrFieldPath.Length; i++)
            {
                string pname = propertyOrFieldPath[i];
                PropertyInfo pInfo = GetPropertyInfo(tentity.GetType(), pname, ignoreCase);
                if (pInfo != null&&pInfo.CanWrite)
                {
                    if (i == propertyOrFieldPath.Length - 1)
                    {
                        pInfo.SetValue(tentity, ObjectChangeType(propertyValue, pInfo.PropertyType), null);
                    }
                    else if (!pInfo.PropertyType.IsInterface)
                    {
                        object t = pInfo.GetValue(tentity, null);
                        if (t == null)
                        {
                            ConstructorInfo con = pInfo.PropertyType.GetConstructor(System.Type.EmptyTypes);
                            if (con != null)
                            {
                                t = Activator.CreateInstance(pInfo.PropertyType);
                            }
                            else
                            {
                                break;
                            }
                        }
                        pInfo.SetValue(tentity, t, null);
                        tentity = t;
                    }
                }
                else
                {
                    FieldInfo fInfo = GetFieldInfo(tentity.GetType(), pname, ignoreCase);
                    if (fInfo != null)
                    {
                        if (i == propertyOrFieldPath.Length - 1)
                        {
                            fInfo.SetValue(tentity, ObjectChangeType(propertyValue, fInfo.FieldType));
                        }
                        else if (!fInfo.FieldType.IsInterface)
                        {
                            object t = fInfo.GetValue(tentity);
                            if (t == null)
                            {
                                ConstructorInfo con = fInfo.FieldType.GetConstructor(System.Type.EmptyTypes);
                                if (con != null)
                                {
                                    t = Activator.CreateInstance(fInfo.FieldType);
                                }
                                else
                                {
                                    break;
                                }
                            }
                            fInfo.SetValue(tentity, t);
                            tentity = t;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dr"></param>
        /// <param name="transform">Func&lt;字段名称,字段值,Tuple&lt;[字段是否转换:true表示字段已经手动转换为对应的属性值,false表示没有转换],转换后的属性值&gt;&gt;</param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public static T DataRowToEntity<T>(DataRow dr, FieldValueTransform transform, bool ignoreCase = true) where T : class,new()
        {
            T entity = null;
            if (dr != null)
            {
                entity = new T();
                foreach (DataColumn column in dr.Table.Columns)
                {
                    string fieldName = column.ColumnName;
                    object fieldValue = dr[fieldName];
                    if (transform != null)
                    {
                        FieldValueTransformedInfo obj = transform(fieldName, fieldValue);
                        if (obj.IsTransformed)
                        {
                            PropertyInfo pInfo = GetPropertyInfo(typeof(T), fieldName, ignoreCase);
                            if (pInfo != null)
                            {
                                pInfo.SetValue(entity, obj.NewValue, null);
                            }
                            else
                            {
                                FieldInfo fInfo = GetFieldInfo(typeof(T), fieldName, ignoreCase);
                                if (fInfo != null)
                                {
                                    fInfo.SetValue(entity, obj.NewValue);
                                }
                            }
                            continue;
                        }
                    }

                    if (fieldValue == null || fieldValue == DBNull.Value)
                    {
                        continue;
                    }
                    string[] propertyPath = fieldName.Split(FieldNameSplitChars, StringSplitOptions.RemoveEmptyEntries);

                    SetPropertyOrFieldValue(entity, propertyPath, fieldValue, ignoreCase);

                }
            }
            return entity;
        }

        public static T DataRowToEntity<T>(DataRow dr, bool ignoreCase = true) where T : class,new()
        {
            return DataRowToEntity<T>(dr, null, ignoreCase);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataReader"></param>
        /// <param name="transform">Func&lt;字段名称,字段值,Tuple&lt;[字段是否转换:true表示字段已经手动转换为对应的属性值,false表示没有转换],转换后的属性值&gt;&gt;</param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public static T DataReaderToEntity<T>(IDataReader dataReader, FieldValueTransform transform, bool ignoreCase = true) where T : class,new()
        {
            T entity = null;
            if (dataReader.Read())
            {
                entity = new T();
                for (int i = 0; i < dataReader.FieldCount; i++)
                {
                    string fieldName = dataReader.GetName(i);
                    object fieldValue = dataReader.GetValue(i);

                    if (transform != null)
                    {
                        FieldValueTransformedInfo obj = transform(fieldName, fieldValue);
                        if (obj.IsTransformed)
                        {
                            PropertyInfo pInfo = GetPropertyInfo(typeof(T), fieldName, ignoreCase);
                            if (pInfo != null)
                            {
                                pInfo.SetValue(entity, obj.NewValue, null);
                            }
                            else
                            {
                                FieldInfo fInfo = GetFieldInfo(typeof(T), fieldName, ignoreCase);
                                if (fInfo != null)
                                {
                                    fInfo.SetValue(entity, obj.NewValue);
                                }
                            }
                            continue;
                        }
                    }

                    if (fieldValue == null || fieldValue == DBNull.Value)
                    {
                        continue;
                    }
                    string[] propertyPath = fieldName.Split(FieldNameSplitChars, StringSplitOptions.RemoveEmptyEntries);
                    SetPropertyOrFieldValue(entity, propertyPath, fieldValue, ignoreCase);
                }
            }
            return entity;
        }

        public static T DataReaderToEntity<T>(IDataReader dataReader, bool ignoreCase = true) where T : class,new()
        {
            return DataReaderToEntity<T>(dataReader, null, ignoreCase);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataReader"></param>
        /// <param name="cellValueToValueFunc">Func&lt;字段名称,字段值,Tuple&lt;[字段是否转换:true表示字段已经手动转换为对应的属性值,false表示没有转换],转换后的属性值&gt;&gt;</param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public static List<T> DataReaderToList<T>(IDataReader dataReader, FieldValueTransform cellValueToValueFunc, bool ignoreCase = true, int readCount = 0) where T : class,new()
        {
            List<T> list = new List<T>();
            T entity = null;
            int i = 0;
            do
            {
                entity = DataReaderToEntity<T>(dataReader, cellValueToValueFunc, ignoreCase);
                if (entity != null)
                {
                    list.Add(entity);
                }
                i++;
            }
            while (entity != null && (readCount == 0 || i < readCount));
            return list;
        }

        public static List<T> DataReaderToList<T>(IDataReader dataReader, bool ignoreCase = true, int readCount = 0) where T : class,new()
        {
            return DataReaderToList<T>(dataReader, null, ignoreCase, readCount);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <param name="cellValueToValueFunc">Func&lt;字段名称,字段值,Tuple&lt;[字段是否转换:true表示字段已经手动转换为对应的属性值,false表示没有转换],转换后的属性值&gt;&gt;</param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public static List<T> DataTableToList<T>(DataTable dt, FieldValueTransform cellValueToValueFunc, bool ignoreCase = true) where T : class,new()
        {
            List<T> list = new List<T>();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    T entity = DataRowToEntity<T>(dr, cellValueToValueFunc, ignoreCase);
                    if (entity != null)
                    {
                        list.Add(entity);
                    }
                }
            }
            return list;
        }
        public static List<T> DataTableToList<T>(DataTable dt, bool ignoreCase = true) where T : class,new()
        {
            return DataTableToList<T>(dt, null, ignoreCase);
        }
        #endregion
    }
}
