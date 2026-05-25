using System.Collections;
using System.Collections.Generic;
using Buff;
using UnityEngine;
namespace Buff
{
    public abstract class BaseBuffMoudle:ScriptableObject
    {
        public abstract void Apply(BuffExample buffExample,GameObject Target=null);
    }
}

