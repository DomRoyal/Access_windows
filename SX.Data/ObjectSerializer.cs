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
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;

namespace SX.Data
{
    public class ObjectSerializer
    {
        public static byte[] Serialize(object obj)
        {
            if (obj == null)
            {
                return new byte[0];
            }
            BinaryFormatter formatter = new BinaryFormatter();
            using (MemoryStream stream = new MemoryStream())
            {
                formatter.Serialize(stream, obj);
                int size = (int)stream.Position;
                byte[] t = new byte[size];
                stream.Position = 0;
                stream.Read(t, 0, size);
                return t;
            }
        }

        public static T Deserialize<T>(byte[] objByte)
        {
            if (objByte == null || objByte.Length < 1)
            {
                return default(T);
            }
            BinaryFormatter formatter = new BinaryFormatter();
            using (MemoryStream stream = new MemoryStream(objByte.Length))
            {
                stream.Write(objByte, 0, objByte.Length);
                stream.Position = 0;
                object newObj = formatter.Deserialize(stream);
                return (T)newObj;
            }
        }

        public static T Copy<T>(T obj)
        {
            if (obj == null)
            {
                return default(T);
            }
            BinaryFormatter formatter = new BinaryFormatter();
            using (MemoryStream stream = new MemoryStream())
            {
                formatter.Serialize(stream, obj);
                stream.Position = 0;
                object newObj = formatter.Deserialize(stream);
                return (T)newObj;
            }
        }

    }
}
