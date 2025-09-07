using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Animator))]
public class AnimationAttackCallback : MonoBehaviour
{
    Animator animator;
    public UnityEvent onTrigger;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void TriggerEvent()
    {
        onTrigger?.Invoke();
    }
}
