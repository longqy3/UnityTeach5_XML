using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LoadXml : MonoBehaviour
{
    void Start()
    {
        #region 一.读取Xml文件
        //  C#读取XMl的方法
        //  1.XmlDocument   (把数据加载到内存中, 方便读写)
        //  2.XmlTextReader (以流形式加载, 内存占用更少, 但是是单向只读, 使用不是特别方便, 除非有特殊需求)
        //  3.Linq          (以后再讲)

        //  所以使用XmlDocument类读取是最容易理解和操作的

        //  读取Xml的方法,有两种
        //  1.直接通过xml字符串内容来加载xml文件
        XmlDocument xml = new XmlDocument();
        //  读的是存放在Resources文件下的xml
        TextAsset asset = Resources.Load<TextAsset>("TestXml");
        print(asset.text);
        xml.LoadXml(asset.text);

        //  2.通过xml路径去读取,这个是读StreamingAssets下的xml文件
        //  因为打包出去后Resources的文件会变动,所以一般不用这个方法读Resources下的xml文件,但可以读StreamingAssets下的
        xml.Load(Application.streamingAssetsPath + "/TestXml.xml");
        #endregion

        #region 二.读取元素和属性信息
        //  获取根节点
        XmlNode root = xml.SelectSingleNode("Root");
        //  然后通过根节点获取  单个子节点
        XmlNode nodeName = root.SelectSingleNode("name");
        print(nodeName.InnerText);

        //  得到节点的属性
        XmlNode nodeIter = root.SelectSingleNode("Item");
        //  第一种
        print(nodeIter.Attributes["id"].Value);
        //  第二种,差不多的  记第一种就行
        print(nodeIter.Attributes.GetNamedItem("id").Value);


        //  获得多节点方法     用于获得同名的多个节点
        XmlNodeList friendList = root.SelectNodes("Friend");
        foreach(XmlNode friendNode in friendList)
        {
            print(friendNode.SelectSingleNode("name").InnerText);
        }
        //  还有for循环,不展示
        #endregion

    }

    void Update()
    {
        
    }
}
