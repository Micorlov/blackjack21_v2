namespace Blackjack.Core
{
    /// <summary>UMP's consent status, without a reference to the ad SDK, so the mapping can be tested.</summary>
    public enum ConsentAnswer
    {
        Unknown = 0,
        Required = 1,
        NotRequired = 2,
        Obtained = 3,
    }

    /// <summary>
    /// Google consent mode from UMP. A missing TCF purpose string is the common case outside the GDPR (UMP writes no
    /// purposes) and also the moment just after the form, before Android has stored the string. That is not a denial.
    /// Inside the GDPR, a missing string with ads already allowed grants storage only; personalisation waits for the bits.
    /// </summary>
    public static class AdConsentMode
    {
        public static bool TcfPending(ConsentAnswer status, string purposeConsents) =>
            status == ConsentAnswer.Obtained && string.IsNullOrEmpty(purposeConsents);

        /// <param name="gdprApplies">IABTCF_gdprApplies: 1 GDPR, 0 not, -1 the key was absent. A failed read stays 1.</param>
        public static ConsentSignals? Resolve(ConsentAnswer status, string purposeConsents, int gdprApplies, bool canRequestAds)
        {
            if (status == ConsentAnswer.Unknown) return null;
            if (status == ConsentAnswer.NotRequired) return ConsentSignals.AllGranted;
            if (status != ConsentAnswer.Obtained) return ConsentSignals.AllDenied;
            if (string.IsNullOrEmpty(purposeConsents))
            {
                if (gdprApplies != 1) return ConsentSignals.AllGranted;
                if (canRequestAds) return new ConsentSignals(analyticsStorage: true, adStorage: true, adUserData: false, adPersonalization: false);
                return ConsentSignals.AllDenied;
            }
            bool Purpose(int n) => purposeConsents.Length >= n && purposeConsents[n - 1] == '1';
            return new ConsentSignals(
                analyticsStorage: Purpose(1),
                adStorage: Purpose(1),
                adUserData: Purpose(1) && Purpose(7),
                adPersonalization: Purpose(1) && Purpose(3) && Purpose(4));
        }

        /// <summary>Unity Ads <c>gdpr.consent</c>: nothing to ask, or TCF purposes 1, 3 and 4. A missing string outside GDPR is consent.</summary>
        public static bool UnityGdprConsent(ConsentAnswer status, string purposeConsents, int gdprApplies)
        {
            if (status == ConsentAnswer.NotRequired) return true;
            if (status != ConsentAnswer.Obtained) return false;
            if (string.IsNullOrEmpty(purposeConsents)) return gdprApplies != 1;
            bool Purpose(int n) => purposeConsents.Length >= n && purposeConsents[n - 1] == '1';
            return Purpose(1) && Purpose(3) && Purpose(4);
        }
    }

    /// <summary>Close and the earned-reward callback arrive in either order. Destroying on close drops the grant.</summary>
    public static class RewardedLifecycle
    {
        public const double GrantGraceSeconds = 2;

        public static bool Grant(bool earned, bool alreadyGranted) => earned && !alreadyGranted;

        public static bool Release(bool closed, bool earned, double secondsSinceClose) =>
            closed && (earned || secondsSinceClose >= GrantGraceSeconds);
    }

    /// <summary>
    /// A loaded full-screen ad is dropped only after <see cref="UnshowableSeconds"/> of <c>CanShowAd</c> false.
    /// One flicker must not destroy it and start another request.
    /// </summary>
    public static class FullScreenAdHold
    {
        public const double UnshowableSeconds = 5;

        public static bool Discard(bool canShow, double secondsUnshowable) =>
            !canShow && secondsUnshowable >= UnshowableSeconds;
    }
}
