using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using UnityEngine;

public class Test2 : IXmlSerializable
{
    public int a;
    public string b;

    public XmlSchema GetSchema()
    {
        return null;
    }

    public void ReadXml(XmlReader reader)
    {
        //  1.读属性
        //a = int.Parse(reader["a"]);
        //b = reader["b"];

        //  2.读节点
        //  第一种
        //reader.Read();
        //reader.Read();
        //a = int.Parse(reader.Value);
        //reader.Read();
        //reader.Read();
        //reader.Read();
        //b = reader.Value;

        //  第二种写法
        //while (reader.Read())
        //{
        //    if(reader.NodeType == XmlNodeType.Element)
        //    {
        //        switch (reader.Name)
        //        {
        //            case "a":
        //                reader.Read();
        //                a = int.Parse(reader.Value); 
        //                break;
        //            case "b":
        //                reader.Read();
        //                b = reader.Value;
        //                break;
        //        }
        //    }
        //}

        //  3.读包裹节点
        XmlSerializer s = new XmlSerializer(typeof(int));
        XmlSerializer s1 = new XmlSerializer(typeof(string));
        //  先读根节点
        reader.Read();
        reader.ReadStartElement("a");
        a = (int)s.Deserialize(reader);
        reader.ReadEndElement();

        reader.ReadStartElement("b");
        b = s.Deserialize(reader).ToString();
        reader.ReadEndElement();
    }

    public void WriteXml(XmlWriter writer)
    {
        //  1.写属性
        //writer.WriteAttributeString("a", a.ToString());
        //writer.WriteAttributeString("b", b);

        //  2.写节点
        //writer.WriteElementString("a", a.ToString());
        //writer.WriteElementString("b", b);

        //  3.写包裹节点
        XmlSerializer s = new XmlSerializer(typeof(int));
        writer.WriteStartElement("a");
        s.Serialize(writer, a);
        writer.WriteEndElement();

        XmlSerializer s2 = new XmlSerializer(typeof(string));
        writer.WriteStartElement("b");
        s2.Serialize(writer, b);
        writer.WriteEndElement();    
    }
}
public class Le3 : MonoBehaviour
{
    void Start()
    {
        //  让一些不能序列化或反序列化的对象能被处理
        //  继承这个接口即可
        Test2 test = new Test2();
        test.b = "123";
        string path = Application.persistentDataPath + "/Test2";

        //  序列化
        using(StreamWriter writer = new StreamWriter(path))
        {
            //  引用类型如果是空的话是不会存的
            XmlSerializer s = new  XmlSerializer(typeof(Test2));
            s.Serialize(writer, test);
        }

        //  反序列化
        using(StreamReader reader = new StreamReader(path))
        {
            XmlSerializer s = new XmlSerializer(typeof(Test2));
            Test2 t = (Test2)s.Deserialize(reader);
        }


    }

    void Update()
    {
        
    }
}
