

using UnityEngine;

public static class SoundMgr
{
    public static void PlaySound(AudioClip clip)
    {
        if (DataMgr.Instance.musicData.isSoundOn)
        {
            // 根据音乐设置决定如何播放音效
            var sound = new GameObject("Sound");
            var audioSource = sound.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.clip = clip;
            audioSource.volume = DataMgr.Instance.musicData.soundVolume;
            audioSource.Play();
            GameObject.Destroy(sound, audioSource.clip.length);
        }
    }
}
