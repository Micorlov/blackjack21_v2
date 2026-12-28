using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    public class ArabicShaperTests
    {
        [Test]
        public void Shape_leavesNonArabicTextAlone() => Assert.AreEqual("Maya 1,250", ArabicShaper.Shape("Maya 1,250"));

        [Test]
        public void Shape_usesIsolatedFormsForSingleLetters() => Assert.AreEqual("ﺏ", ArabicShaper.Shape("ب"));

        [Test]
        public void Shape_joinsALetterToItsNeighbours()
        {
            // ب ب ب : initial, medial, final
            Assert.AreEqual("ﺑﺒﺐ", ArabicShaper.Shape("ببب"));
        }

        [Test]
        public void Shape_doesNotJoinAfterNonJoiningLetters()
        {
            // دب : dal never joins forward, so ب starts a new word — isolated.
            Assert.AreEqual("ﺩﺏ", ArabicShaper.Shape("دب"));
        }

        [Test]
        public void Shape_formsTheLamAlefLigature()
        {
            Assert.AreEqual("ﻻ", ArabicShaper.Shape("لا"), "isolated");
            Assert.AreEqual("ﺑﻼ", ArabicShaper.Shape("بلا"), "joined to a previous letter");
        }

        [Test]
        public void Shape_ignoresDiacriticsWhenDecidingAJoin()
        {
            // بَب : the fatha between the letters must not stop the join.
            Assert.AreEqual("ﺑَﺐ", ArabicShaper.Shape("بَب"));
        }

        [Test]
        public void Shape_handlesASpaceAsAWordBreak()
        {
            Assert.AreEqual("ﺏ ﺏ", ArabicShaper.Shape("ب ب"));
        }
    }

    public class BidiTests
    {
        [Test]
        public void Visual_leavesLeftToRightTextAlone() => Assert.AreEqual("Hello 12", Bidi.Visual("Hello 12"));

        [TestCase("Hi \u05D0\u05D1!", "Hi \u05D1\u05D0!")]
        [TestCase("\u05D0\u05D1 \u05D2 won $25", "\u05D2 \u05D1\u05D0 won $25")]
        [TestCase("\u05D0\u05D1 12", "12 \u05D1\u05D0")]
        public void Visual_inALeftToRightParagraph_turnsOnlyTheHebrew(string logical, string visual) =>
            Assert.AreEqual(visual, Bidi.Visual(logical, false));

        [Test]
        public void Visual_reversesAHebrewWord() => Assert.AreEqual("תירבע", Bidi.Visual("עברית"));

        [Test]
        public void Visual_keepsANumberReadingLeftToRightInsideRtlText()
        {
            // "שלום 125" → the digits stay 125, but the number goes to the left of the word.
            Assert.AreEqual("125 םולש", Bidi.Visual("שלום 125"));
        }

        [Test]
        public void Visual_keepsCurrencyAndSeparatorsWithTheirNumber()
        {
            var visual = Bidi.Visual("שלום $1,250");
            Assert.IsTrue(visual.StartsWith("$1,250 "), visual);
        }

        [Test]
        public void Visual_keepsAnEmbeddedLatinWordIntact()
        {
            var visual = Bidi.Visual("שלום Maya שלום");
            StringAssert.Contains("Maya", visual);
        }

        [Test]
        public void Visual_putsTheFirstLogicalWordOnTheRight()
        {
            // two Hebrew words: the first in reading order ends up on the right.
            var visual = Bidi.Visual("אב גד");
            Assert.AreEqual("דג בא", visual);
        }

        [TestCase("\u05D0 1 +20 \u00B7 \u05D1 2 +7", "+7 2 \u05D1 \u00B7 +20 1 \u05D0")]
        [TestCase("\u05D0 $25 \u2013 $500", "$25 \u2013 $500 \u05D0")]
        public void Visual_keepsARangeWhole_butNotAListOfPrizes(string logical, string visual) => Assert.AreEqual(visual, Bidi.Visual(logical));

        [Test]
        public void Visual_mirrorsBrackets() =>
            Assert.AreEqual("(בא)", Bidi.Visual("(אב)"));

        [Test]
        public void ContainsRtl_detectsHebrewAndArabic()
        {
            Assert.IsTrue(Bidi.ContainsRtl("א"));
            Assert.IsTrue(Bidi.ContainsRtl("ا"));
            Assert.IsFalse(Bidi.ContainsRtl("abc 123"));
        }
    }
}
