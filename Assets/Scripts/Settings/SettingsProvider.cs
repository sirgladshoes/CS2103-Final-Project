using UnityEngine;
using System;
public interface SettingsProvider
{
    /// <summary>
    /// Gets the value with a key, or a default value if the key is not found.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="key">The key of the value to retrieve.</param>
    /// <param name="defaultValue">The value to return if the specified key is not found.</param>
    /// <returns>The value with the key, or <paramref name="defaultValue"/> if the key is not found.</returns>
    T Get<T>(string key, T defaultValue);

    /// <summary>
    /// Sets a value with the specified key.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="key">The key of the value to set.</param>
    /// <param name="value">The value to set=.</param>
    void Set<T>(string key, T value);

    /// <summary>
    /// Loads the data from persistent storage.
    /// </summary>
    /// <returns>true if the data was loaded successfully; otherwise, false.</returns>
    bool Load();

    /// <summary>
    /// Saves the data to persistent storage.
    /// </summary>
    /// <returns>true if the data was saved successfully; otherwise, false.</returns>
    bool Save();
}