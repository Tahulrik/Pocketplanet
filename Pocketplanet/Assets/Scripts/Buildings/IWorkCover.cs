namespace Buildings
{
    /// <summary>What hides a building while it is worked on.</summary>
    internal interface IWorkCover
    {
        /// <summary>Goes on as if it had been standing for this long already.</summary>
        void CatchUp(float seconds);

        /// <summary>Comes down step by step after finished work, and at once when the building was lost.</summary>
        void TakeDown(bool completed);
    }
}
