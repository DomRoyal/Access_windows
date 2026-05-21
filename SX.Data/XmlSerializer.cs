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
    public class XmlSerializer
    {
        public static string SerializeToString<T>(T info, bool isRemoveDeclarationNode = false, XmlRootAttribute xmlRoot = null)
        {
            if (info == null)
            {
                return null;
            }
            using (StringWriter writer = new StringWriter())
            {
                System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(T), xmlRoot);
                xmlSerializer.Serialize(writer, info);
                string xmlString = writer.ToString();
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlString);
                if (isRemoveDeclarationNode)
                {
                    xmlString = doc.DocumentElement.OuterXml;
                }
                return xmlString;
            }
        }
        public static void SerializeToFile<T>(T info, string fileFullName)
        {
            if (info == null)
            {
                return;
            }
            using (XmlWriter writer = XmlWriter.Create(fileFullName))
            {
                System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                xmlSerializer.Serialize(writer, info);
            }
        }

        public static T DeserializeFromFile<T>(string fileFullName)
        {
            using (XmlReader reader = XmlReader.Create(fileFullName))
            {
                System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                object o = xmlSerializer.Deserialize(reader);
                return (T)o;
            }
        }

        public static T DeserializeFromString<T>(string xmlString, XmlRootAttribute xmlRoot = null) where T : class ,new()
        {
            using (StringReader sReader = new StringReader(xmlString))
            {
                using (XmlReader reader = XmlReader.Create(sReader))
                {
                    System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(T), xmlRoot);
                    object o = xmlSerializer.Deserialize(reader);
                    return (T)o;
                }
            }
        }

        public static T ChangeType<T>(object obj) where T : class ,new()
        {
            if (obj == null)
            {
                return null;
            }
            using (MemoryStream stream = new MemoryStream())
            {
                System.Xml.Serialization.XmlSerializer objSerializer = new System.Xml.Serialization.XmlSerializer(obj.GetType());
                objSerializer.Serialize(stream, obj);
                stream.Position = 0;
                System.Xml.Serialization.XmlSerializer tSerializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                object newObj = tSerializer.Deserialize(stream);
                return newObj as T;
            }
        }

    }
}
