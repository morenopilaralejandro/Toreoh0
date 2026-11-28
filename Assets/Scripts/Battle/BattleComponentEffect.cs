using UnityEngine;
using System.Collections;
using System.Threading.Tasks;

public class BattleComponentEffect
{
    private Battle battle;
    private ParticleSystem particleSystemEssence;
    private ParticleSystem particleSystemCapture;

    public BattleComponentEffect(
        Battle battle,
        ParticleSystem particleSystemEssence,
        ParticleSystem particleSystemCapture) 
    {
        this.battle = battle;
        this.particleSystemEssence = particleSystemEssence;
        this.particleSystemCapture = particleSystemCapture;
    }

    public async Task LoadAsync()
    {
        await SceneLoaderManager.Instance.StartCoroutineAsync(ExecuteCheckParticleAlive());
    }

    private IEnumerator ExecuteCheckParticleAlive() 
    {
        while(particleSystemEssence.isPlaying) yield return null;
        while(particleSystemCapture.isPlaying) yield return null;
    }

    public void Dispose() 
    {
        
    }

    // logic
    private void PlayEffectEssence(CharacterEntityBattle entity) 
    {
        PlayEffect(particleSystemEssence, entity.transform.position, "sfx-essence_overflow");
    }

    private void PlayEffectCapture(CharacterEntityBattle entity) 
    {
        PlayEffect(particleSystemCapture, entity.transform.position, null);
    }

    private void PlayEffect(ParticleSystem particleSystem, Vector3 pos, string addressSfx)
    {
        particleSystem.transform.position = pos;
        particleSystem.Play();
        if (!string.IsNullOrEmpty(addressSfx)) _ = AudioManager.Instance.Sfx.Play(addressSfx);
    }

    // Event
    public void Subscribe()
    {
        UIEvents.OnCharacterFainted += OnCharacterFainted;
        UIEvents.OnCharacterCaptured += OnCharacterCaptured;
    }

    public void Unsubscribe()
    {
        UIEvents.OnCharacterFainted -= OnCharacterFainted;
        UIEvents.OnCharacterCaptured -= OnCharacterCaptured;
    }

    private void OnCharacterFainted(CharacterEntityBattle entity) 
    {
        PlayEffectEssence(entity);
    }

    private void OnCharacterCaptured(CharacterEntityBattle entity) 
    {
        PlayEffectCapture(entity);
    }
}
