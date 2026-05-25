using System;
using UnityEngine;

namespace _Unit
{
    public enum MoveState
    {
        Idle=0,
        Run,
        Dash
    }

    public enum LifeState
    {
        Alive=0,
        Dead
    }

    public enum CombatState
    {
        Normal=0,
        CastingSkill,
        UsingSkill,
        Hit,
        Stun
    }

    public class PlayerStateMachine : MonoBehaviour
    {
        // ========== 当前状态 ==========
        [SerializeField]public MoveState CurrentMoveState = MoveState.Idle;
        [SerializeField]public LifeState CurrentLifeState  = LifeState.Alive;
        [SerializeField]public CombatState CurrentCombatState  = CombatState.Normal;

        // ========== 上一状态 ==========
        public MoveState PreviousMoveState  = MoveState.Idle;
        public LifeState PreviousLifeState  = LifeState.Alive;
        public CombatState PreviousCombatState  = CombatState.Normal;

        // ========== 各维度状态变化事件 ==========
        public event Action<MoveState, MoveState> OnMoveStateChanged;
        public event Action<LifeState, LifeState> OnLifeStateChanged;
        public event Action<CombatState, CombatState> OnCombatStateChanged;

        // ========== 便捷属性 ==========
        public bool CanMove => CurrentLifeState != LifeState.Dead
                            && CurrentCombatState != CombatState.Hit
                            && CurrentCombatState != CombatState.Stun;

        public bool CanAttack => CurrentLifeState != LifeState.Dead
                              && CurrentCombatState != CombatState.Stun
                              && CurrentCombatState != CombatState.Hit
                              && CurrentCombatState != CombatState.CastingSkill;

        public bool CanCast => CurrentLifeState != LifeState.Dead
                            && CurrentCombatState != CombatState.Stun
                            && CurrentCombatState != CombatState.CastingSkill;

        public bool IsInvincible => CurrentCombatState == CombatState.Hit
                                 || CurrentLifeState == LifeState.Dead;

        // ========== 状态切换方法 ==========
        public void ChangeMoveState(MoveState newState)
        {
            if (CurrentMoveState == newState) return;

            PreviousMoveState = CurrentMoveState;
            CurrentMoveState = newState;
            OnMoveStateChanged?.Invoke(newState, PreviousMoveState);
        }

        public void ChangeLifeState(LifeState newState)
        {
            if (CurrentLifeState == newState) return;

            if (CurrentLifeState == LifeState.Dead && newState != LifeState.Alive)
            {
                Debug.LogWarning("[PlayerStateMachine] 死亡后不能直接改变生命状态，如需复活请显式调用 ChangeLifeState(LifeState.Alive)");
                return;
            }

            PreviousLifeState = CurrentLifeState;
            CurrentLifeState = newState;
            OnLifeStateChanged?.Invoke(newState, PreviousLifeState);
        }

        public void ChangeCombatState(CombatState newState)
        {
            if (CurrentCombatState == newState) return;

            if (CurrentLifeState == LifeState.Dead && newState != CombatState.Normal)
                return;

            PreviousCombatState = CurrentCombatState;
            CurrentCombatState = newState;
            OnCombatStateChanged?.Invoke(newState, PreviousCombatState);
        }
    }
}
