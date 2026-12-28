
using UnityEngine;
using System.Collections;

public class MonsterAnimation : MonoBehaviour
{
    [Header("Animator")]
    [SerializeField] private Animator animator;

    [Header("Animation Parameters")]
    [SerializeField] private string movingParameter = "IsMoving";
    [SerializeField] private string attackTrigger = "Attack";
    [SerializeField] private string hurtTrigger = "Hurt";
    [SerializeField] private string deathTrigger = "Death";

    [Header("Death Settings")]
    [SerializeField] private string deathStateName = "Slime_Death";
    [SerializeField] private float deathTimeout = 3f;

    void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);
    }

    // ตรวจสอบว่ามี Parameter นี้ใน Animator หรือไม่
    bool HasParameter(string parameterName, AnimatorControllerParameterType type)
    {
        if (animator == null || string.IsNullOrEmpty(parameterName))
            return false;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name == parameterName && parameter.type == type)
                return true;
        }

        return false;
    }

    public void SetMoving(bool moving)
    {
        if (HasParameter(movingParameter, AnimatorControllerParameterType.Bool))
            animator.SetBool(movingParameter, moving);
    }

    public void PlayAttack()
    {
        PlayTrigger(attackTrigger);
    }

    public void PlayHurt()
    {
        PlayTrigger(hurtTrigger);
    }

    public void PlayTrigger(string triggerName)
    {
        if (HasParameter(triggerName, AnimatorControllerParameterType.Trigger))
            animator.SetTrigger(triggerName);
    }

    public IEnumerator PlayDeathAnimation()
    {
        if (animator == null)
            yield break;

        int deathHash = Animator.StringToHash(
            "Base Layer." + deathStateName
        );

        if (!animator.HasState(0, deathHash))
        {
            Debug.LogWarning(
                name + ": Death State not found: " + deathStateName
            );
            yield break;
        }

        if (!HasParameter(deathTrigger, AnimatorControllerParameterType.Trigger))
        {
            Debug.LogWarning(name + ": Death Trigger not found!");
            yield break;
        }

        animator.SetTrigger(deathTrigger);

        float timeout = deathTimeout;

        // รอจนเข้าสู่ Death State
        while (timeout > 0f)
        {
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

            if (state.fullPathHash == deathHash)
                break;

            if (animator.IsInTransition(0) &&
                animator.GetNextAnimatorStateInfo(0).fullPathHash == deathHash)
                break;

            timeout -= Time.deltaTime;
            yield return null;
        }

        if (timeout <= 0f)
        {
            Debug.LogWarning(name + ": Death Animation transition timed out!");
            yield break;
        }

        // รอจน Animation เล่นจบ
        while (timeout > 0f)
        {
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

            if (state.fullPathHash == deathHash && state.normalizedTime >= 1f)
                yield break;

            timeout -= Time.deltaTime;
            yield return null;
        }

        Debug.LogWarning(name + ": Death Animation playback timed out!");
    }
}
