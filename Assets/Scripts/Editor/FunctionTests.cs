using UnityEngine;
using NUnit;
using NUnit.Framework;
using System.Collections.Generic;
using System;

/*
Most classes are missing tests because they operate directly on the game scene using public voids to call logic without return values.
These are the methods that can be tested without the game running and that dont have visual cues to determine if they function.
*/
public class FunctionTests
{
    /// <summary>
    /// tests for DamageComponent
    /// </summary>
    [Test]
    public void TestDamageComponent()
    {
        DamageComponent damageComp = new DamageComponent();
        damageComp.SetMaxHealth(10f);

        Assert.AreEqual(10f, damageComp.getCurrentHealth());

        damageComp.takeDamage(10f);
        Assert.AreEqual(0f, damageComp.getCurrentHealth());


        damageComp.resetHealth();
        Assert.AreEqual(10f, damageComp.getCurrentHealth());

        damageComp.takeDamage(5f);
        Assert.AreEqual(0.5f, damageComp.getHealthAsPercent());
    }

    /// <summary>
    /// tests for StateMachine
    /// </summary>
    [Test]
    public void TestStateMachine()
    {
        StateMachine sm = new StateMachine();
        sm.addState("state1");

        Assert.AreEqual(null, sm.getCurrentState());

        sm.addState("state2");
        int val = 0;
        sm.addTransition("state1", "state2", () => val > 0);

        Assert.AreEqual(null, sm.getCurrentState());

        Assert.Throws<KeyNotFoundException>(() => sm.setState("missing"));
        Assert.Throws<ArgumentException>(() => sm.addState("state1"));

        sm.setState("state1");

        //test setup and setState
        Assert.AreEqual("state1", sm.getCurrentState());

        sm.tick();

        //test tick when should not transition
        Assert.AreEqual("state1", sm.getCurrentState());

        val = 1;
        sm.tick();

        //test tick when should transition
        Assert.AreEqual("state2", sm.getCurrentState());
    }

    /// <summary>
    /// tests for PixelSizeUtils
    /// </summary>
    [Test]
    public void TestUtils()
    {
        float px = PixelSizeUtils.PixelSize;
        Assert.AreEqual(2.5f, PixelSizeUtils.RoundToPixelSize(2.5f));
        Assert.AreEqual(0f, PixelSizeUtils.RoundToPixelSize(0.2f * px));
        Assert.AreEqual(px, PixelSizeUtils.RoundToPixelSize(0.8f * px));
    }

    /// <summary>
    /// tests for PlayerPrefsSettingsProvider
    /// </summary>
    [Test]
    public void TestSettings()
    {
        PlayerPrefsSettingsProvider settings = new PlayerPrefsSettingsProvider();

        string intKey = "intKey";
        string floatKey = "floatKey";
        string stringKey = "stringKey";

        //make sure leftovers from earlier runs don't affect the test
        PlayerPrefs.DeleteKey(intKey);
        PlayerPrefs.DeleteKey(floatKey);
        PlayerPrefs.DeleteKey(stringKey);

        //test default values
        Assert.AreEqual(1, settings.Get(intKey, 1));
        Assert.AreEqual(1f, settings.Get(floatKey, 1f));
        Assert.AreEqual("default", settings.Get(stringKey, "default"));


        settings.Set(intKey, 42);
        settings.Set(floatKey, 0.75f);
        settings.Set(stringKey, "hello");

        //test set and get
        Assert.AreEqual(42, settings.Get(intKey, 0));
        Assert.AreEqual(0.75f, settings.Get(floatKey, 0f));
        Assert.AreEqual("hello", settings.Get(stringKey, ""));

        Assert.Throws<NotImplementedException>(() => settings.Get("test_settings_bool", true));
        Assert.Throws<NotImplementedException>(() => settings.Set("test_settings_bool", true));
        
        Assert.IsTrue(settings.Save());
        Assert.IsTrue(settings.Load());

        //test values after save and load
        Assert.AreEqual(42, settings.Get(intKey, 0));
        Assert.AreEqual("hello", settings.Get(stringKey, ""));

    }
}
