using System;
using System.Collections.Generic;

namespace Blackjack.Core
{
    /// <summary>
    /// Where the game cannot rely on a player being old enough to agree to data collection on their own. The age of digital
    /// consent differs by country (13 to 16 in the EEA, 13 in the UK, 16 in Switzerland's reading), the game does not ask
    /// anyone's age, and it is for ages 13 and over, so for the EEA, the UK and Switzerland it assumes the player may be
    /// under the age of consent and collects nothing optional. The region comes from the device's region setting, which is
    /// all the game has, so an unknown region counts as restricted.
    /// </summary>
    public static class ConsentRegions
    {
        private static readonly HashSet<string> Restricted = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // EU member states
            "AT", "BE", "BG", "HR", "CY", "CZ", "DK", "EE", "FI", "FR", "DE", "GR", "HU", "IE", "IT", "LV", "LT", "LU", "MT",
            "NL", "PL", "PT", "RO", "SK", "SI", "ES", "SE",
            // rest of the EEA
            "IS", "LI", "NO",
            // United Kingdom, its Crown dependencies and Gibraltar, which follow UK GDPR
            "GB", "JE", "GG", "IM", "GI",
            // Switzerland
            "CH",
        };

        public static bool IsConsentRestricted(string isoRegion) =>
            string.IsNullOrWhiteSpace(isoRegion) || Restricted.Contains(isoRegion.Trim());
    }

    /// <summary>Whether usage and crash reports may be collected: only after the player switched them on, and never where age cannot be confirmed.</summary>
    public static class AnalyticsPolicy
    {
        public static bool Allowed(bool playerOptedIn, string isoRegion) =>
            playerOptedIn && !ConsentRegions.IsConsentRestricted(isoRegion);
    }
}
