namespace PocketPlanet.Planet
{
    // Saved by number. Value 7 belonged to the retired solar wing.
    public enum StationPart
    {
        Core = 0,
        Habitation = 1,
        Garden = 2,
        Shield = 3,
        Laboratory = 4,
        Laser = 5,
        MedicalBay = 6
    }

    // Which parts the space station has, and which are still on their way. Dock 0 is the core's own place.
    public sealed partial class StationPlan
    {
        public const int CoreDock = 0;
        public const int Places = 5;
        public const int None = -1;
        // From below first. The top wing comes last, because a plane has to pass the station to reach it.
        static readonly int[] BerthOrder = { 4, 1, 2, 3 };
        // Gardens look best on top and shields below, but every wing fits every dock.
        static readonly int[] SideFirst = { 1, 2, 3, 4 };
        static readonly int[] TopFirst = { 3, 4, 1, 2 };
        static readonly int[] BottomFirst = { 4, 3, 1, 2 };

        enum Stage
        {
            Empty,
            OnTheWay,
            Stranded,
            Docked
        }

        readonly Stage[] stages = new Stage[Places];
        readonly StationPart[] parts = new StationPart[Places];
        readonly int[] arrivals = new int[Places];
        readonly Berth[] berths = new Berth[Places];
        int arrived;

        public bool HasCore => IsDocked(CoreDock);
        public bool IsDocked(int dock) => stages[dock] == Stage.Docked;
        public StationPart PartAt(int dock) => parts[dock];

        public int FreeDocks
        {
            get
            {
                int free = 0;
                for (int dock = CoreDock + 1; dock < Places; dock++)
                    if (stages[dock] == Stage.Empty)
                        free++;
                return free;
            }
        }

        public int Wings
        {
            get
            {
                int wings = 0;
                for (int dock = CoreDock + 1; dock < Places; dock++)
                    if (IsDocked(dock))
                        wings++;
                return wings;
            }
        }

        public int Count(StationPart part)
        {
            int count = 0;
            for (int dock = 0; dock < Places; dock++)
                if (IsDocked(dock) && parts[dock] == part)
                    count++;
            return count;
        }

        public int Visitors
        {
            get
            {
                int visitors = 0;
                foreach (var berth in berths)
                    visitors += berth?.Visitors ?? 0;
                return visitors;
            }
        }

        public bool HasFreeBerth => FreeBerth != None;

        // Keeps a habitation wing for one spaceplane. Returns null when none is free.
        public Berth Reserve()
        {
            int dock = FreeBerth;
            return dock == None ? null : berths[dock] = new Berth(dock);
        }

        /// <summary>The place below the core, which is only for stations without a habitation wing.</summary>
        public bool HasFreeCoreBerth => HasCore && berths[CoreDock] == null && Count(StationPart.Habitation) == 0;

        public Berth ReserveCore() => HasFreeCoreBerth ? berths[CoreDock] = new Berth(CoreDock) : null;

        public void Release(Berth berth)
        {
            if (berth != null && berths[berth.Dock] == berth)
                berths[berth.Dock] = null;
        }

        int FreeBerth
        {
            get
            {
                foreach (int dock in BerthOrder)
                    if (IsDocked(dock) && parts[dock] == StationPart.Habitation && berths[dock] == null)
                        return dock;
                return None;
            }
        }

        public bool CanSend(StationPart part) => FreePlace(part) != None;

        public bool TrySend(StationPart part, out int dock)
        {
            dock = FreePlace(part);
            if (dock == None)
                return false;
            stages[dock] = Stage.OnTheWay;
            parts[dock] = part;
            return true;
        }

        // Returns false when the part has nothing left to dock to.
        public bool TryDock(int dock)
        {
            if (stages[dock] != Stage.OnTheWay)
            {
                Cancel(dock);
                return false;
            }
            stages[dock] = Stage.Docked;
            arrivals[dock] = ++arrived;
            return true;
        }

        public void Cancel(int dock)
        {
            if (stages[dock] is Stage.OnTheWay or Stage.Stranded)
                stages[dock] = Stage.Empty;
        }

        // Takes a shield that is up first, then the newest wing, then the core. Returns the emptied dock.
        public int TakeHit(bool shieldsUp = true)
        {
            int newest = shieldsUp ? NewestWing(shieldsOnly: true) : None;
            if (newest == None)
                newest = NewestWing(shieldsOnly: false);
            if (newest == None && HasCore)
            {
                newest = CoreDock;
                StrandWings();
            }
            if (newest != None)
            {
                stages[newest] = Stage.Empty;
                berths[newest]?.Lose();
                berths[newest] = null;
            }
            return newest;
        }

        int NewestWing(bool shieldsOnly)
        {
            int newest = None;
            for (int dock = CoreDock + 1; dock < Places; dock++)
                if (IsDocked(dock) && (!shieldsOnly || parts[dock] == StationPart.Shield)
                    && (newest == None || arrivals[dock] > arrivals[newest]))
                    newest = dock;
            return newest;
        }

        // Their docks stay taken until the rockets are gone, so a new core never receives an old wing.
        void StrandWings()
        {
            for (int dock = CoreDock + 1; dock < Places; dock++)
                if (stages[dock] == Stage.OnTheWay)
                    stages[dock] = Stage.Stranded;
        }

        static int[] DocksFor(StationPart wing) => wing switch
        {
            StationPart.Garden or StationPart.Laser => TopFirst,
            StationPart.Shield => BottomFirst,
            _ => SideFirst
        };

        static bool IsWing(StationPart part) => part is StationPart.Habitation or StationPart.Garden or StationPart.Shield
            or StationPart.Laboratory or StationPart.Laser or StationPart.MedicalBay;

        int FreePlace(StationPart part)
        {
            if (part == StationPart.Core)
                return stages[CoreDock] == Stage.Empty ? CoreDock : None;
            if (!HasCore || !IsWing(part))
                return None;
            foreach (int dock in DocksFor(part))
                if (stages[dock] == Stage.Empty)
                    return dock;
            return None;
        }
    }
}
