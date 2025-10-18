using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

public class SaveXml : MonoBehaviour
{
    void Start()
    {
        #region 一.决定存储在哪个文件夹下
        //  存储xml文件 在Unity中一定是使用各平台都可读可写可找到的路径
        //  1.Resources  可读不可写 打包后找不到
        //  2.Application.streamingAssetsPath  可读但只有PC端可写,找得到
        //  3.Application.dataPath  打包后找不到
        //  4.Application.persistentDataPath    可读可写找得到

        string path = Application.persistentDataPath + "/PlayerInfo2";
        print(path);
        #endregion

        #region 二.存储xml文件
        //  关键类 XmlDocument 用于创建节点 存储文件
        //  关键类 XmlDeclaration 用于添加版本信息
        //  关键类 XmllElement 节点类

        //  存储五步
        //  1.创建文本对象
        XmlDocument xml = new XmlDocument();

        //  2.添加固定版本信息
        XmlDeclaration xmlDec = xml.CreateXmlDeclaration("1.0", "UTF-8", "");
        xml.AppendChild(xmlDec);

        //  3.添加根节点
        XmlElement root = xml.CreateElement("Root");
        xml.AppendChild(root);

        //  4.为根节点添加子节点
        XmlElement name = xml.CreateElement("name");
        name.InnerText = "龙千玉的六月份学习初始内容";
        root.AppendChild(name);

        XmlElement listInt = xml.CreateElement("listInt");
        for(int i = 1; i <= 3; i++)
        {
            XmlElement childNode = xml.CreateElement("int");
            childNode.InnerText = i.ToString();
            listInt.AppendChild(childNode);
        }
        root.AppendChild(listInt);

        XmlElement itemList = xml.CreateElement("itemList");
        for(int i = 1; i <= 3; i++)
        {
            XmlElement childNode = xml.CreateElement("item");
            childNode.SetAttribute("id", i.ToString());
            childNode.SetAttribute("num",(i*10).ToString());
            itemList.AppendChild(childNode);
        }
        root.AppendChild(itemList);

        //  5.保存
        xml.Save(path);
        #endregion

        #region 三.修改xml文件
        //  1.先判断是否存在
        if (File.Exists(path))
        {
            //  2.加载后  添加或删除节点
            XmlDocument newXml = new XmlDocument();
            newXml.Load(path);

            //  可以直接找子节点的子节点
            XmlNode node = newXml.SelectSingleNode("/Root/name");
            print(node.InnerText);

            //  删
            XmlNode n = newXml.SelectSingleNode("Root");
            n.RemoveChild(node);

            //  增和删的用于存储节点的对象是不一样的类型,这个要区分 ,但目前用起来好像是一样的用法?
            //  一定要分清楚节点是创在哪个xml文件下的!!!

            //  增
            XmlElement speed = newXml.CreateElement("Speed");
            speed.InnerText = "20";
            n.AppendChild(speed);

            //  最后还得保存
            newXml.Save(path);
        }
        #endregion
    }

    void Update()
    {
        
    }
}
