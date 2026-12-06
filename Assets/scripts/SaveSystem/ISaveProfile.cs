using UnityEngine;

public interface ISaveProfile
{
    public void SaveProfile(ProfileData profileData);
    public void LoadProfile(ProfileData profileData);
}
