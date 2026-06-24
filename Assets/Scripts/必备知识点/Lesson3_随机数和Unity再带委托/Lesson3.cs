using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Lesson3 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        #region 知识点一 随机数
        //Unity中的随机数
        //Unity当中 的Random类 此Random(Unity)非彼Random（C#）
        //使用随机数 int重载 规则是   左包含 右不包含
        //Random r = new Random();
        int num = Random.Range(0,100);//0~99之间的数
        print(num);
        //float重载 规则是 左右都包含！！！！
        float randomNumF = Random.Range(1.1f, 99.9f);

        // C#中的随机数
        //System.Random r = new System.Random();
        //r.Next(0, 100);
        #endregion

        #region 知识点二 委托
        //C#的自带委托
        System.Action ac = () =>//无参无返回值
        {
            print("123");
        };
        System.Action<int, float> ac2 = (i,f) =>  //有参无返回值
        {

        };
        System.Func<int> fun1 = () =>   //有返回值
        {
            return 1; 
        };
        //Func<参数类型, 返回值类型>
        System.Func<int,string> fun2 = (i) =>   //有参有返回值
        {
            return "123";
        };
        //调用
        //string result = fun2(100);
        //Debug.Log(result);  // 输出：123



        //Unity的自带委托
        UnityAction uac = () =>
        {

        };
        UnityAction<string> uac1 = (s) =>
        {

        };
        #endregion
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
