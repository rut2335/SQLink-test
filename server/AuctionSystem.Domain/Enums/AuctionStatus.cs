namespace AuctionSystem.Domain.Enums;

public enum AuctionStatus
{
    Active,    // מכירה פעילה שניתן להגיש לה הצעות
    Closed,    // מכירה שהסתיימה בזמן או נסגרה ידנית [cite: 54]
    Pending    // מכירה שטרם התחילה (אופציונלי)
}