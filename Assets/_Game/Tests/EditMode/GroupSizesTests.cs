using System;
using System.Collections.Generic;
using Dashblade.Waves;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// Rising group sizes (run-length fix amendment, criteria 5, 9, 12 and the edge case on sizes): group 1 has the
    /// wave's F05 size; each later group has Extra Per Group Min plus a random 0 to (Max − Min) more than the one before.
    /// </summary>
    public sealed class GroupSizesTests
    {
        /// <summary>A random source that returns the given answers in order and records every bound it was asked for.</summary>
        private sealed class ScriptedPick
        {
            private readonly int[] answers;
            private int next;

            public ScriptedPick(params int[] answers)
            {
                this.answers = answers;
            }

            public List<int> Bounds { get; } = new List<int>();

            public int Pick(int bound)
            {
                Bounds.Add(bound);
                return answers.Length == 0 ? 0 : answers[next++ % answers.Length];
            }
        }

        [Test]
        public void FirstGroup_IsTheFirstSize()
        {
            var pick = new ScriptedPick(1);
            Assert.That(GroupSizes.Roll(3, 3, 1, 2, pick.Pick)[0], Is.EqualTo(3));
            Assert.That(GroupSizes.Roll(4, 3, 1, 2, pick.Pick)[0], Is.EqualTo(4));
        }

        [Test]
        public void EachLaterGroup_AddsMinPlusPick()
        {
            var pick = new ScriptedPick(0, 1);

            int[] sizes = GroupSizes.Roll(3, 3, 1, 2, pick.Pick);

            Assert.That(sizes, Is.EqualTo(new[] { 3, 4, 6 }));
        }

        [Test]
        public void Pick_IsAskedForTheRangeWidth()
        {
            var pick = new ScriptedPick(0);

            GroupSizes.Roll(3, 3, 1, 2, pick.Pick);

            // Once per later group, each time for the 2 possible extras (1 or 2).
            Assert.That(pick.Bounds, Is.EqualTo(new[] { 2, 2 }));
        }

        [Test]
        public void EqualMinAndMax_GiveAFixedStep()
        {
            var pick = new ScriptedPick(0);

            Assert.That(GroupSizes.Roll(3, 4, 2, 2, pick.Pick), Is.EqualTo(new[] { 3, 5, 7, 9 }));
        }

        [Test]
        public void ZeroAndZero_RepeatTheFirstSize()
        {
            var pick = new ScriptedPick(0);

            Assert.That(GroupSizes.Roll(4, 3, 0, 0, pick.Pick), Is.EqualTo(new[] { 4, 4, 4 }));
        }

        [Test]
        public void OneGroup_IsJustTheFirstSize()
        {
            var pick = new ScriptedPick(1);

            Assert.That(GroupSizes.Roll(3, 1, 1, 2, pick.Pick), Is.EqualTo(new[] { 3 }));
            Assert.That(pick.Bounds, Is.Empty);
        }

        [Test]
        public void Roll_RejectsBadArguments()
        {
            Func<int, int> zero = _ => 0;
            Assert.Throws<ArgumentOutOfRangeException>(() => GroupSizes.Roll(0, 3, 1, 2, zero));
            Assert.Throws<ArgumentOutOfRangeException>(() => GroupSizes.Roll(3, 0, 1, 2, zero));
            Assert.Throws<ArgumentOutOfRangeException>(() => GroupSizes.Roll(3, 3, -1, 2, zero));
            Assert.Throws<ArgumentOutOfRangeException>(() => GroupSizes.Roll(3, 3, 2, 1, zero));
            Assert.Throws<ArgumentNullException>(() => GroupSizes.Roll(3, 3, 1, 2, null));

            // A random source that answers outside 0 to bound − 1.
            Assert.Throws<InvalidOperationException>(() => GroupSizes.Roll(3, 3, 1, 2, n => n));
            Assert.Throws<InvalidOperationException>(() => GroupSizes.Roll(3, 3, 1, 2, _ => -1));
        }
    }
}
