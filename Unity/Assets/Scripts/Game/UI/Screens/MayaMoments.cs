namespace Blackjack.Game.UI
{
    // Keep story order stable. A saved position points at the next unread postcard.
    internal static class MayaMoments
    {
        public static readonly (string Key, string Title, int Art)[] Chapters =
        {
            ("storyPocket", "In my apron", 0),
            ("storyDoor", "The postcard", 0),
            ("storyCrooked", "My drawing", 0),
            ("storyPrint", "That napkin", 0),
            ("storyBuyer", "Who bought one?", 0),
            ("storyLeft", "Learning cards", 0),
            ("storyPancake", "Sunday mornings", 1),
            ("storyKnocks", "Dad’s ritual", 1),
            ("storyHabit", "Two taps", 1),
            ("storyStack", "499 postcards", 1),
            ("storyHome", "Far from Miami", 1),
            ("mayaVegas", "My first shift", 2),
            ("mayaBow", "Cards everywhere", 2),
            ("storyCover", "After the applause", 2),
            ("storyStairs", "After my shift", 2),
            ("storyBrave", "Calling Dad", 2),
            ("storyPhone", "The silent call", 2),
            ("storyOvation", "One good thing", 2),
            ("storyStamp", "Letters home", 3),
            ("storyWinter", "That winter", 3),
            ("storyAddress", "Letters to Dad", 3),
            ("storyTin", "Back in Miami", 3),
            ("storyPencil", "Dad’s recipe box", 3),
            ("storyFirst", "Dad’s list", 4),
            ("storyProud", "Three words", 4),
            ("storyRecipe", "Heart pancakes", 4),
            ("storyWindow", "Friday nights", 5),
            ("storyFriday", "My first class", 5),
            ("storyApplause", "My first student", 5),
            ("storyRedraw", "A new postcard", 6),
            ("storyFriend", "Two little taps", 6),
            ("storyDate", "At the window", 6),
        };
    }
}
