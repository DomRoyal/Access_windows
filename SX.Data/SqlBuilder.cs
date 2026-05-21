using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Linq;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Xml;
using System.Reflection;
using System.Collections;

namespace SX.Data
{
    public enum UniteType
    {
        AND,
        OR
    }

    public enum SqlOperator
    {
        More,
        MoreEqual,
        Less,
        LessEqual,
        Equal,
        NotEqual,
        Like,
        LeftLike,
        RightLike,
        Is,
        IsNot,
        In,
        NotIn,
    }

    public enum OrderType
    {
        ASC,
        DESC
    }

    public class SqlCondition
    {
        public UniteType Unite { get; set; }
        public SqlOperator Operator { get; set; }
        /// <summary>
        /// 字段名称
        /// </summary>
        public string Name { get; set; }
        public object Value { get; set; }
        public DbType FieldType { get; set; }
        /// <summary>
        /// 条件值是否是子查询字符串
        /// </summary>
        public bool ValueIsSubSelect { get; set; }
        /// <summary>
        /// 格式如：" AND Tb.col1 = 1"," OR Tb.col2 = 'str'"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return ToString(true);
        }

        private object FormatConditionValue(object conditionValue, DbType dbType)
        {
            return SqlHelper.FormatConditionValue(conditionValue, dbType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isAppendUnite">是否加上连接关键字: AND, OR</param>
        /// <returns></returns>
        public string ToString(bool isAppendUnite)
        {
            string oper = "=";
            object value = FormatConditionValue(Value, FieldType);
            DbType fType = FieldType;
            switch (Operator)
            {
                case SqlOperator.Less:
                    oper = "<";
                    break;
                case SqlOperator.LessEqual:
                    oper = "<=";
                    break;
                case SqlOperator.RightLike:
                case SqlOperator.LeftLike:
                case SqlOperator.Like:
                    oper = "LIKE";
                    fType = DbType.String;
                    if (value == DBNull.Value)
                    {
                        return string.Empty;
                    }
                    string v = value.ToString();
                    if (string.IsNullOrWhiteSpace(v)) return string.Empty;
                    if (Operator != SqlOperator.RightLike)
                    {
                        if (!v.StartsWith("%"))
                        {
                            v = "%" + v;
                        }
                    }
                    if (Operator != SqlOperator.LeftLike)
                    {
                        if (!v.EndsWith("%"))
                        {
                            v = v + "%";
                        }
                    }
                    value = v;
                    break;
                case SqlOperator.More:
                    oper = ">";
                    break;
                case SqlOperator.MoreEqual:
                    oper = ">=";
                    break;
                case SqlOperator.Is:
                    oper = "IS";
                    break;
                case SqlOperator.IsNot:
                    oper = "IS NOT";
                    break;
                case SqlOperator.In:
                    oper = "IN";
                    value = "(" + Value.ToString() + ")";
                    break;
                case SqlOperator.NotIn:
                    oper = "NOT IN ";
                    value = "(" + Value.ToString() + ")";
                    break;
                case SqlOperator.NotEqual:
                    oper = "<>";
                    break;

            }
            if (ValueIsSubSelect)
            {
                value = string.IsNullOrWhiteSpace(Value.ToString()) ? DBNull.Value : Value;
            }

            if (value == DBNull.Value)
            {
                switch (Operator)
                {
                    case SqlOperator.Is:
                    case SqlOperator.IsNot:
                        return String.Format(" {0} ({1} {2} NULL)", isAppendUnite ? Unite.ToString() : "", Name, oper);
                }
            }
            else
            {
                if (Operator != SqlOperator.In && Operator != SqlOperator.NotIn)
                {
                    switch (FieldType)
                    {
                        case DbType.AnsiString:
                        case DbType.AnsiStringFixedLength:
                        case DbType.String:
                        case DbType.StringFixedLength:
                            value = String.Format("'{0}'", value);
                            break;
                        case DbType.Date:
                        case DbType.DateTime:
                        case DbType.DateTime2:
                        case DbType.DateTimeOffset:
                            value = String.Format("'{0}'", value);
                            break;
                        case DbType.Boolean:
                            bool tv = (bool)value;
                            value = tv ? 1 : 0;
                            break;
                        default:
                            if (fType == DbType.String)
                            {
                                goto case DbType.String;
                            }
                            break;
                    }
                }
                return String.Format(" {0} ({1} {2} {3})", isAppendUnite ? Unite.ToString() : String.Empty, Name, oper, ValueIsSubSelect ? String.Format("({0})", value) : value);
            }
            return String.Empty;
        }

        public SqlCondition()
        {
            this.Unite = UniteType.AND;
        }
        public SqlCondition(UniteType unite, string name, DbType fieldType, SqlOperator opt, object value)
            : this()
        {
            this.FieldType = fieldType;
            this.Name = name;
            this.Operator = opt;
            this.Unite = unite;
            this.Value = value;
            this.ValueIsSubSelect = false;
        }
        public SqlCondition(UniteType unite, string name, SqlOperator opt, string value)
            : this(unite, name, DbType.AnsiString, opt, value)
        {
        }
    }

    public class SqlConditionGroup
    {
        public UniteType Unite { get; set; }

        private List<SqlCondition> conditions;
        public List<SqlCondition> Conditions
        {
            get { return conditions; }
        }

        private List<SqlConditionGroup> conditionGroup;
        public List<SqlConditionGroup> ConditionGroup
        {
            get { return conditionGroup; }
        }

        public void AddSqlCondition(UniteType unite, string name, DbType fieldType, SqlOperator opt, object value)
        {
            conditions.Add(new SqlCondition(unite, name, fieldType, opt, value));
        }


        public void AddSqlCondition(string name, DbType fieldType, SqlOperator opt, object value)
        {
            conditions.Add(new SqlCondition(UniteType.AND, name, fieldType, opt, value));
        }

        public void AddSqlCondition(UniteType unite, string name, SqlOperator opt, string value)
        {
            conditions.Add(new SqlCondition(unite, name, opt, value));
        }

        public void AddSqlCondition(string name, SqlOperator opt, string value)
        {
            conditions.Add(new SqlCondition(UniteType.AND, name, opt, value));
        }

        private string GetInValue<T>(IEnumerable<T> e)
        {
            Type t = typeof(T);
            string value = "";

            if (t == typeof(byte) || t == typeof(sbyte) || t == typeof(short) || t == typeof(ushort)
                || t == typeof(int) || t == typeof(uint) || t == typeof(long) || t == typeof(ulong)
                || t == typeof(float) || t == typeof(double) || t == typeof(decimal))
            {
                value = string.Join(",", (from v in e select SqlHelper.FormatConditionValue(v.ToString())));
            }
            else
            {
                value = string.Format("'{0}'", string.Join("','", (from v in e select SqlHelper.FormatConditionValue(v.ToString()))));
            }
            return value;
        }

        public void AddSqlCondition_In<T>(UniteType unite, string name, IEnumerable<T> e)
        {
            if (e == null || e.Count() == 0)
            {
                return;
            }
            string value = GetInValue<T>(e);
            conditions.Add(new SqlCondition(unite, name, SqlOperator.In, value));
        }

        public void AddSqlCondition_NotIn<T>(UniteType unite, string name, IEnumerable<T> e)
        {
            if (e == null || e.Count() == 0)
            {
                return;
            }
            string value = GetInValue<T>(e);
            conditions.Add(new SqlCondition(unite, name, SqlOperator.NotIn, value));
        }

        public void AddSqlCondition_In<T>(UniteType unite, string name, IEnumerable<T> e, Func<T, string> toSqlValue)
        {
            if (e == null || e.Count() == 0)
            {
                return;
            }

            string value = toSqlValue == null ? GetInValue<T>(e) : string.Join(",", (from v in e select toSqlValue(v)));

            conditions.Add(new SqlCondition(unite, name, SqlOperator.In, value));
        }

        public void AddSqlCondition_NotIn<T>(UniteType unite, string name, IEnumerable<T> e, Func<T, string> toSqlValue)
        {
            if (e == null || e.Count() == 0)
            {
                return;
            }

            string value = toSqlValue == null ? GetInValue<T>(e) : string.Join(",", (from v in e select toSqlValue(v)));

            conditions.Add(new SqlCondition(unite, name, SqlOperator.NotIn, value));
        }

        public void AddSqlConditionGroup(SqlConditionGroup group)
        {
            conditionGroup.Add(group);
        }

        public SqlConditionGroup()
        {
            conditions = new List<SqlCondition>();
            conditionGroup = new List<SqlConditionGroup>();
            Unite = UniteType.AND;
        }

        /// <summary>
        /// 格式如：" AND (TableA.Col1 = 1) AND (TableA.Col2 = 'str') AND ((TableB.Col1 = 1) OR (TableB.Col2 = 'str'))"
        /// </summary>
        /// <param name="isAppendUnite">是否加上连接关键字: AND, OR</param>
        /// <returns></returns>
        public override string ToString()
        {
            return ToString(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isAppendUnite">是否加上连接关键字: AND, OR</param>
        /// <returns></returns>
        public string ToString(bool isAppendUnite)
        {
            string conStr = FormatConditions(this);
            if (!string.IsNullOrWhiteSpace(conStr))
            {
                conStr = string.Format(" {0} ({1})", isAppendUnite ? Unite.ToString() : String.Empty, conStr);
            }
            return conStr;
        }

        private string FormatConditions(SqlConditionGroup group)
        {
            StringBuilder builder = new StringBuilder();
            bool isHave = false;
            if (group.Conditions != null && group.Conditions.Count > 0)
            {
                int i = 0;
                foreach (SqlCondition condition in group.Conditions)
                {
                    string conStr = condition.ToString(isHave);
                    if (string.IsNullOrWhiteSpace(conStr))
                    {
                        continue;
                    }
                    builder.Append(conStr);
                    isHave = true;
                    i++;
                }
            }
            if (group.ConditionGroup != null && group.ConditionGroup.Count > 0)
            {
                int i = 0;
                foreach (SqlConditionGroup g in group.ConditionGroup)
                {
                    string conStr = g.ToString(isHave);
                    if (string.IsNullOrWhiteSpace(conStr))
                    {
                        continue;
                    }
                    builder.Append(conStr);
                    isHave = true;
                    i++;
                }
            }
            return builder.ToString();
        }
    }

    public static class SqlBuilder
    {
        public const string DefaultConditionPlaceHolder = "#WhereString#";
        public static string BuildDataCommandString(string commandString, SqlConditionGroup condition, string conditionPlaceHolder = DefaultConditionPlaceHolder)
        {
            string conStr = "";
            if (condition != null)
            {
                conStr = condition.ToString(false);
            }
            string ph = String.IsNullOrWhiteSpace(conditionPlaceHolder) ? DefaultConditionPlaceHolder : conditionPlaceHolder;
            return commandString.Replace(ph, string.IsNullOrWhiteSpace(conStr) ? "" : string.Format("WHERE {0}", conStr));
        }
    }
}
