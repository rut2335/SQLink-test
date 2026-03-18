export interface Bid {
    bidderName: string;
    amount: number;
    createdAt: string;
}

export interface Auction {
    id: number;
    title: string;
    description: string;
    startingPrice: number;
    currentPrice: number;
    endTime: string;
    status: string;
    bids?: Bid[];
}

export interface BidResponse {
    success: boolean;
    message: string;
}