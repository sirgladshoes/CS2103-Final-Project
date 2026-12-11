using UnityEngine;
using NUnit;
using NUnit.Framework;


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
    }

    /// <summary>
    /// tests for StateMachine
    /// </summary>
    [Test]
    public void TestStateMachine()
    {
        StateMachine sm = new StateMachine();
        sm.addState("state1");
        sm.addState("state2");
        int val = 0;
        sm.addTransition("state1", "state2", () => val > 0);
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
}
