using System;

namespace PocketPlanet.Planet
{
    public enum TripStage { Stairs, Waiting, Riding, Done }

    /// <summary>One party's way from the street at one stop to the street at another.</summary>
    public class TransitTrip
    {
        readonly TransitNetwork network;
        float arc;
        TransitStop leftAt;
        bool isCancelled;
        bool isInRoom = true;

        internal TransitTrip(TransitNetwork network, object party, int size, TransitStop from, TransitStop to, float stairs)
        {
            this.network = network;
            Party = party;
            Size = size;
            From = from;
            To = to;
            StairsLeft = stairs;
            arc = from.Arc;
            from.Room.Enter(size);
        }

        /// <summary>Raised once when the party is back on the street, but not after <see cref="Cancel"/>.</summary>
        public event Action<TransitTrip> Finished;

        public object Party { get; }
        public int Size { get; private set; }
        public TransitStop From { get; }
        public TransitStop To { get; }
        /// <summary>Where they will really come up, which differs from <see cref="To"/> after leaving early.</summary>
        public TransitStop Exit => leftAt ?? (LeavesAtNextStop && Train != null ? Train.Next ?? Train.At : To);

        public TripStage Stage { get; internal set; }
        public bool IsGoingUp { get; private set; }
        public float StairsLeft { get; internal set; }
        public float Arc => Train?.Arc ?? arc;

        internal TransitTrain Train { get; private set; }
        internal bool LeavesAtNextStop { get; set; }

        /// <summary>Back to the street, from the next stop when the train is moving.</summary>
        public void LeaveEarly()
        {
            if (Stage == TripStage.Riding)
                network.LeaveTrain(this);
            else if (Stage != TripStage.Done)
                network.Finish(this);
        }

        /// <summary>For a party that no longer exists.</summary>
        public void Cancel()
        {
            isCancelled = true;
            if (Stage != TripStage.Done)
                network.Discard(this);
        }

        public void Resize(int size)
        {
            if (size < 1 || size >= Size)
                return;
            if (isInRoom)
                From.Room.Leave(Size - size);
            Size = size;
            Train?.Fit(this);
        }

        internal void Board(TransitTrain train)
        {
            LeaveRoom();
            Train = train;
            Stage = TripStage.Riding;
        }

        void LeaveRoom()
        {
            if (isInRoom)
                From.Room.Leave(Size);
            isInRoom = false;
        }

        internal void Alight(float stairs)
        {
            arc = Train.Arc;
            leftAt = Train.At;
            Train = null;
            Stage = TripStage.Stairs;
            IsGoingUp = true;
            StairsLeft = stairs;
        }

        internal void End()
        {
            LeaveRoom();
            arc = Arc;
            Train = null;
            Stage = TripStage.Done;
        }

        internal void RaiseFinished()
        {
            if (!isCancelled)
                Finished?.Invoke(this);
        }
    }
}
