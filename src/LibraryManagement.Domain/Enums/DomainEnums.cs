namespace LibraryManagement.Domain.Enums;

public enum MemberStatus { Active, Suspended, Expired }
public enum AttributeDataType { String, Number, Decimal, Date, Boolean, Dropdown }
public enum AttributeAppliesTo { CatalogItem, InventoryItem }
public enum InventoryTransactionType
{
    Purchase, Borrow, Return, Transfer, Lost, Damaged, Repair, Dispose, StockAdjustment
}
public enum ChargeType { OverdueFine, DamageFee, LostItemFee, MembershipFee, Other }
public enum ChargeStatus { Pending, PartiallyPaid, Paid, Waived }
public enum PaymentMethod { Cash, Card, OnlineTransfer }
public enum ReturnOutcome { Normal, Damaged, Lost }
