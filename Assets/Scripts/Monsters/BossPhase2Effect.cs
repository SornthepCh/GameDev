
using UnityEngine;

public class BossPhase2Effect : MonoBehaviour
{
    [SerializeField] private ParticleSystem phaseTwoAura;

    public void PlayPhaseTwoEffect()
    {
        if (phaseTwoAura == null) return;

        phaseTwoAura.Play();
    }
}
