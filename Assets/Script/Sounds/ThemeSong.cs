using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThemeSong : Singleton<ThemeSong>
{
    public static AudioSource themeSong;

    private void Start()
    {
        themeSong = GetComponent<AudioSource>();
    }

    public static void ThemeSongMute(bool mute)
    {
        themeSong.mute = mute;
    }
}
