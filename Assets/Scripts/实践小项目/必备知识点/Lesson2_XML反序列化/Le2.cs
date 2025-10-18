using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public class Le2 : MonoBehaviour
{
    void Start()
    {
        #region 一:判断文件是否存在
        string path = Application.persistentDataPath + "/Test.xml";
        if (!File.Exists(path))
        {
            print("文件不存在!!!");
            return;
        }
        #endregion

        #region 二.反序列化
        using(StreamReader sr = new StreamReader(path))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Test));
            Test test = (Test)serializer.Deserialize(sr);
            //  List类型的对象如果有初始化的话,会重复元素,所以不能初始化
        }
        #endregion
    }

    void Update()
    {
        
    }
}
