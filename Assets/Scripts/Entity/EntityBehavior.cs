using UnityEngine;

public class EntityBehavior : MonoBehaviour
{
    private Transform entityTarget;
    public AudioClip entitySound;
    [SerializeField] private Animator _animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        entityTarget = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(entitySound, transform.position);
            AnimateEntity();
            transform.LookAt(entityTarget);
        }
        if (tag == "Frozen" && other.gameObject.CompareTag("Player"))
        {
            FreezeableObject freezeable = GetComponent<FreezeableObject>();
            if (freezeable != null)
            {
                freezeable.Unfreeze();
            }
        }
    }
    public void AnimateEntity()
    {
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
        else
        {
            Debug.LogWarning("Animator component is not assigned in the inspector.");
        }
        _animator.SetTrigger("Ribbit");
    }
}
