using UnityEngine;
using NUnit;
using NUnit.Framework;


public class FunctionTests
{
    [Test]
    public void TestDamageComponent()
    {
        DamageComponent damageComp = new DamageComponent();
        damageComp.SetMaxHealth(10);
        damageComp.takeDamage(10);
        Assert.AreEqual(0f, damageComp.getCurrentHealth());

        damageComp.resetHealth();
        Assert.AreEqual(10f, damageComp.getCurrentHealth());
    }

    [Test]
    public void TestStateMachine()
    {
        StateMachine sm = new StateMachine();
        sm.addState("state1");
        sm.addState("state2");
        int val = 0;
        sm.addTransition("state1", "state2", () => val>0);
        sm.setState("state1");

        Assert.AreEqual("state1", sm.getCurrentState());

        sm.tick();

        Assert.AreEqual("state1", sm.getCurrentState());

        val = 1;
        sm.tick();

        Assert.AreEqual("state2", sm.getCurrentState());
    }

    [Test]
    public void TestUtils()
    {
        float px = PixelSizeUtils.PixelSize;
        Assert.AreEqual(2.5f, PixelSizeUtils.RoundToPixelSize(2.5f));
        Assert.AreEqual(0f, PixelSizeUtils.RoundToPixelSize(0.2f * px));
        Assert.AreEqual(px, PixelSizeUtils.RoundToPixelSize(0.8f * px));
    }
}
