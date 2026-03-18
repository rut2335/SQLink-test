import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AuctionListComponent } from './auction-list'; 
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { AuctionService } from '../../services/auction';
import { RouterModule } from '@angular/router';

describe('AuctionListComponent', () => {
  let component: AuctionListComponent;
  let fixture: ComponentFixture<AuctionListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AuctionListComponent, RouterModule.forRoot([])],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        AuctionService
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AuctionListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges(); 
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});