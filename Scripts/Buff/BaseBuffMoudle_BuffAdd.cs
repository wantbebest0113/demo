using System.Collections;
using System.Collections.Generic;
using Buff;
using UnityEngine;
[CreateAssetMenu(fileName = "BaseBuffMoudle_buff", menuName = "Buff/BaseBuffMoudle_BuffAdd")]
public class BaseBuffMoudle_BuffAdd : BaseBuffMoudle
{
    public override void Apply(BuffExample buffExample,GameObject Target=null)
    {
        //应用buff
        if(Target==null || Target.GetComponent<BuffHandler>() == null)
        {
            return;
        }
        BuffData buffData=GameDataManager.Instance.GetBuffData(1001);
        if (buffData != null)
        {
            Target.GetComponent<BuffHandler>().AddBuff(buffData,buffExample.Owner);
        }
    }
}
