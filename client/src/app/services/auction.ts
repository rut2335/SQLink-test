import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject, Observable } from 'rxjs';
import { Auction, BidResponse } from '../models/auction.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuctionService {
  private http = inject(HttpClient);
  private apiUrl = environment.apiUrl;
  private hubUrl = environment.hubUrl;
  
  private hubConnection!: signalR.HubConnection;
  private auctionUpdatedSource = new BehaviorSubject<number | null>(null);
  auctionUpdated$ = this.auctionUpdatedSource.asObservable();

  constructor() {
    this.startConnection();
  }

  private startConnection(): void {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(this.hubUrl)
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .catch(err => console.error('SignalR Error: ', err));

    this.hubConnection.on('ReceiveNewBid', (auctionId: number) => {
      this.auctionUpdatedSource.next(auctionId);
    });
  }

  getAuctions(): Observable<Auction[]> {
    return this.http.get<Auction[]>(this.apiUrl);
  }

  getAuctionById(id: number): Observable<Auction> {
    return this.http.get<Auction>(`${this.apiUrl}/${id}`);
  }

  placeBid(auctionId: number, bidderName: string, amount: number): Observable<BidResponse> {
    return this.http.post<BidResponse>(`${this.apiUrl}/${auctionId}/bid`, { bidderName, amount });
  }
}