using UnityEngine;

public class PrincessRescue : MonoBehaviour
{
    public UIManager uiManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            uiManager.ShowWin();
            Debug.Log("Prenses kurtarýldý!");
        }
    }
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("IsHappy", true);

            winText.SetActive(true);

            Time.timeScale = 0f;
        }
    }

}