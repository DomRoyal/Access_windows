using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Xml;
using System.Xml.Serialization;
using System.IO;
using System.Collections;
using System.Reflection;

namespace SX.Data
{
    [Serializable]
    [XmlRoot(ElementName = "DbCommand")]
    public class DbCommandInfo
    {

        [XmlAttribute]
        public string Name
        {
            get;
            set;
        }
        [XmlAttribute]
        public string ConnectionName
        {
            get;
            set;
        }

        [XmlElement]
        public string CommandText
        {
            get;
            set;
        }


        [XmlAttribute]
        public CommandType CommandType
        {
            get;
            set;
        }

        private DbParameterInfoList parameters;
        [XmlArray(ElementName = "Parameters")]
        [XmlArrayItem(ElementName = "Parameter")]
        public DbParameterInfoList Parameters
        {
            get
            {
                parameters = parameters ?? new DbParameterInfoList();
                return parameters;
            }
        }
        public void AddOrSetParameter(string parameterName, object value)
        {
            DbParameterInfo par = Parameters[parameterName];
            if (par == null)
            {
                par = new DbParameterInfo
                {
                    Name = parameterName,
                    Value = value
                };
                Parameters.Add(par);
            }
            else
            {
                par.Value = value;
            }
        }

        public void SetParameterValue<T>(T entity)
        {
            SetParameterValue(entity, true, null);
        }

        /// <summary>
        /// 给参数自动赋值
        /// </summary>
        /// <typeparam name="T">给参数自动赋值的实例类型，参数名与实例的属性通过名称对应.如果是多级实例属性对应格式如：“entity.P1.P2”属性给参数为"@P1_P2"（与属性对应的参数用"_"隔开）的参数赋值。
        /// 如果实例属性中有"_",则可设置DbParameterInfo.Property属性（配置了则使用，没有配置则使用参数名）代替参数名称对应,但DbParameterInfo.Property设置的值则以"."隔开，如“entity.P1.P_3”则对应的DbParameterInfo.Property为"P1.P_3"</typeparam>
        /// <param name="entity">给参数自动赋值的实例</param>
        /// <param name="ignoreCase">参数名与实例的属性通过名称对应时，是否忽略大小写</param>
        /// <param name="setParameteValueFunc">设置参数值的方法，返回值表示是否已经为参数手动赋值，为true表示是</param>
        public void SetParameterValue<T>(T entity, bool ignoreCase, Func<DbParameterInfo, T, bool> setParameteValueFunc)
        {
            Parameters.SetValue(entity, ignoreCase, setParameteValueFunc);
        }

        /// <summary>
        /// 给参数自动赋值
        /// </summary>
        /// <typeparam name="T">给参数自动赋值的实例类型，参数名与实例的属性通过名称对应.如果是多级实例属性对应格式如：“entity.P1.P2”属性给参数为"@P1_P2"（与属性对应的参数用"_"隔开）的参数赋值。
        /// 如果实例属性中有"_",则可设置DbParameterInfo.Property属性（配置了则使用，没有配置则使用参数名）代替参数名称对应,但DbParameterInfo.Property设置的值则以"."隔开，如“entity.P1.P_3”则对应的DbParameterInfo.Property为"P1.P_3"</typeparam>
        /// <param name="entity">给参数自动赋值的实例</param>
        /// <param name="ignoreCase">参数名与实例的属性通过名称对应时，是否忽略大小写</param>
        /// <param name="setParameteValueFunc">设置参数值的方法，返回值表示是否已经为参数手动赋值，为true表示是</param>
        public void SetParameterValue<T>(T entity, Func<DbParameterInfo, T, bool> setParameteValueFunc)
        {
            SetParameterValue(entity, true, setParameteValueFunc);
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Parameter")]
    public class DbParameterInfo
    {
        [XmlAttribute]
        public string Name
        {
            get;
            set;
        }
        [XmlAttribute]
        public DbType DbType
        {
            get;
            set;
        }

        [XmlAttribute]
        public ParameterDirection Direction
        {
            get;
            set;
        }
        [XmlIgnore]
        public object Value
        {
            get;
            set;
        }

        [XmlAttribute]
        public int Size
        {
            get;
            set;
        }

        [XmlAttribute]
        public string Property
        {
            get;
            set;
        }
        public DbParameterInfo()
        {
            DbType = System.Data.DbType.AnsiString;
            Direction = ParameterDirection.Input;
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "DbCommands")]
    public class DbCommandInfoList : List<DbCommandInfo>
    {
        public DbCommandInfo this[string name]
        {
            get
            {

                if (string.IsNullOrWhiteSpace(name))
                {
                    return null;
                }
                string tname = name.Trim().ToLower();
                List<DbCommandInfo> tlist = this.FindAll(info =>
                {
                    string infoName = info.Name == null ? String.Empty : info.Name.Trim().ToLower();
                    return infoName == tname;
                });
                if (tlist.Count == 1)
                {
                    return tlist[0];
                }
                else if (tlist.Count > 1)
                {
                    throw new Exception(String.Format("有{0}个名为“{1}”的SQL命令配置。注：SQL命令名称不区分大小写，SQL命令名称必须唯一。", tlist.Count, name));
                }
                else
                {
                    return null;
                }
            }
        }
    }

    [Serializable]
    public class DbParameterInfoList : List<DbParameterInfo>
    {
        public DbParameterInfo this[string name]
        {
            get
            {
                name = name == null ? String.Empty : name.Trim().ToLower();
                return this.Find(info =>
                {
                    string infoName = info.Name == null ? String.Empty : info.Name.Trim().ToLower();
                    return infoName == name;
                });
            }
        }

        /// <summary>
        /// 给参数自动赋值
        /// </summary>
        /// <typeparam name="T">给参数自动赋值的实例类型，参数名与实例的属性通过名称对应.如果是多级实例属性对应格式如：“entity.P1.P2”属性给参数为"@P1_P2"（与属性对应的参数用"_"隔开）的参数赋值。
        /// 如果实例属性中有"_",则可设置DbParameterInfo.Property属性（配置了则使用，没有配置则使用参数名）代替参数名称对应,但DbParameterInfo.Property设置的值则以"."隔开，如“entity.P1.P_3”则对应的DbParameterInfo.Property为"P1.P_3"</typeparam>
        /// <param name="entity">给参数自动赋值的实例</param>
        /// <param name="ignoreCase">参数名与实例的属性通过名称对应时，是否忽略大小写</param>
        /// <param name="setParameteValueFunc">设置参数值的方法，返回值表示是否已经为参数手动赋值，为true表示是</param>
        public void SetValue<T>(T entity, bool ignoreCase, Func<DbParameterInfo, T, bool> setParameteValueFunc)
        {
            Type type = entity.GetType();
            foreach (DbParameterInfo par in this)
            {
                if (setParameteValueFunc != null)
                {
                    if (setParameteValueFunc(par, entity))
                    {
                        continue;
                    }
                }
                string[] propertyNames = null;
                if (string.IsNullOrWhiteSpace(par.Property))
                {
                    propertyNames = par.Name.TrimStart(new char[] { '@' }).Split('_');
                }
                else
                {
                    propertyNames = par.Property.Trim().Split('.');
                }

                BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | (ignoreCase ? BindingFlags.IgnoreCase : BindingFlags.Default);
                if (propertyNames.Length > 0)
                {
                    int i = 0;
                    Type currentType = type;
                    object currentValue = entity;
                    do
                    {
                        string propertyName = propertyNames[i];
                        bool isField = false;
                        PropertyInfo pInfo = currentType.GetProperty(propertyName, flags);
                        FieldInfo fInfo = null;
                        if (pInfo == null)
                        {
                            fInfo = type.GetField(propertyName, flags);
                            if (fInfo == null)
                            {
                                break;
                            }
                            isField = true;
                        }
                        if (i == propertyNames.Length - 1)
                        {
                            if (isField)
                            {
                                par.Value = fInfo.GetValue(currentValue);
                            }
                            else if (pInfo.CanRead)
                            {
                                par.Value = pInfo.GetValue(currentValue, null);
                            }
                        }
                        else
                        {
                            if (isField)
                            {
                                currentType = fInfo.FieldType;
                                currentValue = fInfo.GetValue(currentValue);
                            }
                            else if (pInfo.CanRead)
                            {
                                currentType = pInfo.PropertyType;
                                currentValue = pInfo.GetValue(currentValue, null);
                            }
                        }
                        if (currentValue == null && currentType.IsValueType)
                        {
                            break;
                        }
                    }
                    while (++i < propertyNames.Length);
                }
            }
        }

        /// <summary>
        /// 给参数自动赋值
        /// </summary>
        /// <typeparam name="T">给参数自动赋值的实例类型，参数名与实例的属性通过名称对应.是否忽略大小写</typeparam>
        /// <param name="entity">给参数自动赋值的实例</param>
        /// <param name="setParameteValueFunc">设置参数值的方法，返回值表示是否已经为参数手动赋值，为true表示是</param>
        public void SetValue<T>(T entity, Func<DbParameterInfo, T, bool> setParameteValueFunc)
        {
            SetValue(entity, true, setParameteValueFunc);
        }

        /// <summary>
        /// 给参数自动赋值
        /// </summary>
        /// <typeparam name="T">给参数自动赋值的实例类型，参数名与实例的属性通过名称对应.</typeparam>
        /// <param name="entity">给参数自动赋值的实例</param>
        /// <param name="ignoreCase">参数名与实例的属性通过名称对应时，是否忽略大小写</param>
        public void SetValue<T>(T entity, bool ignoreCase)
        {
            SetValue(entity, ignoreCase, null);
        }

        /// <summary>
        /// 给参数自动赋值
        /// </summary>
        /// <typeparam name="T">给参数自动赋值的实例类型，参数名与实例的属性通过名称对应,忽略大小写.</typeparam>
        /// <param name="entity">给参数自动赋值的实例</param>
        public void SetValue<T>(T entity)
        {
            SetValue(entity, true, null);
        }
    }

}
