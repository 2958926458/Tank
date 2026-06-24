using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletObj : MonoBehaviour
{
    //移动速度
    public float moveSpeed = 50;
    //子弹生命周期(秒)，超时自动销毁
    public float lifeTime = 5;
    //谁发射了我
    public TankBaseObj fatherObj;

    //特效对象
    public GameObject effObj;

    // Start is called before the first frame update
    void Start()
    {
        //超过生命周期自动销毁，避免子弹无限飞行
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    //和别人碰撞触发时
    private void OnTriggerEnter(Collider other)
    {
        // 如果发射子弹的坦克已经不存在，子弹直接销毁，不造成任何伤害
        if (fatherObj == null)
        {
            Destroy(gameObject);
            return;
        }

        // 判断碰撞目标是否应该受到伤害
        bool shouldDamage = false;

        if (other.CompareTag("Cube"))
        {
            shouldDamage = true;
        }
        else
        {
            // 通过组件类型判断阵营（不依赖Tag，兼容TDSTK等第三方预制体）
            TankBaseObj target = other.GetComponent<TankBaseObj>();
            if (target != null && target != fatherObj)
            {
                bool fatherIsPlayer = fatherObj is PlayerObj;
                bool targetIsPlayer = target is PlayerObj;
                // 发射者和目标分属不同阵营才造成伤害
                if (fatherIsPlayer != targetIsPlayer)
                    shouldDamage = true;
            }
        }

        if (shouldDamage)
        {
            // 尝试获取坦克组件并造成伤害
            TankBaseObj obj = other.GetComponent<TankBaseObj>();
            if (obj != null)
                obj.Wound(fatherObj);   // 传入发射者（此时发射者一定有效）

            // 生成爆炸特效
            if (effObj != null)
            {
                GameObject eff = Instantiate(effObj, transform.position, transform.rotation);
                AudioSource audioS = eff.GetComponent<AudioSource>();
                audioS.volume = GameDataMgr.Instance.musicData.soundValue;
                audioS.mute = !GameDataMgr.Instance.musicData.isOpenSound;
            }

            Destroy(gameObject);
        }
    }

    //设置拥有者
    public void SetFather(TankBaseObj obj)
    {
        fatherObj = obj;
    }

}
