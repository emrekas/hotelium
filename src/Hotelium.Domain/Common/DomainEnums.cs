namespace Hotelium.Domain.Common
{
    public enum CurrencyDisplayMode
    {
        OneToOne = 0,
        FxConverted = 1
    }

    public enum PropertyStartMode
    {
        EmptyGridWithStarterStub = 0,
        AutoPlaceImportedRooms = 1
    }

    public enum ProgressionTier
    {
        Tier1Startup = 1,
        Tier2Boutique = 2,
        Tier3CityHotel = 3,
        Tier4Upscale = 4,
        Tier5Flagship = 5
    }

    public enum BankruptcyReason
    {
        OverdraftLimitExceeded = 0,
        GracePeriodExpired = 1
    }

    public enum RoomCategory
    {
        Reception = 0,
        Corridor = 1,
        GuestRoom = 2,
        HousekeepingRoom = 3,
        StaffRoom = 4,
        Restaurant = 5
    }

    public enum RoomArchetype
    {
        StandardSingle = 0,
        StandardDouble = 1,
        Family = 2,
        Deluxe = 3,
        Suite = 4
    }

    public enum UnitCondition
    {
        Clean = 0,
        CleanToBeInspected = 1,
        Dirty = 2
    }

    public enum MaintenanceState
    {
        None = 0,
        OutOfService = 1,
        OutOfOrder = 2,
        OutOfInventory = 3
    }

    public enum GuestSegment
    {
        Business = 0,
        Tourist = 1,
        Family = 2,
        EventVisitor = 3,
        Luxury = 4,
        Budget = 5,
        LongStay = 6
    }

    public enum ReservationStatus
    {
        Confirmed = 0,
        InHouse = 1,
        CheckedOut = 2,
        Canceled = 3,
        NoShow = 4
    }

    public enum FolioLineItemType
    {
        NightlyCharge = 0,
        ServiceCharge = 1,
        Discount = 2
    }

    public enum FolioStatus
    {
        Open = 0,
        Closed = 1
    }

    public enum EmployeeRole
    {
        Receptionist = 0,
        Housekeeper = 1,
        MaintenanceTechnician = 2,
        HotelManager = 3,
        RestaurantStaff = 4,
        Security = 5,
        Accountant = 6
    }

    public enum EmployeeState
    {
        OffShift = 0,
        Idle = 1,
        Walking = 2,
        Working = 3,
        Resting = 4,
        Resigned = 5
    }

    public enum OperationalTaskType
    {
        CheckIn = 0,
        CheckOut = 1,
        Cleaning = 2,
        MinorRepair = 3,
        OutOfOrderRepair = 4,
        Rest = 5,
        Inspection = 6
    }

    public enum OperationalTaskStatus
    {
        Pending = 0,
        Assigned = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4
    }

    public enum TransactionCategory
    {
        RoomRevenue = 0,
        Utilities = 1,
        CleaningSupplies = 2,
        MaintenanceRepair = 3,
        EmergencyRepair = 4,
        MarketingSpend = 5,
        Payroll = 6,
        RecruitingFee = 7,
        LoanInterest = 8,
        LoanPrincipal = 9,
        LoanDraw = 10,
        LoanRepayment = 11,
        ConstructionCapEx = 12,
        ExpansionCapEx = 13,
        DemolishRefund = 14
    }

    public enum GuestVisualState
    {
        TaxiArriving = 0,
        WalkingToReception = 1,
        QueuingAtReception = 2,
        CheckingIn = 3,
        WalkingToRoom = 4,
        InRoomResting = 5,
        InRoomActive = 6,
        WalkingToCheckOut = 7,
        CheckingOut = 8,
        LeavingToTaxi = 9,
        Departed = 10
    }

    public enum LoanTier
    {
        Starter = 0,
        Growth = 1,
        Expansion = 2
    }

    public enum MarketingTier
    {
        None = 0,
        LocalListings = 1,
        CityAds = 2,
        TravelCampaigns = 3
    }
}
