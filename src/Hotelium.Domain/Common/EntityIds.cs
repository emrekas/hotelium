using System;

namespace Hotelium.Domain.Common
{
    public readonly struct HotelId : IEquatable<HotelId>, IComparable<HotelId>
    {
        public static readonly HotelId Empty = new HotelId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public HotelId(Guid value) { Value = value; }
        public static HotelId New() => new HotelId(Guid.NewGuid());
        public static HotelId From(Guid value) => new HotelId(value);
        public bool Equals(HotelId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is HotelId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(HotelId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(HotelId left, HotelId right) => left.Equals(right);
        public static bool operator !=(HotelId left, HotelId right) => !left.Equals(right);
    }

    public readonly struct RoomTypeId : IEquatable<RoomTypeId>, IComparable<RoomTypeId>
    {
        public static readonly RoomTypeId Empty = new RoomTypeId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public RoomTypeId(Guid value) { Value = value; }
        public static RoomTypeId New() => new RoomTypeId(Guid.NewGuid());
        public static RoomTypeId From(Guid value) => new RoomTypeId(value);
        public bool Equals(RoomTypeId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is RoomTypeId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(RoomTypeId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(RoomTypeId left, RoomTypeId right) => left.Equals(right);
        public static bool operator !=(RoomTypeId left, RoomTypeId right) => !left.Equals(right);
    }

    public readonly struct UnitId : IEquatable<UnitId>, IComparable<UnitId>
    {
        public static readonly UnitId Empty = new UnitId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public UnitId(Guid value) { Value = value; }
        public static UnitId New() => new UnitId(Guid.NewGuid());
        public static UnitId From(Guid value) => new UnitId(value);
        public bool Equals(UnitId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is UnitId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(UnitId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(UnitId left, UnitId right) => left.Equals(right);
        public static bool operator !=(UnitId left, UnitId right) => !left.Equals(right);
    }

    public readonly struct PlacedRoomId : IEquatable<PlacedRoomId>, IComparable<PlacedRoomId>
    {
        public static readonly PlacedRoomId Empty = new PlacedRoomId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public PlacedRoomId(Guid value) { Value = value; }
        public static PlacedRoomId New() => new PlacedRoomId(Guid.NewGuid());
        public static PlacedRoomId From(Guid value) => new PlacedRoomId(value);
        public bool Equals(PlacedRoomId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is PlacedRoomId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(PlacedRoomId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(PlacedRoomId left, PlacedRoomId right) => left.Equals(right);
        public static bool operator !=(PlacedRoomId left, PlacedRoomId right) => !left.Equals(right);
    }

    public readonly struct GuestId : IEquatable<GuestId>, IComparable<GuestId>
    {
        public static readonly GuestId Empty = new GuestId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public GuestId(Guid value) { Value = value; }
        public static GuestId New() => new GuestId(Guid.NewGuid());
        public static GuestId From(Guid value) => new GuestId(value);
        public bool Equals(GuestId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is GuestId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(GuestId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(GuestId left, GuestId right) => left.Equals(right);
        public static bool operator !=(GuestId left, GuestId right) => !left.Equals(right);
    }

    public readonly struct ReservationId : IEquatable<ReservationId>, IComparable<ReservationId>
    {
        public static readonly ReservationId Empty = new ReservationId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public ReservationId(Guid value) { Value = value; }
        public static ReservationId New() => new ReservationId(Guid.NewGuid());
        public static ReservationId From(Guid value) => new ReservationId(value);
        public bool Equals(ReservationId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is ReservationId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(ReservationId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(ReservationId left, ReservationId right) => left.Equals(right);
        public static bool operator !=(ReservationId left, ReservationId right) => !left.Equals(right);
    }

    public readonly struct StayId : IEquatable<StayId>, IComparable<StayId>
    {
        public static readonly StayId Empty = new StayId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public StayId(Guid value) { Value = value; }
        public static StayId New() => new StayId(Guid.NewGuid());
        public static StayId From(Guid value) => new StayId(value);
        public bool Equals(StayId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is StayId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(StayId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(StayId left, StayId right) => left.Equals(right);
        public static bool operator !=(StayId left, StayId right) => !left.Equals(right);
    }

    public readonly struct EmployeeId : IEquatable<EmployeeId>, IComparable<EmployeeId>
    {
        public static readonly EmployeeId Empty = new EmployeeId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public EmployeeId(Guid value) { Value = value; }
        public static EmployeeId New() => new EmployeeId(Guid.NewGuid());
        public static EmployeeId From(Guid value) => new EmployeeId(value);
        public bool Equals(EmployeeId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is EmployeeId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(EmployeeId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(EmployeeId left, EmployeeId right) => left.Equals(right);
        public static bool operator !=(EmployeeId left, EmployeeId right) => !left.Equals(right);
    }

    public readonly struct TaskId : IEquatable<TaskId>, IComparable<TaskId>
    {
        public static readonly TaskId Empty = new TaskId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public TaskId(Guid value) { Value = value; }
        public static TaskId New() => new TaskId(Guid.NewGuid());
        public static TaskId From(Guid value) => new TaskId(value);
        public bool Equals(TaskId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is TaskId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(TaskId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(TaskId left, TaskId right) => left.Equals(right);
        public static bool operator !=(TaskId left, TaskId right) => !left.Equals(right);
    }

    public readonly struct LoanId : IEquatable<LoanId>, IComparable<LoanId>
    {
        public static readonly LoanId Empty = new LoanId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public LoanId(Guid value) { Value = value; }
        public static LoanId New() => new LoanId(Guid.NewGuid());
        public static LoanId From(Guid value) => new LoanId(value);
        public bool Equals(LoanId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is LoanId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(LoanId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(LoanId left, LoanId right) => left.Equals(right);
        public static bool operator !=(LoanId left, LoanId right) => !left.Equals(right);
    }

    public readonly struct TransactionId : IEquatable<TransactionId>, IComparable<TransactionId>
    {
        public static readonly TransactionId Empty = new TransactionId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public TransactionId(Guid value) { Value = value; }
        public static TransactionId New() => new TransactionId(Guid.NewGuid());
        public static TransactionId From(Guid value) => new TransactionId(value);
        public bool Equals(TransactionId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is TransactionId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(TransactionId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(TransactionId left, TransactionId right) => left.Equals(right);
        public static bool operator !=(TransactionId left, TransactionId right) => !left.Equals(right);
    }

    public readonly struct ReviewId : IEquatable<ReviewId>, IComparable<ReviewId>
    {
        public static readonly ReviewId Empty = new ReviewId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public ReviewId(Guid value) { Value = value; }
        public static ReviewId New() => new ReviewId(Guid.NewGuid());
        public static ReviewId From(Guid value) => new ReviewId(value);
        public bool Equals(ReviewId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is ReviewId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(ReviewId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(ReviewId left, ReviewId right) => left.Equals(right);
        public static bool operator !=(ReviewId left, ReviewId right) => !left.Equals(right);
    }

    public readonly struct EventId : IEquatable<EventId>, IComparable<EventId>
    {
        public static readonly EventId Empty = new EventId(Guid.Empty);
        public Guid Value { get; }
        public bool IsEmpty => Value == Guid.Empty;
        public EventId(Guid value) { Value = value; }
        public static EventId New() => new EventId(Guid.NewGuid());
        public static EventId From(Guid value) => new EventId(value);
        public bool Equals(EventId other) => Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is EventId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public int CompareTo(EventId other) => Value.CompareTo(other.Value);
        public override string ToString() => Value.ToString("D");
        public static bool operator ==(EventId left, EventId right) => left.Equals(right);
        public static bool operator !=(EventId left, EventId right) => !left.Equals(right);
    }
}
