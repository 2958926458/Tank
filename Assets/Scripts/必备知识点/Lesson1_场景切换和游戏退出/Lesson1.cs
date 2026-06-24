using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Lesson1 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        #region 知识点一 场景切换
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //切换到场景2 alt+enter
            //直接写代码切换场景会报错，因为没有把场景加载到场景列表中 file—Build settings
            SceneManager.LoadScene("Test2");
        }
        #endregion

        #region 知识点二 退出游戏
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();//退出游戏，在编辑模式下没用，在发布游戏后才有用
        }
        #endregion
    }
}
