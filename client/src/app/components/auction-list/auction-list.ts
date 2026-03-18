import { Component, OnInit, OnDestroy, inject, ChangeDetectorRef } from '@angular/core'; 
import { CommonModule } from '@angular/common';
import { RouterModule, RouterOutlet } from '@angular/router';
import { AuctionService } from '../../services/auction';
import { Auction } from '../../models/auction.model';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-auction-list',
  standalone: true,
  imports: [CommonModule, RouterModule, RouterOutlet],
  templateUrl: './auction-list.html',
  styleUrl: './auction-list.css'
})
export class AuctionListComponent implements OnInit, OnDestroy {
  private auctionService = inject(AuctionService);
  private cdr = inject(ChangeDetectorRef); 
  auctions: Auction[] = [];
  private updateSubscription?: Subscription;

  ngOnInit(): void {
    this.loadAuctions();

    this.updateSubscription = this.auctionService.auctionUpdated$.subscribe(auctionId => {
      if (auctionId) {
        console.log(`קומפוננטה: מכירה ${auctionId} התעדכנה, מרעננת נתונים...`);
        this.loadAuctions();
      }
    });
  }

  loadAuctions(): void {
    this.auctionService.getAuctions().subscribe({
      next: (data) => {
        console.log('הנתונים שהגיעו מהשרת:', data); 
        this.auctions = data;
        this.cdr.detectChanges();
      },
      error: (err) => console.error('שגיאה:', err)
    });
  }

  ngOnDestroy(): void {
    this.updateSubscription?.unsubscribe();
  }
}