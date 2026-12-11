using UnityEngine;

public class LampReactor : BaseReactor
{
    [SerializeField] private Light lampLight;
    [SerializeField] private AudioSource clickSound;

    private bool isOn = false;

    private void Start()
    {
        if (lampLight != null)
        {
            lampLight.enabled = isOn;
        }
    }

    public override void React()
    {
        isOn = !isOn;

        if (lampLight != null)
        {
            lampLight.enabled = isOn;
        }

        if (clickSound != null)
        {
            clickSound.Play();
        }
    }
}