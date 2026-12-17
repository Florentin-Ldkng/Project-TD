using UnityEngine;

public class Settings : IPersistentData
{
    public int GrassLod;
    public float GrassDensity;

    public float VolumeMaster;
    public float VolumeUISFX;
    public float VolumeSFX;
    public float VolumeMusic;
    public float VolumeAmbiance;

    public Settings()
    {
        VolumeMaster = 0f;
        VolumeUISFX = 0f;
        VolumeSFX = 0f;
        VolumeMusic = 0f;
        VolumeAmbiance = 0f;

        GrassDensity = 1f;

        GrassLod = 0;
    }
}
