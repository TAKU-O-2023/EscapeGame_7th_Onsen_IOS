using UnityEngine;

public class PlayAnimationOnEnable : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string triggerName = "Start"; // アニメーターのトリガー名

    void OnEnable()
    {
        if (animator != null)
        {
            animator.SetTrigger(triggerName);
        }
    }
}
