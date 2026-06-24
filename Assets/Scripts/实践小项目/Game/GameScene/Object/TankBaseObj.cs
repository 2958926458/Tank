using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TankBaseObj : MonoBehaviour
{
    public int atk = 5;
    public int def;
    public int maxHp = 100;
    public int hp = 100;
    //所有坦克都有炮台
    public Transform tankHead;

    //移动旋转数度
    public float moveSpeed = 10;
    public float roundSpeed = 100;
    public float headRoundSpeed = 100;
    
    //死亡特效 关联对应预设体，死亡的时候 动态创建出来 设置位置即可
    public GameObject deadEff;

    /// <summary>
    /// 开火抽象方法 子类重写开火行为
    /// </summary>
    public abstract void Fire();
    /// <summary>
    /// 我被别人攻击，自己受伤
    /// </summary>
    /// <param name="other"></param>
    public virtual void Wound(TankBaseObj other)
    {
        int dmg = other.atk - this.def;
        if (dmg <= 0)
            return;
        //如果伤害大于0 就应该减血
        this.hp -= dmg;
        //判断 如果血量<=0 就死亡
        if (this.hp <= 0)
        {
            this.hp = 0;
            this.Dead();
        }
    }
    /// <summary>
    /// 死亡行为，自己血量<=0时
    /// </summary>
    public virtual void Dead()
    {
        //对象死亡，在场景上移除该对象
        Destroy(this.gameObject);
        //死亡的时候 可能所有坦克对象 都播放一个对象的特效
        if(deadEff != null)
        {
            //实例化对象时 顺便把位置和角度也设置了
            GameObject effObj = Instantiate(deadEff,this.transform.position,this.transform.rotation);
            AudioSource audioSource = effObj.GetComponent<AudioSource>();
            //根据音乐数据 设置音效大小和是否播放
            //设置音效大小
            audioSource.volume = GameDataMgr.Instance.musicData.soundValue;
            //音效是否播放
            audioSource.mute = !GameDataMgr.Instance.musicData.isOpenSound;
            audioSource.Play();
        }
    }
}
