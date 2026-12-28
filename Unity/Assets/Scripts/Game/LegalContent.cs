namespace Blackjack.Game
{
    public sealed record LegalSection(string Heading, string Body);

    public sealed record LegalDoc(string Title, string Updated, string Intro, LegalSection[] Sections);

    /// <summary>The Terms of Service and Privacy Policy, ported verbatim from the Flutter app (they open offline).</summary>
    public static class LegalContent
    {
        public const string AppName = "Blackjack 21 Big Cards";

#if UNITY_IOS
        // The iOS build ships without Firebase and AdMob: no account, leaderboard, friends groups, ads or analytics.
        public static readonly LegalDoc Terms = new LegalDoc(
            "Terms of Service",
            "Last updated 11 November 2026",
            "Blackjack 21 Big Cards is a free card game. Playing it means accepting the terms below. They are written plainly on purpose — there is nothing hidden in them.",
            new[]
            {
                new LegalSection("This is a game, not gambling",
                    "Chips in Blackjack 21 Big Cards are play money. They have no cash value, they cannot be withdrawn, exchanged, transferred outside the game or redeemed for anything of real value, and no real-money wager is ever placed. Success here does not predict success at real gambling."),
                new LegalSection("Rewards",
                    "The daily bonus and the table rebuy grant play chips inside the game. There is nothing to buy: no money changes hands and no payment details are collected."),
                new LegalSection("Fair play",
                    "Do not modify the app, automate play, or tamper with saved data to manufacture chips."),
                new LegalSection("Availability",
                    "The game is provided as it is, without a guarantee that it will be available, uninterrupted or free of faults. Features may change or be withdrawn."),
                new LegalSection("Contact",
                    "Questions about these terms go to the developer at micorlov@gmail.com."),
            });

        public static readonly LegalDoc Privacy = new LegalDoc(
            "Privacy Policy",
            "Last updated 11 November 2026",
            "The short version: Blackjack 21 Big Cards on iPhone plays entirely on your device. It has no account, no ads, no analytics and no tracking, and it collects no personal data.",
            new[]
            {
                new LegalSection("What stays on your device",
                    "Your chips, statistics, hand history, unlocked cosmetics and every setting are saved in the app's own storage on this device. The game does not upload that save file and has no cloud save. Deleting the app deletes it."),
                new LegalSection("What leaves your device",
                    "Nothing. This version has no sign-in, leaderboard, friends groups, advertising, analytics or crash reporting, and does not send data to the developer or to third parties."),
                new LegalSection("Location",
                    "The flags shown beside player names are decorative. The game does not request location permission or use GPS."),
                new LegalSection("Changes",
                    "If this policy changes, the updated date at the top of this page changes with it, and the new version ships inside the app."),
                new LegalSection("Contact",
                    "Questions about your data go to the developer at micorlov@gmail.com."),
            });
#else
        public static readonly LegalDoc Terms = new LegalDoc(
            "Terms of Service",
            "Last updated 26 November 2026",
            "Blackjack 21 Big Cards is a free social card game. Playing it means accepting the terms below. They are written plainly on purpose — there is nothing hidden in them.",
            new[]
            {
                new LegalSection("This is a game, not gambling",
                    "Chips in Blackjack 21 Big Cards are play money. They have no cash value, they cannot be withdrawn, exchanged, transferred outside the game or redeemed for anything of real value, and no real-money wager is ever placed. Success here does not predict success at real gambling."),
                new LegalSection("Rewards",
                    "The daily bonus, the table rebuy and referral rewards all grant play chips inside the game. There is nothing to buy: no money changes hands and no payment details are collected. If that ever changes, prices and terms will be shown before anything is charged."),
                new LegalSection("Your account",
                    "You can play as a guest: the app creates an anonymous account for you automatically, and your full game save stays on this device. Guests and signed-in players alike appear on the leaderboard with a display name and score, and in a friends group if they join one. Signing in with Google adds your Google name to your account. You are responsible for keeping access to your Google account secure."),
                new LegalSection("Friends groups",
                    "A friends group is a six-character code you choose to share. Anyone who enters your code joins your group and can see the display name and scores you post to it. Share it only with people you want in your game."),
                new LegalSection("Fair play",
                    "Do not modify the app, automate play, or tamper with saved data to manufacture chips or leaderboard positions. Accounts doing so may have their chips, scores or group membership reset."),
                new LegalSection("Availability",
                    "The game is provided as it is, without a guarantee that it will be available, uninterrupted or free of faults. Features may change or be withdrawn, and online play depends on services outside our control."),
                new LegalSection("Who can play",
                    "The game simulates casino play with virtual chips only; there is no real-money gambling. It is intended for adults aged 18 and over."),
                new LegalSection("Contact",
                    "Questions about these terms or your data go to the developer via the app's Google Play listing."),
            });

        public static readonly LegalDoc Privacy = new LegalDoc(
            "Privacy Policy",
            "Last updated 28 December 2026",
            "The short version: Blackjack 21 Big Cards keeps your full game save on your device, but it also creates an anonymous account for you automatically and publishes a small leaderboard record to Google Firebase. Usage and crash reports are optional, and the game shows ads through Google AdMob. The details are below.",
            new[]
            {
                new LegalSection("What stays on your device",
                    "Your chips, statistics, hand history, unlocked cosmetics and every setting are saved in the app's own storage on this device. Signed-in players may choose to back up chips, stats, recent hands, streaks and Club progress to their Google-linked Firebase account. Group members can share levels, achievements, weekly results and gift availability. Private hands store the two players’ account IDs, group, deal seed and moves in Firestore until closed, replaced or deleted with the account."),
                new LegalSection("Your automatic guest account",
                    "The first time the game opens it creates an anonymous account for your device through Firebase Authentication. You type no name or email address; the account is identified by a random user ID, and Google's Firebase services process technical data such as your IP address to run and secure the service."),
                new LegalSection("What signing in shares",
                    "Signing in with Google is optional. The game asks Google for the \"email\" and \"profile\" information, and Google passes your display name, profile photo and email address to Firebase Authentication, which keeps them in your account record. The game itself does not read or save your email address. Your display name becomes your name in the game; your photo is shown on your device only and is not uploaded to the game's database. No password ever reaches this app."),
                new LegalSection("What the leaderboard and friends groups share",
                    "Guest or signed in, the game stores these in Firebase (Cloud Firestore) against your account's user ID: your display name, chip balance, hourly and daily points, app version, platform, and a country code taken from your device's region setting. With usage reports enabled, the leaderboard also records seconds played. If you create or join a friends group it also stores the group code, your membership, the table you are sitting at and which player's invite you joined through. These are sent when the game starts, after rounds and about once a minute while it is open. Other players of the game can read the leaderboard and group records, and anyone holding a group's code can see its members, so treat your name and scores as visible within the game. Live matches store participant IDs, timestamps and moves in one Firestore room per group. Members can see the room. Its data stays until the room is closed, replaced or deleted with a participant’s account."),
                new LegalSection("Notifications",
                    "Notifications are scheduled on your device — a daily-bonus reminder and friends-group activity. They are not sent from a server, and you can turn each type off in Settings or revoke the permission entirely in your system settings."),
                new LegalSection("Usage and crash reports",
                    "Reports are off until you choose Allow or enable them in Settings, under Privacy, \"Usage & crash reports\". The game reports what happens in it — the tables you play and for how long, your bets, moves and results, your play-chip balance, daily bonuses, missions, achievements and levels, which screens and pages are opened, which game settings you change, and which optional ad videos are offered and watched. It also reports general traits: your level, roughly how many hands you have played, the game's language and sound setting, whether you are signed in or in a friends group, and whether the device is 32-bit or 64-bit. It sends a report when it crashes, with the same traits and the open screen. Both go through Google Firebase Analytics and Crashlytics. Crash reports include the device model, Android version and app version, and these Google services use identifiers that Google assigns to the app installation. Firebase Analytics is set not to read your advertising ID, and the game does not attach your display name, group code or anything you type. The same switch controls the game's own install and error records (app version, platform, time, and a shortened error message), which have no name or account ID field. In the EU, the rest of the EEA, the UK and Switzerland, Google's consent form (its User Messaging Platform) must also allow reports. You can review that answer under Privacy choices. Leaderboard scores are separate."),
                new LegalSection("Advertising",
                    "The game shows ads through Google AdMob: a banner at the bottom of the screen and an optional video you can watch for free chips. To choose and measure ads, Google and its ad partners receive your advertising ID, IP address and basic device and usage information. Ads are served by Google AdMob and its mediation partners and may be personalised, depending on your consent choices. In the EEA, the UK and Switzerland, Google's consent form asks for your consent before the game requests ads or starts analytics, and your answer is passed on to Google's analytics and ads as consent signals (analytics storage, ad storage, ad user data, ad personalization). Where Google's own privacy options apply, Privacy choices under Privacy in Settings changes your answer. You can also reset or delete the advertising ID in your Android settings. The game does not pass your name, group code or chat to the ad service."),
                new LegalSection("Location",
                    "The flags shown beside leaderboard names are decorative. They are derived from a player identifier, not from any location. The game does not request location permission or use GPS. It does store a country code taken from your device's region setting with your leaderboard record, as described above."),
                new LegalSection("Removing your data",
                    "Open Settings, then Privacy, then Delete account and data. The game stops sending your records and waits for queued ones to finish; asks Google users to sign in again first (nothing is deleted if that fails); replaces your ID with \"deleted\" in the invite pointer of other members' rows that name you and in the record of any group you created; deletes your own member rows, player record and leaderboard record in one step; then deletes your Firebase Authentication account, including the Google email held there. Your save on this phone (chips, statistics, settings) is kept, your Google account itself is not affected, and the game starts a new anonymous guest account the next time it opens, which publishes a new leaderboard record under a new ID. If the game cannot confirm the result it says so, keeps sync paused, and running it again is safe. A friends group you created keeps its code and creation time and other members' records stay. Install and error records have no name or account ID, and data Google already holds for Analytics, Crashlytics and AdMob follows Google's policies. If you cannot open the game, email micorlov@gmail.com with your Account ID (Settings, Privacy, Account ID; a random identifier for your online account, share it only for this) or, if you cannot get it, your display name and friends-group code, and we will delete the records we can match within 30 days. Signing out clears account details from this device but does not delete anything online."),
                new LegalSection("Children",
                    "The game is intended for adults aged 18 and over and is not directed at children. It uses virtual chips only, with no real-money gambling. If you believe someone under 18 has used it, contact the developer and their records will be deleted."),
                new LegalSection("Changes",
                    "If this policy changes, the updated date at the top of this page changes with it, and the new version ships inside the app."),
                new LegalSection("Contact",
                    "Questions about these terms or your data go to the developer via the app's Google Play listing."),
            });
#endif
    }
}