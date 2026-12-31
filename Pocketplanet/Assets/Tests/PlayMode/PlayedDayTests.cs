#if UNITY_EDITOR
using System;
using System.Reflection;
using NUnit.Framework;

namespace PocketPlanet.PlayTests
{
    public class PlayedDayTests
    {
        [TestCase(0, 0, 20261231, 0)]
        [TestCase(8, 20261230, 20261230, 8)]
        [TestCase(8, 20261230, 20270104, 13)]
        [TestCase(8, 20261230, 20261229, 8)]
        [TestCase(410, 20261231, 20270101, 0)]
        [TestCase(409, 20261231, 20270103, 1)]
        [TestCase(411, 20261231, 20270101, 0)]
        public void OneBankDayForEachRealDay(int index, int previous, int today, int expected)
        {
            var type = Type.GetType("PlayedDay, Assembly-CSharp", true);
            var resolve = type.GetMethod("Resolve", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.AreEqual(expected, resolve.Invoke(null, new object[] { index, previous, today, 411 }));
        }
    }
}
#endif
