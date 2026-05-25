using System;
using Framework_Base;
using Framework_Base.UI;
using UnityEngine;

namespace _Unit
{
    public class Unit : MonoBehaviour
    {
        [SerializeField] protected Attribute baseAttribute;
        [SerializeField] protected Attribute currentAttribute;

        [Header("血量UI")]
        [Tooltip("头顶血条预制体资源路径（AssetBundle），留空则跳过血条创建")]
        [SerializeField] protected string healthBarPrefabPath = "WorldHealthBar";

        public event Action<int, int> OnHpChanged; // (current, max)
        public event Action<int, int> OnMpChanged; // (current, max)
        public event Action OnDied;

        public Attribute BaseAttribute => baseAttribute;
        public Attribute CurrentAttribute => currentAttribute;
        [SerializeField]public bool IsDead => currentAttribute != null && currentAttribute.currentHp <= 0;

        public virtual void Awake()
        {
            InitHealthUI();
        }

        /// <summary>
        /// 初始化血量显示 UI。默认实现通过 AssetBundleManager 异步加载血条预制体，
        /// 挂载到 UIManager 的 Canvas 下，并订阅 OnHpChanged 事件。Hero 可重写以使用 HUD 等其他方式。
        /// </summary>
        protected virtual void InitHealthUI()
        {
            if (string.IsNullOrEmpty(healthBarPrefabPath))
            {
                Debug.LogWarning($"[{nameof(Unit)}] {gameObject.name} 的 healthBarPrefabPath 未配置，跳过血条创建。");
                return;
            }

            AssetBundleManager.Instance.LoadAssetsAsync<GameObject>(healthBarPrefabPath, (handle) =>
            {
                if (handle.Result == null)
                {
                    Debug.LogError($"[{nameof(Unit)}] 血条预制体加载失败：{healthBarPrefabPath}");
                    return;
                }

                var canvas = UIManager.Instance?.GetCanvas();
                if (canvas == null)
                {
                    Debug.LogError($"[{nameof(Unit)}] UIManager Canvas 为 null，无法创建血条。");
                    return;
                }

                // 异步加载期间 Unit 可能已被销毁，防御性检查
                if (gameObject == null) return;

                var barObj = Instantiate(handle.Result, UIManager.Instance.GetLayer(UI_Layer.Three));
                var healthBar = barObj.GetComponent<WorldHealthBar>();
                if (healthBar == null)
                {
                    Debug.LogError($"[{nameof(Unit)}] 血条预制体缺少 WorldHealthBar 组件。");
                    Destroy(barObj);
                    return;
                }

                healthBar.Init(transform, new Vector3(0f, 1.5f, 0f), canvas);
                OnHpChanged += healthBar.UpdateHealth;
            });
        }

        public virtual void InitAttribute(Attribute attr)
        {
            baseAttribute = attr;
            currentAttribute = new Attribute();
            attr.CopyTo(currentAttribute);
        }

        public virtual void TakeDamage(int damage)
        {
            if (currentAttribute == null) return;
            currentAttribute.currentHp = Mathf.Max(0, currentAttribute.currentHp - damage);
            OnHpChanged?.Invoke(currentAttribute.currentHp, currentAttribute.maxHp);
            if (IsDead) OnDied?.Invoke();
        }

        public virtual void Heal(int amount)
        {
            if (currentAttribute == null) return;
            currentAttribute.currentHp = Mathf.Min(currentAttribute.maxHp, currentAttribute.currentHp + amount);
            OnHpChanged?.Invoke(currentAttribute.currentHp, currentAttribute.maxHp);
        }

        public virtual bool ConsumeMana(int amount)
        {
            if (currentAttribute == null || currentAttribute.currentMp < amount) return false;
            currentAttribute.currentMp -= amount;
            OnMpChanged?.Invoke(currentAttribute.currentMp, currentAttribute.maxMp);
            return true;
        }

        /// <summary>
        /// 供子类触发血量变化事件（C# event 只能在声明类内部 Invoke）
        /// </summary>
        protected void TriggerHpChanged(int current, int max)
        {
            OnHpChanged?.Invoke(current, max);
        }

        /// <summary>
        /// 供子类触发蓝量变化事件（C# event 只能在声明类内部 Invoke）
        /// </summary>
        protected void TriggerMpChanged(int current, int max)
        {
            OnMpChanged?.Invoke(current, max);
        }
        public virtual Attribute GetcurrentAttribute()
        {
            return currentAttribute;
        }
    }

    [Serializable]
    public class Attribute
    {
        [Header("生存")]
        public int maxHp;
        public int maxMp;
        public int currentHp;
        public int currentMp;

        [Header("攻防")]
        public int attack;
        public int defense;
        public int magicAttack;
        public int magicDefense;

        [Header("战斗系数")]
        [Range(0f, 1f)]
        public float critRate;
        public float critDamage;
        public float damageBonus;

        [Header("功能")]
        public float moveSpeed;
        public float attackSpeed;

        public void CopyTo(Attribute target)
        {
            target.maxHp = maxHp;
            target.maxMp = maxMp;
            target.currentHp = currentHp;
            target.currentMp = currentMp;
            target.attack = attack;
            target.defense = defense;
            target.magicAttack = magicAttack;
            target.magicDefense = magicDefense;
            target.critRate = critRate;
            target.critDamage = critDamage;
            target.damageBonus = damageBonus;
            target.moveSpeed = moveSpeed;
            target.attackSpeed = attackSpeed;
        }
    }
}
