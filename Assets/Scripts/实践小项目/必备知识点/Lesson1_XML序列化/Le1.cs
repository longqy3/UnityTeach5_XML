using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public class Test
{
    public int test1 = 1;
    private int test2 = 2;
    protected int test3 = 3;
    internal int test4 = 4;

}
public class Le1 : MonoBehaviour
{
    void Start()
    {
        //  序列化 就是把类对象 转换为可存储和传输的数据
        //  反序列化 就是把存储或收到的数据 转换为 类对象
        #region 一.xml序列化的实现
        
        //  1.第一步准备一个数据结构类
        Test test = new Test();
        //  2.进行序列化
        //  关键知识点
        //  XmlSerializer    用于序列化对象为xml的关键类
        //  StreamWriter    用于存储文件
        //  using   用于方便流对象释放和销毁

        //  第一步:确定存储路径
        string path = Application.persistentDataPath + "/Test.xml";
        print(path);
        //  第二步:结合 using知识点和StreamWriter这个流对象来写入文件
        //  括号内的代码:写入一个文件流  如果有该文件会直接打开并修改  如果没有该文件 直接新建一个文件
        //  括号当中包裹的对象会在大括号语句块结束后 自动释放掉
        //  using一般是配合  内存占用比较大 或 有读写操作时  进行使用的
        using(StreamWriter sw = new StreamWriter(path))
        {
            //  第三步:进行xml文件序列化
            //  就是直接将类对象写入xml文件中了,非常快
            XmlSerializer serializer = new XmlSerializer(typeof(Test));
            serializer.Serialize(sw, test);
            //  但只能读public的成员
            //  也不支持字典类型
        }


        #region 二.自定义节点名 或 属性
        //  [XmlAttribute("新属性名")]  改成属性
        //  [XmlArrayItem("新类型名")]  改类型名
        //  [XmlElement("新成员名")]  改成员名
        #endregion
        #endregion
    }

    void Update()
    {
        
    }
}
