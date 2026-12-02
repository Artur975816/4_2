using UnityEngine;

namespace Assignment6
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class A6Audio : MonoBehaviour
    {
        public static A6Audio Instance { get; private set; }

        public AudioSource audioSource;

        [Header("Six player sound effects")]
        public AudioClip shotClip;
        public AudioClip hurtClip;
        public AudioClip pickupClip;
        public AudioClip explosionClip;
        public AudioClip winClip;
        public AudioClip jumpClip;
        AudioClip warningClip;
        AudioClip deathClip;
        AudioClip loseClip;

        private void Awake()
        {
            Instance = this;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            audioSource.volume = SaveSystem.SfxVolume;
            LoadMissingClips();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void LoadMissingClips()
        {
            if (shotClip == null) shotClip = Resources.Load<AudioClip>("Audio/SFX_Shot");
            if (hurtClip == null) hurtClip = Resources.Load<AudioClip>("Audio/SFX_Hurt");
            if (pickupClip == null) pickupClip = Resources.Load<AudioClip>("Audio/SFX_Pickup");
            if (explosionClip == null) explosionClip = Resources.Load<AudioClip>("Audio/SFX_Explosion");
            if (winClip == null) winClip = Resources.Load<AudioClip>("Audio/SFX_Victory");
            if (jumpClip == null) jumpClip = Resources.Load<AudioClip>("Audio/SFX_Jump");
            warningClip = Resources.Load<AudioClip>("Audio/SFX_WindUp");
            deathClip = Resources.Load<AudioClip>("Audio/SFX_Death");
            loseClip = Resources.Load<AudioClip>("Audio/SFX_Lose");
        }

        private void Play(AudioClip clip, float pitchMin = .96f, float pitchMax = 1.04f)
        {
            if (clip == null) return;
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(clip, pitchMin, pitchMax);
            else if (audioSource != null)
            {
                audioSource.pitch = Random.Range(pitchMin, pitchMax);
                audioSource.PlayOneShot(clip);
            }
        }

        public static void PlayShot() { if (Instance != null) Instance.Play(Instance.shotClip, .92f, 1.08f); }
        public static void PlayHurt() { if (Instance != null) Instance.Play(Instance.hurtClip, .98f, 1.02f); }
        public static void PlayHeal() { if (Instance != null) Instance.Play(Instance.pickupClip, .95f, 1.08f); }
        public static void PlayPickup() => PlayHeal();
        public static void PlayExplosion() { if (Instance != null) Instance.Play(Instance.explosionClip, .94f, 1.06f); }
        public static void PlayWin() { if (Instance != null) Instance.Play(Instance.winClip); }
        public static void PlayJump() { if (Instance != null) Instance.Play(Instance.jumpClip); }
        public static void PlayEnemyWarning() { if (Instance != null) Instance.Play(Instance.warningClip, .97f, 1.04f); }
        public static void PlayDeath() { if (Instance != null) Instance.Play(Instance.deathClip, 1f, 1f); }
        public static void PlayLose() { if (Instance != null) Instance.Play(Instance.loseClip, 1f, 1f); }
    }
}
