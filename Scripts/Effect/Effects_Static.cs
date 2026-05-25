using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Effect_Fight
{
    //全局唯一静态函数，用于对Effect进行触发，所有的effect都是通过他触发的
    public static class Effects_Static
    {
       public static DamageEffect damageEffect = new DamageEffect();
    }

}

