import { Component, OnInit, OnDestroy, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common'; // הוספנו את ה-Pipes
import { ActivatedRoute, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms'; 
import { AuctionService } from '../../services/auction'; 
import { Auction } from '../../models/auction.model';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-auction-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CurrencyPipe, DatePipe], 
  templateUrl: './auction-detail.html',
  styleUrl: './auction-detail.css'
})
export class AuctionDetailComponent implements OnInit, OnDestroy {
  private route = inject(ActivatedRoute); 
  private auctionService = inject(AuctionService);
  private cdr = inject(ChangeDetectorRef);

  auction: Auction | null = null;
  auctionId: number = 0;

  bidderName: string = '';
  bidAmount: number | null = null;
  
  message: string = '';
  isError: boolean = false;

  private updateSubscription?: Subscription;

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.auctionId = Number(idParam);
      this.loadAuction();

      this.updateSubscription = this.auctionService.auctionUpdated$.subscribe(updatedId => {
        if (updatedId === this.auctionId) {
          this.loadAuction();
        }
      });
    }
  }

  loadAuction(): void {
    this.auctionService.getAuctionById(this.auctionId).subscribe({
      next: (data) => {
        this.auction = data;
        
        if (!this.bidAmount || this.bidAmount <= data.currentPrice) {
          this.bidAmount = data.currentPrice + 10;
        }
        
        this.cdr.detectChanges();
      },
      error: (err) => console.error('שגיאה בטעינת המכירה:', err)
    });
  }

  submitBid(): void {
    if (!this.bidderName || !this.bidAmount) {
      this.showMessage('נא למלא את כל השדות', true);
      return;
    }

    this.auctionService.placeBid(this.auctionId, this.bidderName, this.bidAmount).subscribe({
      next: (res) => {
        this.bidderName = ''; 
        this.loadAuction();
        this.showMessage('ההצעה התקבלה בהצלחה!', false); 
      },
      error: (err) => {
        this.showMessage(err.error || 'שגיאה בהגשת ההצעה', true);
      }
    });
  }

  private showMessage(msg: string, isError: boolean) {
    this.message = msg;
    this.isError = isError;
    this.cdr.detectChanges();
    
    setTimeout(() => {
      this.message = '';
      this.cdr.detectChanges();
    }, 3000);
  }

  ngOnDestroy(): void {
    this.updateSubscription?.unsubscribe();
  }

  isBidInvalid(): boolean {
    if (!this.auction) return true;
    if (!this.bidderName || this.bidderName.trim() === '') return true; 
    if (!this.bidAmount || this.bidAmount <= this.auction.currentPrice) return true; 
    return false; 
  }
}