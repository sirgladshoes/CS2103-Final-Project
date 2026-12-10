using UnityEngine;

public class PlayerPrefsSettingsProvider : SettingsProvider
{
    public T Get<T>(string key, T defaultValue)
    {
        if(typeof(T) == typeof(int))
            return (T)(object)PlayerPrefs.GetInt(key, (int)(object)defaultValue);
        else if (typeof(T) == typeof(float))
            return (T)(object)PlayerPrefs.GetFloat(key, (float)(object)defaultValue);
        else if (typeof(T) == typeof(string))
            return (T)(object)PlayerPrefs.GetString(key, (string)(object)defaultValue);
        else
            throw new System.NotImplementedException();
    }

    public bool Load()
    {
        Debug.Log("Loaded PlayerPrefs");
        return true;
    }

    public bool Save()
    {
        Debug.Log("Saved PlayerPrefs");
        PlayerPrefs.Save();
        return true;
    }

    public void Set<T>(string key, T value)
    {
        if(typeof(T) == typeof(int))
            PlayerPrefs.SetInt(key, (int)(object)value);
        else if (typeof(T) == typeof(float))
            PlayerPrefs.SetFloat(key, (float)(object)value);
        else if (typeof(T) == typeof(string))
            PlayerPrefs.SetString(key, (string)(object)value);
        else
            throw new System.NotImplementedException();
    }
}
