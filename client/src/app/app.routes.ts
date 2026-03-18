import { Routes } from '@angular/router';
import { AuctionListComponent } from './components/auction-list/auction-list';
import { AuctionDetailComponent } from './components/auction-detail/auction-detail';


export const routes: Routes = [
    { path: '', component: AuctionListComponent },
    { path: 'auction/:id', component: AuctionDetailComponent }
];
