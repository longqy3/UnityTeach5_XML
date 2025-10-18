using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public class Lesson4Test
{
    public int test1;

    public SerializerDictionary<int, string> dic;
}
public class Le4 : MonoBehaviour
{
    void Start()
    {
        Lesson4Test test = new Lesson4Test();
        //  这里还要先初始化一下
        test.dic = new SerializerDictionary<int, string>();
        //test.dic.Add(1, "111");
        //test.dic.Add(2, "222");
        //test.dic.Add(3, "333");
        string path = Application.persistentDataPath + "/Test4.xml";
        //using (StreamWriter sw = new StreamWriter(path))
        //{
        //    XmlSerializer s = new XmlSerializer(typeof(Lesson4Test));
        //    s.Serialize(sw, test);
        
        using(StreamReader  sr = new StreamReader(path))
        {
            XmlSerializer s = new XmlSerializer(typeof(Lesson4Test));
            test = (Lesson4Test)s.Deserialize(sr);
        }
    }

    void Update()
    {
        
    }
}
